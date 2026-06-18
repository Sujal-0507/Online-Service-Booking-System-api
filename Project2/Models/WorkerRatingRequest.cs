using System.ComponentModel.DataAnnotations;

namespace ServiceDB.Models
{
    public class WorkerRatingRequest
    {
        [Required]
        public int WorkerId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(500)]
        public string? Review { get; set; }

        // Mapped exactly to your registration profile field variable name
        public string? UserProfile { get; set; }
    }
}