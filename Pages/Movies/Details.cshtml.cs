using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Pages.Movies
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }

        public Movie Movie { get; set; } = default!;
        public IList<Review> Reviews { get; set; } = new List<Review>();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);
            if (Movie == null) return NotFound();

            Reviews = await _context.Reviews
                .Where(r => r.MovieId == Movie.Id)
                .Include(r => r.User) // enables r.User.Email
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Page();
        }
    }
}