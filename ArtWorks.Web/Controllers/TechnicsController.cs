using ArtWorks.Web.Data;
using ArtWorks.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ArtWorks.Web.Controllers
{
    public class TechnicsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TechnicsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var technics = _context.Technics.ToList();
            return View("Index", technics);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public IActionResult CreatePOST(Technics technics)
        {
            _context.Technics.Add(technics);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
