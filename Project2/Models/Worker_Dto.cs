using System;
using System.ComponentModel.DataAnnotations;

namespace Project2.Models
{
    public class Worker_Dto
    {
        public int WorkerId { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }

        public string? Address { get; set; }
        public string? Area { get; set; }
        public string? City { get; set; }
        public string? Pincode { get; set; }

        public int ExperienceYears { get; set; }
        public decimal HourlyRate { get; set; }

        public string? AvailabilityStatus { get; set; }
        public string? ApprovalStatus { get; set; }
        public string? Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? UserProfile { get; set; }

        public string? CategoryName { get; set; }

        // 🔥 ADDED FOR RATINGS: Matches SQL AverageRating field
        [Range(0.00, 5.00)]
        public decimal AverageRating { get; set; }

        // 🔥 ADDED FOR RATINGS: Matches SQL TotalReviews count field
        public int TotalReviews { get; set; }
    }

    public class WorkerInsertDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public int ExperienceYears { get; set; }

        public decimal HourlyRate { get; set; }

        public string? Address { get; set; }
        public string? Area { get; set; }
        public string? City { get; set; }
        public string? Pincode { get; set; }
    }

    public class WorkerUpdateDto
    {
        [Required]
        public int WorkerId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public decimal HourlyRate { get; set; }

        public int ExperienceYears { get; set; }

        public string? Address { get; set; }
        public string? Area { get; set; }
        public string? City { get; set; }
        public string? Pincode { get; set; }

        [Required]
        public string Status { get; set; } = "Active";
    }
}