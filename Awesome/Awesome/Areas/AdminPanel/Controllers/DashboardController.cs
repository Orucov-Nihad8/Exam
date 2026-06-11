using Microsoft.AspNetCore.Mvc;

namespace Awesome.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}


//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace YourProjectNamespace.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    public class ProductController : Controller
//    {
//        private readonly AppDbContext _context;

//        public ProductController(AppDbContext context)
//        {
//            _context = context;
//        }

//        public async Task<IActionResult> Index()
//        {
//            var items = await _context.Products.ToListAsync();
//            return View(items);
//        }

//        [HttpGet]
//        public IActionResult Create()
//        {
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> Create(Product model)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Products.Add(model);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            return View(model);
//        }

//        [HttpGet]
//        public async Task<IActionResult> Edit(int id)
//        {
//            var item = await _context.Products.FindAsync(id);
//            if (item == null) return NotFound();
//            return View(item);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Edit(int id, Product model)
//        {
//            if (id != model.Id) return NotFound();

//            if (ModelState.IsValid)
//            {
//                _context.Products.Update(model);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            return View(model);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var item = await _context.Products.FindAsync(id);
//            if (item == null) return NotFound();

//            _context.Products.Remove(item);
//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}
