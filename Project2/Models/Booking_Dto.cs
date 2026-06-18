using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Project2.Models
{
    public class Booking_Dto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [BindNever]
        public int BookingId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int ServiceId { get; set; }

        public int? WorkerId { get; set; }

        [Required]
        public DateTime? BookingDate { get; set; }

        public string? TimeSlot { get; set; }
        public string? FullAddress { get; set; }
        public string? Area { get; set; }
        public string? Pincode { get; set; }

        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public decimal TotalAmount { get; set; }

        public string? Status { get; set; }
        public string? StatusMessage { get; set; }

        public string? CustomerName { get; set; }
        public string? WorkerName { get; set; }

        //  ADDED FIELD
        public string? UserProfile { get; set; }

        public string? ServiceName { get; set; }
        public string? ServiceImage { get; set; }

        public DateTime? CreatedAt { get; set; }

        public string? WorkerPhone { get; set; }

        public int? TotalMinutes { get; set; }

        public string? PaymentStatus { get; set; }
    }

    public class EndWorkRequest
    {
        public int BookingId { get; set; }
    }

    public class VerifyOtpRequest
    {
        public int BookingId { get; set; }
        public int Otp { get; set; }
    }

    public class TodayWorkerJobDto
    {
        public int BookingId { get; set; }
        public string CustomerName { get; set; }
        public string ServiceName { get; set; }
        public string ServiceImage { get; set; }
        public string FullAddress { get; set; }
        public string TimeSlot { get; set; }
        public string Status { get; set; }
    }

    public class WorkerDashboardResponseDto
    {
        public int WorkerId { get; set; }
        public int TotalJobs { get; set; }
        public int CompletedJobs { get; set; }
        public int PendingJobs { get; set; }
    }

    public class CustomerDashboardModel
    {
        public int CustomerId { get; set; }
        public int TotalBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int ActiveBookings { get; set; }
        public int CancelledBookings { get; set; }
    }
}