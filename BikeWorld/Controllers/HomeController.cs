using BikeWorld.Data;
using BikeWorld.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BikeWorld.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ForUs()
        {
            return View();
        }

        public IActionResult Promotion()
        {
            var products = _context.Products
                .Include(p => p.TypeVelos)
                .Where(p => p.Description == "намален продукт")
                .OrderBy(p => p.Name)
                .ToList();

            return View(products);
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}