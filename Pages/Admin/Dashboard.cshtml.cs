using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;

namespace MovieWatchlist.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IndexModel(AppDbContext db) => _db = db;

        public int TotalUsers { get; set; }
        public int TotalMovies { get; set; }
        public int TotalReviews { get; set; }

        public async Task OnGetAsync()
        {
            TotalUsers = await _db.Users.CountAsync();
            TotalMovies = await _db.Movies.CountAsync();
            TotalReviews = await _db.Reviews.IgnoreQueryFilters().CountAsync();
        }
    }
}