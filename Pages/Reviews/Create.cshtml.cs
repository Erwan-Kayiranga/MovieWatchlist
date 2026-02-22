using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;
using MovieWatchlist.Data.Models;
using System.Security.Claims;

namespace MovieWatchlist.Pages.Reviews
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;
        public CreateModel(AppDbContext context) => _context = context;

        [BindProperty]
        public Review Review { get; set; } = default!;

        public IActionResult OnGet(int movieId)
        {
            // Pre-fill MovieId so the form knows which movie we review
            Review = new Review { MovieId = movieId };
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            Review.UserId = userId;
            Review.CreatedAt = DateTime.UtcNow;

            if (!ModelState.IsValid)
                return Page();

            // Check if user already reviewed this movie
            var existing = await _context.Reviews
                .FirstOrDefaultAsync(r => r.MovieId == Review.MovieId && r.UserId == userId);

            if (existing != null)
            {
                // UPDATE existing review (this is the “new review” behavior)
                existing.Rating = Review.Rating;
                existing.Comment = Review.Comment;
                existing.CreatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
            }
            else
            {
                // INSERT first review
                _context.Reviews.Add(Review);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("/Movies/Details", new { id = Review.MovieId });
        }
    }
}