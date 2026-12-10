using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebDogApp.Models;
using WebDogApp.Models.Breed;

namespace WebDogApp.Controllers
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
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

       
    }
}
