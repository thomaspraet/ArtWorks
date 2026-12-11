using ArtWorks.Business.Services.IServices;
using ArtWorks.DataAccess.Data;
using ArtWorks.Models;
using Microsoft.AspNetCore.Mvc;

namespace ArtWorks.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ArtistController : Controller
    {
        private readonly IArtistService _artistService;

        public ArtistController(IArtistService artistService)
        {
            _artistService = artistService;
        }
        public async Task<IActionResult> Index()
        {
            var artists = await _artistService.GetAllArtistsAsync();
            return View(artists);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public async Task<IActionResult> CreatePOST(Artist artist)
        {
            if (ModelState.IsValid)
            {
                await _artistService.CreateArtistAsync(artist);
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
            var artist = await _artistService.GetArtistByIdAsync(id.Value);
            if (artist == null)
            {
                return NotFound();
            }
            return View(artist);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Edit")]
        public async Task<IActionResult> EditPOST(Artist artist)
        {
            if (ModelState.IsValid)
            {
                await _artistService.EditArtistAsync(artist);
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
            var artist = await _artistService.GetArtistByIdAsync(id.Value);
            if (artist == null)
            {
                return NotFound();
            }
            return View(artist);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeletePOST(int id)
        {
            await _artistService.DeleteArtistAsync(id);
            return RedirectToAction("Index");
        }
    }
}
