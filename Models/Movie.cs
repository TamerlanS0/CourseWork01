using System.ComponentModel.DataAnnotations;

namespace MovieTrackerAPI.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public string Genre { get; set; }

        [Range(1800, 2100)]
        public int Year { get; set; }

        [Range(0, 10)]
        public int Rating { get; set; }

        public string? ImageUrl { get; set; }

        public string? Description { get; set; }

        public string? VideoUrl { get; set; }

        public string? CriticReview { get; set; }

        public bool Watched { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}