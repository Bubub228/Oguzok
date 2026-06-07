using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OguzokShop.Data;
using OguzokShop.Models;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace OguzokShop.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index() => RedirectToAction(nameof(Products));

        public async Task<IActionResult> Products()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            ViewBag.ExistingCategories = await _context.Products
                .Select(p => p.Tag)
                .Distinct()
                .Where(t => !string.IsNullOrEmpty(t))
                .ToListAsync();

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(Product product, string NewCategory, IFormFile? ImageFile)
        {
            ModelState.Remove("NewCategory");
            ModelState.Remove("Tag");
            ModelState.Remove("Reviews");
            ModelState.Remove("Orders");
            ModelState.Remove("ImageFile");

            // Логика загрузки файла
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }
                product.ImagePath = "/images/products/" + fileName; // Устанавливаем локальный путь
            }

            if (!string.IsNullOrWhiteSpace(NewCategory))
            {
                product.Tag = NewCategory.Trim();
            }

            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Products));
            }

            ViewBag.ExistingCategories = await _context.Products.Select(p => p.Tag).Distinct().ToListAsync();
            return View(product);
        }

        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            ViewBag.ExistingCategories = await _context.Products
                .Select(p => p.Tag)
                .Distinct()
                .Where(t => !string.IsNullOrEmpty(t))
                .ToListAsync();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(Product product, string NewCategory, IFormFile? ImageFile)
        {
            ModelState.Remove("NewCategory");
            ModelState.Remove("Tag");
            ModelState.Remove("Reviews");
            ModelState.Remove("Orders");

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }
                product.ImagePath = "/images/products/" + fileName;
            }

            if (!string.IsNullOrWhiteSpace(NewCategory))
            {
                product.Tag = NewCategory.Trim();
            }

            if (ModelState.IsValid)
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Products)); // Редирект в админку
            }

            ViewBag.ExistingCategories = await _context.Products.Select(p => p.Tag).Distinct().ToListAsync();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Products));
        }
    }
}