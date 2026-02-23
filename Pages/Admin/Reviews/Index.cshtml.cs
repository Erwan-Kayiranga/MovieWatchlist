using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Pages.Admin.Reviews
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Review> Reviews { get; set; } = new List<Review>();

        public async Task OnGetAsync()
        {
            // IMPORTANT: show also hidden reviews for admin
            Reviews = await _context.Reviews
                .IgnoreQueryFilters()
                .Include(r => r.Movie)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostToggleHideAsync(int id)
        {
            var review = await _context.Reviews
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null) return NotFound();

            review.IsHidden = !review.IsHidden;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var review = await _context.Reviews
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null) return NotFound();

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}