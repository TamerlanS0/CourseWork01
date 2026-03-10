using System.ComponentModel.DataAnnotations;

namespace MovieTrackerAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string? ProfilePictureUrl { get; set; }

        [Required]
        public string Role { get; set; } = "Viewer";

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}