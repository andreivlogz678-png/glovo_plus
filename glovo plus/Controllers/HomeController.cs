using glovo_plus.Data;
using glovo_plus.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace glovo_plus.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext db;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            db = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Menu()
        {
            var products = new List<Product>(db.Products);
            //var products = new List<Product>();
            //products.Add(new Product { FileName = "RedDot_Burger.jpg", Name = "Burger and french fries", Description = "Juicy, flame-grilled beef stacked in a toasted bun with crisp lettuce, ripe tomato, and our signature house sauce.\r\n\r\nGolden, hand-cut fries seasoned to perfection—crispy on the outside, fluffy on the inside, and impossible to resist." });
            //products.Add(new Product { FileName = "hot_wings.jpg", Name = "Hot Wings", Description = "Crispy, golden hot wings tossed in a bold, spicy sauce that delivers the perfect balance of heat and flavor.\r\n\r\nServed fresh and piping hot, with a side of cool, creamy dip to tame the fire and keep you coming back for more." });
            //products.Add(new Product { FileName = "pizza_margherita.jpg", Name = "Pizza Margherita", Description = "Classic Pizza Margherita topped with rich tomato sauce, creamy fresh mozzarella, and fragrant basil leaves on a perfectly baked crust.\r\n\r\nSimple, authentic, and bursting with fresh Italian flavors in every bite." });
            return View(products);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
