using System.ComponentModel.DataAnnotations;

namespace MovieWatchlist.Data.Models
{
    public class WatchlistItem
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = default!;

        [Required]
        public int MovieId { get; set; }
        public Movie Movie { get; set; } = default!;

        public bool Watched { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}