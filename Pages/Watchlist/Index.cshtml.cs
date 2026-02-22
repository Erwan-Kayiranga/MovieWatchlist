using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Pages.Watchlist
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<WatchlistItem> Planned { get; set; } = new List<WatchlistItem>();
        public IList<WatchlistItem> Watched { get; set; } = new List<WatchlistItem>();

        public async Task OnGetAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            Planned = await _context.WatchlistItems
                .Where(w => w.UserId == userId && w.Watched == false)
                .Include(w => w.Movie)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();

            Watched = await _context.WatchlistItems
                .Where(w => w.UserId == userId && w.Watched == true)
                .Include(w => w.Movie)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostMarkWatchedAsync(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var item = await _context.WatchlistItems
                .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

            if (item == null) return NotFound();

            item.Watched = true;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}