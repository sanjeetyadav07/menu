using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // required for ToListAsync
using menu.data;
using menu.Models;

namespace menu.Controllers
{
    public class MenuController : Controller
    {
        private readonly menuContext _context;

        public MenuController(menuContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dishes = await _context.Dishes.ToListAsync();
            return View(dishes);
        }
    }
}
