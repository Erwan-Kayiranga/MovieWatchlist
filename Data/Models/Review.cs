using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MovieWatchlist.Data.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }

        [Required]
        public string UserId { get; set; } = "";
        public IdentityUser? User { get; set; }   // <-- THIS enables User.Email

        [Range(1, 10)]
        public int Rating { get; set; }

        [Required, StringLength(1000)]
        public string Comment { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}