using _16Clothing.DAL;
using _16Clothing.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading.Tasks;

namespace _16Clothing.Controllers
{
    public class HomeController : Controller
    {
        
            private readonly AppDbContext _context;
       

            public HomeController(AppDbContext context)
            {
                _context = context;
            }


            public async Task<IActionResult> Index()
            {
                List<Product> products = await _context.Products.ToListAsync();
                return View(products);
            }


        }
    }

