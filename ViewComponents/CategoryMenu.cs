using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mln111.Models;

namespace Mln111.ViewComponents
{
    public class CategoryMenu : ViewComponent
    {
        private readonly TrietHocContext _context;

        public CategoryMenu(TrietHocContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Get all categories and organize them in memory
            // We only fetch parent-less categories first, but we need their children.
            // Efficient way: Fetch all, then build tree. But EF Core automatically fixes up navigation if we load all.
            
            var items = await _context.Categories.OrderBy(x => x.DisplayOrder).ToListAsync();
            
            // We return only root categories to the view, the view will traverse children (InverseParent)
            var roots = items.Where(x => x.ParentId == null).ToList();
            
            return View(roots);
        }
    }
}
