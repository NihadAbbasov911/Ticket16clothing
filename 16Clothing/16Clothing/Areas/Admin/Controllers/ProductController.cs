using _16Clothing.Areas.Admin.ViewModels.Product;
using _16Clothing.DAL;
using _16Clothing.Models;
using _16Clothing.Utilities.Enums;
using _16Clothing.Utilities.Extentions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace _16Clothing.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext context, IWebHostEnvironment env = null)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> products = await _context.Products.ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            if (product.Photo == null)
            {
                ModelState.AddModelError("Photo", "Image must be selected ");
                return View(product);
            }

            if (!product.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "Image type is not suitable");
                return View(product);
            }
            if (product.Photo.ValidateSize(FileSize.KB, 2))
            {
                ModelState.AddModelError("Photo", "Image size is not suitable");
            }
            product.ImageUrl = await product.Photo.CreateFile(_env.WebRootPath, "assets", "images");

            _context.Products.Add(product);
            await _context.SaveChangesAsync();



            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();

            }
            UpdateProductVM updateProductVM = new UpdateProductVM()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl,


            };

            return View(updateProductVM);

        }
        [HttpPost]
        public async Task<IActionResult> Update(int id, UpdateProductVM updateProductVM)
        {
            if (id != updateProductVM.Id)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return View(updateProductVM);
            }
            var dbproduct = await _context.Products.FindAsync(id);
            if (dbproduct == null) {
                return NotFound();
            }
            if (updateProductVM.Photo != null)
            {
                if (!updateProductVM.Photo.ValidateType("image"))
                {
                    ModelState.AddModelError("Photo", "The image type is not suitable");
                    return View(updateProductVM);
                }
                if (updateProductVM.Photo.ValidateSize(FileSize.MB, 2))
                {
                    ModelState.AddModelError("Photo", "The image size is not suitable");
                    return View(updateProductVM);
                }
                if (dbproduct.ImageUrl != null)
                {
                    dbproduct.ImageUrl.DeleteFile(_env.WebRootPath, "assets", "images");
                }
                dbproduct.ImageUrl = await updateProductVM.Photo.CreateFile(_env.WebRootPath, "assets", "images");


            }
            dbproduct.Name = updateProductVM.Name;
            dbproduct.Description = updateProductVM.Description;
            dbproduct.Price = updateProductVM.Price;
            await _context.SaveChangesAsync();


            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var dbproduct= await _context.Products.FindAsync(id);
            if (dbproduct == null) { 
                return NotFound();
            }
            if (!string.IsNullOrEmpty(dbproduct.ImageUrl)) 
            {
                dbproduct.ImageUrl.DeleteFile(_env.WebRootPath, "assets", "images");

            }
            _context.Products.Remove(dbproduct);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
