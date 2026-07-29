using LMSystem.Data;
using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly LibraryContext _context;
        public HomeController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Home / Home/Index — landing page with a handful of featured books
        // and any library announcements.
        public async Task<IActionResult> Index()
        {
            var featuredBooks = await _context.Books13
                .AsNoTracking()
                .OrderByDescending(b => b.BookId)
                .Take(3)
                .ToListAsync();

            return View(featuredBooks);
        }

        public IActionResult Error()
        {
            return View("~/Views/Shared/Error.cshtml");
        }
    }
}
