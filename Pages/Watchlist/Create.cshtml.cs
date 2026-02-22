using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Pages.Watchlist
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public WatchlistItem WatchlistItem { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Hide movies already in watchlist for this user (watched OR not watched)
            var existingMovieIds = await _context.WatchlistItems
                .Where(w => w.UserId == userId)
                .Select(w => w.MovieId)
                .ToListAsync();

            var moviesToShow = await _context.Movies
                .Where(m => !existingMovieIds.Contains(m.Id))
                .OrderBy(m => m.Title)
                .ToListAsync();

            ViewData["MovieId"] = new SelectList(moviesToShow, "Id", "Title");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // These are set server-side
            WatchlistItem.UserId = userId!;
            WatchlistItem.Watched = false;
            WatchlistItem.AddedAt = DateTime.UtcNow;

            // Prevent validation from complaining about server-set fields
            ModelState.Remove("WatchlistItem.UserId");
            ModelState.Remove("WatchlistItem.AddedAt");
            ModelState.Remove("WatchlistItem.Movie");

            if (!ModelState.IsValid)
            {
                // Reload dropdown same as GET
                var existingMovieIds = await _context.WatchlistItems
                    .Where(w => w.UserId == userId)
                    .Select(w => w.MovieId)
                    .ToListAsync();

                var moviesToShow = await _context.Movies
                    .Where(m => !existingMovieIds.Contains(m.Id))
                    .OrderBy(m => m.Title)
                    .ToListAsync();

                ViewData["MovieId"] = new SelectList(moviesToShow, "Id", "Title");
                return Page();
            }

            // If already exists, do nothing (or redirect)
            var exists = await _context.WatchlistItems
                .AnyAsync(w => w.UserId == userId && w.MovieId == WatchlistItem.MovieId);

            if (!exists)
            {
                _context.WatchlistItems.Add(WatchlistItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}