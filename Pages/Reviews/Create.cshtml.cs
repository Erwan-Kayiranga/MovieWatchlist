using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Pages.Reviews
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
        public Review Review { get; set; } = new();

        public Movie Movie { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int movieId)
        {
            Movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == movieId);
            if (Movie == null) return NotFound();

            Review.MovieId = movieId; // crucial for POST
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            // Movie must exist
            var movieExists = await _context.Movies.AnyAsync(m => m.Id == Review.MovieId);
            if (!movieExists) return NotFound();

            if (!ModelState.IsValid)
            {
                Movie = await _context.Movies.FirstAsync(m => m.Id == Review.MovieId);
                return Page();
            }

            // Optional: allow only one review per user per movie
            var already = await _context.Reviews.AnyAsync(r => r.MovieId == Review.MovieId && r.UserId == userId);
            if (already)
            {
                ModelState.AddModelError(string.Empty, "You already reviewed this movie. Please edit your existing review.");
                Movie = await _context.Movies.FirstAsync(m => m.Id == Review.MovieId);
                return Page();
            }

            Review.UserId = userId;
            Review.CreatedAt = DateTime.UtcNow;

            _context.Reviews.Add(Review);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Movies/Details", new { id = Review.MovieId });
        }
    }
}