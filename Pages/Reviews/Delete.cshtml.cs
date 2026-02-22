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
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Review Review { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
            if (review == null) return NotFound();

            Review = review;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == Review.Id && r.UserId == userId);
            if (review == null) return NotFound();

            var movieId = review.MovieId;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Movies/Details", new { id = movieId });
        }
    }
}