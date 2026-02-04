using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mln111.Models;

namespace Mln111.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly TrietHocContext _context;

        public ArticlesController(TrietHocContext context)
        {
            _context = context;
        }

        // GET: Articles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var article = await _context.Articles
                .Include(a => a.Category)
                .Include(a => a.Comments.OrderByDescending(c => c.CreatedDate))
                .FirstOrDefaultAsync(m => m.Id == id);

            if (article == null) return NotFound();

            // Increment view count (optional)
            article.ViewCount = (article.ViewCount ?? 0) + 1;
            await _context.SaveChangesAsync();

            return View(article);
        }

        // GET: Articles/ByCategory?id=5
        public async Task<IActionResult> ByCategory(int? id)
        {
            if (id == null) return RedirectToAction("Index", "Home");

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            var articles = await _context.Articles
                .Where(a => a.CategoryId == id)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();

            ViewData["CategoryName"] = category.Name;
            return View(articles);
        }
        // GET: Articles/Search?keyword=abc
        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return RedirectToAction("Index", "Home");

            var articles = await _context.Articles
                .Include(a => a.Category)
                .Where(a => a.Title.Contains(keyword) || a.Summary.Contains(keyword) || a.AuthorName.Contains(keyword))
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();

            ViewData["Keyword"] = keyword;
            return View(articles);
        }
        [HttpPost]
        public async Task<IActionResult> AddComment(int ArticleId, string AuthorName, string Email, string Content)
        {
            if (string.IsNullOrWhiteSpace(AuthorName) || string.IsNullOrWhiteSpace(Content))
            {
                // In a real app, you'd show an error. For now, just redirect back.
                return RedirectToAction("Details", new { id = ArticleId });
            }

            var comment = new Comment
            {
                ArticleId = ArticleId,
                AuthorName = AuthorName,
                Email = Email,
                Content = Content,
                CreatedDate = DateTime.Now
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = ArticleId });
        }
    }
}
