using ArtWorks.Business.Services.IServices;
using ArtWorks.DataAccess.Data;
using ArtWorks.Models;
using Microsoft.AspNetCore.Mvc;

namespace ArtWorks.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TechnicController : Controller
    {
        private readonly ITechnicService _technicService;

        public TechnicController(ITechnicService technicService)
        {
            _technicService = technicService;
        }
        public async Task<IActionResult> Index()
        {
            var technics = await _technicService.GetAllTechnicsAsync();
            return View(technics);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public async Task<IActionResult> CreatePOST(Technic technic)
        {
            if (ModelState.IsValid)
            {
                await _technicService.CreateTechnicAsync(technic);
                return RedirectToAction("Index");
            }
            return View();
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null || id == 0)
            {
                return NotFound();
            }
            var technic = await _technicService.GetTechnicByIdAsync(id.Value);
            if (technic == null)
            {
                return NotFound();
            }
            return View(technic);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Edit")]
        public async Task<IActionResult> EditPOST(Technic technic)
        {
            if (ModelState.IsValid)
            {
                await _technicService.EditTechnicAsync(technic);
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var technic = await _technicService.GetTechnicByIdAsync(id.Value);
            if (technic == null)
            {
                return NotFound();
            }
            return View(technic);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeletePOST(int id)
        {
            await _technicService.DeleteTechnicAsync(id);
            return RedirectToAction("Index");
        }
    }
}
