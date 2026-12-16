using ArtWorks.Business.Services.IServices;
using ArtWorks.DataAccess.Data;
using ArtWorks.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ArtWorks.Business.Services;

namespace ArtWorks.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IArtistService _artistService;
        private readonly ITechnicService _technicService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IProductService productService, IArtistService artistService, ITechnicService technicService, IWebHostEnvironment webHostEnvironment)
        {
            _productService = productService;
            _artistService = artistService;
            _technicService = technicService;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync(true, true);
            return View(products);
        }

        public async Task<IActionResult> CreUp(int? id)
        {
            IEnumerable<SelectListItem> artistList = (await _artistService.GetAllArtistsAsync()).Select(c => new SelectListItem
            {
                Text = c.FirstName + " " + c.LastName,
                Value = c.Id.ToString(),
            });
            IEnumerable<SelectListItem> technicList = (await _technicService.GetAllTechnicsAsync()).Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString(),
            });
            ViewData["ArtistList"] = artistList;
            ViewData["TechnicList"] = technicList;


            if (id == null || id == 0)
            {
                return View(new Product());
            }
            else
            {
                var product = await _productService.GetProductByIdAsync(id.Value);
                return View(product);
            }


        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("CreUp")]
        public async Task<IActionResult> CreUpPOST(Product product, IFormFile? file)
        {
            if (ModelState.IsValid)
            {

                string wwwRootPath = _webHostEnvironment.WebRootPath;

                if (file != null)
                {
                    var uploads = Path.Combine(wwwRootPath, @"images\products");
                    var fileName = file.FileName;
                    using (var fileStreams = new FileStream(Path.Combine(uploads, fileName), FileMode.Create))
                    {
                        file.CopyTo(fileStreams);
                    }
                    product.ImageUrl = (@"\images\products\" + fileName).Replace("\\", "/");
                }

                if (product.Id == 0 || product.Id == null)
                {
                    await _productService.CreateProductAsync(product);
                }
                else
                {
                    await _productService.EditProductAsync(product);
                }
                return RedirectToAction("Index");
            }
        else
        {
            IEnumerable<SelectListItem> artistList = (await _artistService.GetAllArtistsAsync()).Select(c => new SelectListItem
                {
                    Text = c.FirstName + " " + c.LastName,
                    Value = c.Id.ToString(),
                });
            IEnumerable<SelectListItem> technicList = (await _technicService.GetAllTechnicsAsync()).Select(c => new SelectListItem
        {
            Text = c.Name,
            Value = c.Id.ToString(),
        });
        ViewData["ArtistList"] = artistList;
        ViewData["TechnicList"] = technicList;
    }
        return View();
}


public async Task<IActionResult> Delete(int? id)
{
    if (id == null || id == 0)
    {
        return NotFound();
    }
    var product = await _productService.GetProductByIdAsync(id.Value);
    if (product == null)
    {
        return NotFound();
    }
    return View(product);
}
[HttpPost]
[ValidateAntiForgeryToken]
[ActionName("Delete")]
public async Task<IActionResult> DeletePOST(int id)
{
    await _productService.DeleteProductAsync(id);
    return RedirectToAction("Index");
}
    }
}
