using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OguzokShop.Data;
using OguzokShop.Models;
using OguzokShop.ViewModels; 
using System.IO;
using System.Security.Claims;

namespace OguzokShop.Controllers
{
    public class AccountController : Controller
    {
        // Внедрение зависимостей: менеджеры для работы с пользователями, входом и БД
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _context;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment webHostEnvironment,
            ApplicationDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }

        // --- ВХОД ---
        // Отображение страницы входа
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login() => View();
        // Обработка данных формы входа
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Пытаемся войти, используя Email и пароль. lockoutOnFailure: false — не блокировать при ошибках.
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.UserName) ?? await _userManager.FindByNameAsync(model.UserName);
                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user.UserName, model.Password, model.RememberMe, false);
                    if (result.Succeeded) return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "Неверный логин или пароль.");
            }
            return View(model);
        }

        // --- РЕГИСТРАЦИЯ ---
        // Отображение страницы регистрации
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register() => View();

        // Обработка данных формы регистрации
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Создаем объект пользователя на основе кастомной модели ApplicationUser
                var user = new ApplicationUser { UserName = model.UserName, Email = model.Email };
                //хеширование
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // После создания аккаунта сразу авторизуем пользователя
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }
                // Если есть ошибки (например, слабый пароль), выводим их
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        // --- ВОССТАНОВЛЕНИЕ ПАРОЛЯ ---
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    // Для теста перенаправляем сразу на сброс, так как почта может быть не настроена
                    return RedirectToAction("ResetPassword", new { email = model.Email, token = token });
                }
                TempData["SuccessMessage"] = "Инструкции отправлены на почту.";
            }
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string token, string email)
        {
            if (token == null || email == null) return RedirectToAction("Login");
            return View(new ResetPasswordViewModel { Token = token, Email = email });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Пароль успешно изменен!";
                    return RedirectToAction("Login");
                }
                foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

        // --- ПРОФИЛЬ ---
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            // Получаем уникальный ID текущего авторизованного пользователя
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            // Загружаем покупки пользователя из связующей таблицы UserProducts, включая данные о самом товаре
            var userProducts = await _context.UserProducts
                .Where(up => up.UserId == userId)
                .Include(up => up.Product)
                .ToListAsync();

            // Передаем данные пользователя через ViewBag, чтобы моделью View остался список покупок
            ViewBag.User = user;

            
            return View(userProducts);
        }
        // --- ВЫХОД ---
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        //Аватар
        [HttpPost]
        public async Task<IActionResult> UpdateAvatar(IFormFile avatar, [FromServices] IWebHostEnvironment webHostEnvironment)
        {
            // Проверка: выбран ли файл
            if (avatar == null || avatar.Length == 0)
            {
                return Json(new { success = false, message = "Файл не выбран" });
            }

            // Получаем ID текущего пользователя 
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Пользователь не авторизован" });
            }

            // Путь к папке wwwroot/avatars
            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "avatars"); 

            
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            // Имя файла — ID пользователя. Расширение всегда .jpg для удобства вывода
            string filePath = Path.Combine(uploadsFolder, $"{userId}.jpg");

            // Сохраняем (FileMode.Create перезаписывает существующий файл)
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await avatar.CopyToAsync(stream);
            }

            // 5. Возвращаем успешный JSON
            return Json(new { success = true });
        }
        //пополнение баланса
        [HttpPost]
        public async Task<IActionResult> AddBalance(string userId, decimal amount)
        {
            if (amount <= 0)
                return Json(new { success = false, message = "Сумма должна быть больше нуля" });

            // 1. Ищем пользователя в БД
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Json(new { success = false, message = "Пользователь не найден" });

            // 2. Обновляем значение в памяти объекта
            user.Balance += amount;

            // 3. СОХРАНЯЕМ ИЗМЕНЕНИЯ В БАЗУ ДАННЫХ
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                // Возвращаем успех и новое значение для фронтенда
                return Json(new { success = true, newBalance = user.Balance });
            }

            return Json(new { success = false, message = "Ошибка при записи в базу данных" });
        }

    }
}