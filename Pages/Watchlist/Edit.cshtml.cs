using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Pages.Watchlist
{
    public class EditModel : PageModel
    {
        private readonly MovieWatchlist.Data.AppDbContext _context;

        public EditModel(MovieWatchlist.Data.AppDbContext context)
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

            var watchlistitem =  await _context.WatchlistItems.FirstOrDefaultAsync(m => m.Id == id);
            if (watchlistitem == null)
            {
                return NotFound();
            }
            WatchlistItem = watchlistitem;
           ViewData["MovieId"] = new SelectList(_context.Movies, "Id", "Genre");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(WatchlistItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WatchlistItemExists(WatchlistItem.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool WatchlistItemExists(int id)
        {
            return _context.WatchlistItems.Any(e => e.Id == id);
        }
    }
}
