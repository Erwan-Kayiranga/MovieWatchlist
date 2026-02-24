using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class DashboardModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardModel(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public int TotalUsers { get; set; }
        public int TotalMovies { get; set; }
        public int TotalReviews { get; set; }

        public async Task OnGetAsync()
        {
            TotalUsers = await _userManager.Users.CountAsync();
            TotalMovies = await _context.Movies.CountAsync();
            TotalReviews = await _context.Reviews.IgnoreQueryFilters().CountAsync(); 
            // IgnoreQueryFilters so hidden reviews count too
        }
    }
}