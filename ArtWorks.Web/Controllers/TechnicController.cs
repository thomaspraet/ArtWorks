using ArtWorks.Web.Data;
using ArtWorks.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ArtWorks.Web.Controllers
{
    public class TechnicController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TechnicController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var technics = _context.Technics.ToList();
            return View(technics);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public IActionResult CreatePOST(Technic technic)
        {
            if (ModelState.IsValid)
            {
                _context.Technics.Add(technic);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }
        public IActionResult Edit(int? id)
        {
            if(id == null || id == 0)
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
        [ActionName("Edit")]
        public IActionResult EditPOST(Technic technic)
        {
            if (ModelState.IsValid)
            {
                _context.Technics.Update(technic);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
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
        [ActionName("Delete")]
        public IActionResult DeletePOST(int id)
        {
            var technic = _context.Technics.Find(id);
            if (technic == null)
            {
                return NotFound();
            }
            _context.Technics.Remove(technic);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
