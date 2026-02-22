using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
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

        public IList<WatchlistItem> WatchlistItems { get; set; } = new List<WatchlistItem>();

        public async Task OnGetAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            WatchlistItems = await _context.WatchlistItems
                .Where(w => w.UserId == userId)
                .Include(w => w.Movie)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();
        }
    }
}