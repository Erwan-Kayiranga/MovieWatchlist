using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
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
        public WatchlistItem WatchlistItem { get; set; } = new();

        public IActionResult OnGet()
        {
            ViewData["MovieId"] = new SelectList(_context.Movies.ToList(), "Id", "Title");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // IMPORTANT:
            // If your model has [Required] on UserId/AddedAt or navigation properties,
            // ModelState will fail BEFORE we set them unless we remove them.
            ModelState.Remove("WatchlistItem.UserId");
            ModelState.Remove("WatchlistItem.AddedAt");
            ModelState.Remove("WatchlistItem.Movie"); // if Movie nav is marked required anywhere

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                // if something is wrong with auth, force login
                return Challenge();
            }

            WatchlistItem.UserId = userId;
            WatchlistItem.AddedAt = DateTime.UtcNow;

            if (!ModelState.IsValid)
            {
                // repopulate dropdown when returning the page
                ViewData["MovieId"] = new SelectList(_context.Movies.ToList(), "Id", "Title");
                return Page();
            }

            _context.WatchlistItems.Add(WatchlistItem);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}