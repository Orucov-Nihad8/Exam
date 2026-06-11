using System.Diagnostics;
using System.Threading.Tasks;
using Awesome.Data;
using Awesome.Models;
using Awesome.Models.Base;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Awesome.Controllers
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
            List<Employer> employers = await _context.Employers.ToListAsync();
            return View(employers);
        }

    }
}
