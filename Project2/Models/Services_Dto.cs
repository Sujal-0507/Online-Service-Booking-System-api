using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Project2.Models
{
    public class Services_Dto
    {
        public int ServiceId { get; set; }

        public int CategoryId { get; set; }

        [Required]
        public string? ServiceName { get; set; }

        public IFormFile? ServiceImage { get; set; }

        public decimal Price { get; set; }

        public int DurationMinutes { get; set; }

        public string? Description { get; set; }

        [Required]
        public string? Status { get; set; }
    }
    public class InsertServiceDto
    {
        public int CategoryId { get; set; }

        [Required]
        public string? ServiceName { get; set; }

        public IFormFile? ServiceImage { get; set; }

        public decimal Price { get; set; }

        public int DurationMinutes { get; set; }

        public string? Description { get; set; }

        public string? Status { get; set; }
    }

}