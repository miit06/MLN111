using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mln111.Models;
using System.Diagnostics;

namespace Mln111.Controllers
{
    public class HomeController : Controller
    {
        private readonly TrietHocContext _context;

        public HomeController(TrietHocContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Fetch latest articles (e.g. 10 most recent)
            var articles = await _context.Articles
                .Include(a => a.Category)
                .OrderByDescending(a => a.CreatedDate)
                .Take(10)
                .ToListAsync();

            return View(articles);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
