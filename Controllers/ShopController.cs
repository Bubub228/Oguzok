using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OguzokShop.Data;
using OguzokShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OguzokShop.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ShopController(ApplicationDbContext _context, UserManager<ApplicationUser> userManager)
        {
            _db = _context;
            _userManager = userManager;
        }

        // --- КАТАЛОГ ---
        [HttpGet]
        public async Task<IActionResult> Catalog(string category, decimal? minPrice, decimal? maxPrice, string searchString)
        {
            var query = _db.Products.Include(p => p.Reviews).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(p => p.Name.Contains(searchString));
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "Все")
            {
                query = query.Where(p => p.Tag == category);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price1Day >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price1Day <= maxPrice.Value);
            }

            var products = await query.ToListAsync();

            ViewBag.Categories = await _db.Products
                .Select(p => p.Tag)
                .Distinct()
                .Where(t => !string.IsNullOrEmpty(t))
                .ToListAsync();

            ViewBag.SelectedCategory = category;
            ViewBag.SearchString = searchString;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View(products);
        }

        // --- ДЕТАЛИ ТОВАРА ---
        public async Task<IActionResult> ProductDetails(int id)
        {
            var product = await _db.Products
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // --- ПОКУПКА ---
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Buy(int productId, int duration)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var product = await _db.Products.FindAsync(productId);
            if (product == null) return NotFound();

            // 1. Рассчитываем финальную цену
            decimal finalPrice = duration switch
            {
                1 => product.Price1Day,
                7 => product.Price7Days,
                30 => product.Price30Days,
                365 => product.Price365Days,
                _ => product.Price1Day
            };

            // 2. ПРОВЕРКА БАЛАНСА
            if (user.Balance < finalPrice)
            {
                TempData["Error"] = "Недостаточно средств на балансе для совершения покупки.";
                return RedirectToAction("ProductDetails", new { id = productId });
            }

            // 3. СПИСАНИЕ СРЕДСТВ: Уменьшаем баланс в памяти объекта
            user.Balance -= finalPrice;

            var order = new Order
            {
                UserId = user.Id,
                ProductId = product.Id,
                PurchaseDate = DateTime.UtcNow,
                PricePaid = finalPrice,
                GeneratedKey = Guid.NewGuid().ToString("N").ToUpper().Substring(0, 16),
                DownloadUrlAtPurchase = product.DownloadUrl
            };

            // 4. СОХРАНЕНИЕ: Обновляем пользователя и добавляем заказ в БД
            _db.Users.Update(user);
            _db.Orders.Add(order);

            // Фиксируем все изменения в PostgreSQL
            await _db.SaveChangesAsync();

            return RedirectToAction("History");
        }

        // --- ИСТОРИЯ ПОКУПОК ---
        [Authorize]
        public async Task<IActionResult> History()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var history = await _db.Orders
                .Where(o => o.UserId == user.Id)
                .Include(o => o.Product)
                .OrderByDescending(o => o.PurchaseDate)
                .ToListAsync();

            return View(history);
        }

        // --- ОЧИСТКА ИСТОРИИ ---
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ClearHistory()
        {
            var allOrders = await _db.Orders.ToListAsync();
            if (allOrders.Any())
            {
                _db.Orders.RemoveRange(allOrders);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("History");
        }

        [Authorize]
        public async Task<IActionResult> OrderDetails(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var order = await _db.Orders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == user.Id);

            if (order == null) return NotFound();

            return View(order);
        }

        // --- ОТЗЫВЫ ---
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddReview(int ProductId, int Rating, string Text)
        {
            if (string.IsNullOrEmpty(Text)) return RedirectToAction("ProductDetails", new { id = ProductId });

            var review = new Review
            {
                ProductId = ProductId,
                UserName = User.Identity.Name,
                Rating = Rating,
                Text = Text,
                DateCreated = DateTime.Now
            };

            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            return RedirectToAction("ProductDetails", new { id = ProductId });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _db.Reviews.FindAsync(id);
            if (review == null) return NotFound();

            _db.Reviews.Remove(review);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}