using dzMVCitro.Models;
using dzMVCitro.Services;
using dzMVCitro.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace dzMVCitro.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult AddToCart(int productId)
        {
            if (productId == 0)
            {
                return NotFound();
            }

            HttpContext.Session.AddToCart(productId);

            return RedirectToAction("Index");
        }
        public IActionResult RemoveFromCart(int productId)
        {
            if(productId == 0)
            {
                return NotFound();
            }

            HttpContext.Session.RemoveFromCart(productId);
            return RedirectToAction("Index");
        }

        public IActionResult Index(string? category)
        {
            IQueryable<Product> products = _context.Products;

            if (!string.IsNullOrEmpty(category))
            {
                products = products
                    .Where(p => p.Catagory != null && p.Catagory.Name.ToLower() == category.ToLower());
            }

            var viewModel = new HomeVM
            {
                Products = products,
                Categories = _context.Catagories
            };
            return View(viewModel);
        }

        public IActionResult Bin()
        {
            var viewModel = new HomeVM
            {
                Products = _context.Products,
                Categories = _context.Catagories
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AboutUs()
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
