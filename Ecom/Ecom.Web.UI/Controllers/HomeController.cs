using System.Diagnostics;
using Ecom.Web.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Web.UI.Controllers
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
            //root
            return View();
        }

        public IActionResult Aboutus()
        { //Home/Aboutus
            return View();
        }
        public IActionResult Contactus()
        {
            //Home/Contactus
            return View();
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
