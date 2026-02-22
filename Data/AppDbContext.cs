using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

       public DbSet<Movie> Movies => Set<Movie>();
public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();
public DbSet<Review> Reviews => Set<Review>();

 }
}