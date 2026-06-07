using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OguzokShop.Data;
using OguzokShop.Models;
using System.Diagnostics;


namespace OguzokShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            
            var popularProducts = await _db.Products
                .Include(p => p.Reviews)
                .OrderByDescending(p => p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0)
                .Take(3)
                .ToListAsync();

            return View(popularProducts);
        }
        public IActionResult FAQ()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }




    }
}