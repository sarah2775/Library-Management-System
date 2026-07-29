using LMSystem.Data;
using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryContext _context;
        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Books
        public async Task<IActionResult> Index(string? searchQuery, int page = 1)
        {
            int pageSize = 5; // Change this number to adjust rows per page

            // 1. Start with an IQueryable base query
            var booksQuery = _context.Books13
                .Include(b => b.BorrowRecords)
                .AsNoTracking()
                .AsQueryable();

            // 2. Apply search filter if a query exists
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var term = searchQuery.Trim().ToLower();
                booksQuery = booksQuery.Where(b =>
                    (b.Title != null && b.Title.ToLower().Contains(term)) ||
                    (b.Author != null && b.Author.ToLower().Contains(term)) ||
                    (b.ISBN != null && b.ISBN.ToLower().Contains(term))
                );
            }

            // 3. Count total items to calculate total pages
            int totalItems = await booksQuery.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Ensure page index stays within valid boundaries
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            // 4. Execute pagination database query (Skip and Take)
            var books = await booksQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 5. Construct the view model
            var viewModel = new BookListViewModel
            {
                Books = books,
                SearchQuery = searchQuery,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return View(viewModel);
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books13.FirstOrDefaultAsync(b => b.BookId == id);
            if (book == null) return NotFound();
            return View(book);
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (!ModelState.IsValid) return View(book);

            book.IsAvailable = true;
            _context.Books13.Add(book);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Successfully added the book: {book.Title}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books13.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.BookId) return NotFound();
            if (!ModelState.IsValid) return View(book);

            try
            {
                _context.Update(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully updated the book: {book.Title}.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Books13.Any(e => e.BookId == book.BookId)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books13.FirstOrDefaultAsync(b => b.BookId == id);
            if (book == null) return NotFound();
            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books13.FindAsync(id);
            if (book != null)
            {
                _context.Books13.Remove(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Successfully deleted the book: {book.Title}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
