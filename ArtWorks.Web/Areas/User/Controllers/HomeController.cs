using ArtWorks.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ArtWorks.Web.Areas.User.Controllers
{
    [Area("User")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Copyright()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

    }
}
