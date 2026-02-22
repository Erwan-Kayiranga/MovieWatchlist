using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MovieWatchlist.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        // SQLite database file in the project folder
        optionsBuilder.UseSqlite("Data Source=moviewatchlist.db");

        return new AppDbContext(optionsBuilder.Options);
    }
}