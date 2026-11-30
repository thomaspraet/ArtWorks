using ArtWorks.Web.Data;
using ArtWorks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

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
        public IActionResult Update(int? id)
        {
            if (id == 0 || id == null)
            {
                return NotFound();
            }

            var technic = _context.Technics.Find(id);
            if (technic == null)
            {
                return NotFound();
            }

            return View(technic);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Update")]
        public IActionResult UpdatePOST(Technics technics)
        {
            if (ModelState.IsValid)
            {
                _context.Technics.Update(technics);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }
        
    }
}
