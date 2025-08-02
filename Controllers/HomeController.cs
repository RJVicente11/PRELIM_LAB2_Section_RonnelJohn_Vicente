using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PropertyEncapsulation.Models;

namespace PropertyEncapsulation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Book object
            var book = new Book
            {
                Id = 1,
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald"
            };

            // Customer object
            var customer = new Customer
            {
                FirstName = "John",
                LastName = "Doe",
                MiddleName = "A.",
                Title = "Mr.",
                Email = "john.doe@example.com"
            };

            // Passing a tuple to the view
            var model = Tuple.Create(book, customer);
            return View(model);
        }

        public IActionResult Privacy()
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
