using System.ComponentModel.DataAnnotations;

namespace MovieWatchlist.Data.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = default!;

        [Range(1888, 2100)]
        public int Year { get; set; }

        [StringLength(50)]
        public string? Genre { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<WatchlistItem> WatchlistItems { get; set; } = new List<WatchlistItem>();
    }
}