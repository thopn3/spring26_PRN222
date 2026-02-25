using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Module2_ASP_NET_CoreEmpty_CodeFirst.Models;

namespace Module2_ASP_NET_CoreEmpty_CodeFirst.Controllers
{
    public class CategoryController : Controller
    {
        private readonly PRN222DBContext _context;
        public CategoryController(PRN222DBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Data1 = new Product { Id = 1, Name="Product 1", Price=20 };
            ViewData["Data2"] = "List of Categories";
            TempData["Data3"] = "Get all categories -> Success";

            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }
    }
}
