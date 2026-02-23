using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Data.Models
{
    public class Review
    {
        public int Id { get; set; }

        
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }

        public string UserId { get; set; } = "";

        // Use your ApplicationUser (not IdentityUser) so you can show Email easily
        public ApplicationUser? User { get; set; }

        [Range(1, 10)]
        public int Rating { get; set; }

        [Required, StringLength(1000)]
        public string Comment { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ✅ Soft delete / moderation
        public bool IsHidden { get; set; } = false;
        public DateTime? HiddenAt { get; set; }
    }
}