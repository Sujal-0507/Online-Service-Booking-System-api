using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project2.Models
{
    public class ServiceCategory_Dto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? CategoryId { get; set; }   // nullable

        public string? CategoryName { get; set; }

        public string? Status { get; set; }

        public string? CategoryImage { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}