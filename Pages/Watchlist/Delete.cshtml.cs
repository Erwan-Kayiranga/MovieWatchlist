using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Pages.Watchlist
{
    public class DeleteModel : PageModel
    {
        private readonly MovieWatchlist.Data.AppDbContext _context;

        public DeleteModel(MovieWatchlist.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public WatchlistItem WatchlistItem { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var watchlistitem = await _context.WatchlistItems.FirstOrDefaultAsync(m => m.Id == id);

            if (watchlistitem == null)
            {
                return NotFound();
            }
            else
            {
                WatchlistItem = watchlistitem;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var watchlistitem = await _context.WatchlistItems.FindAsync(id);
            if (watchlistitem != null)
            {
                WatchlistItem = watchlistitem;
                _context.WatchlistItems.Remove(WatchlistItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
