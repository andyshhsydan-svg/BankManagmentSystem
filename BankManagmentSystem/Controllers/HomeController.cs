using Microsoft.AspNetCore.Mvc;

namespace BankManagmentSystem.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {
            ViewBag.Title = "MainPage";
            return View();
        }
        [Route("Dashboard")]
        public IActionResult Dashboard()
        {
            return View();
        }
    }

    }
    

