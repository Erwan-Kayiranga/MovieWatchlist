using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MovieWatchlist.Data.Models
{
   [Index(nameof(UserId), nameof(MovieId), IsUnique = true)]
public class WatchlistItem
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int MovieId { get; set; }
    public Movie? Movie { get; set; }
    public bool Watched { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
}