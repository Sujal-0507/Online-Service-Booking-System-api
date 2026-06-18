using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project2.Models
{
    public class User_Dto
    {
        // ================= USER ENTITY =================
        public class User
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int UserId { get; set; }

            public string? UserProfile { get; set; }

            [Required]
            public string? UserName { get; set; }

            [Required, EmailAddress]
            public string? Email { get; set; }

            public string? Password { get; set; }

            [Required]
            public string? Phone { get; set; }

            public string? Role { get; set; }

            public string? Status { get; set; }

            public DateTime CreatedAt { get; set; }
        }

        // ================= REGISTER =================
        public class RegisterUserRequest
        {
            public IFormFile? UserProfile { get; set; }

            [Required]
            public string? UserName { get; set; }

            [Required, EmailAddress]
            public string? Email { get; set; }

            [Required]
            public string? Password { get; set; }

            [Required]
            public string? Phone { get; set; }
        }

        // ================= UPDATE =================
        public class UpdateUserRequest
        {
            [Required]
            public int UserId { get; set; }

            public IFormFile? UserProfile { get; set; }

            public string? UserName { get; set; }

            [EmailAddress]
            public string? Email { get; set; }

            public string? Password { get; set; }

            public string? Phone { get; set; }

            public string? Status { get; set; }
        }

        // ================= LOGIN =================
        public class UserLoginDto
        {
            [Required, EmailAddress]
            public string Email { get; set; } = "";

            [Required]
            public string Password { get; set; } = "";
        }

        public class AdminLoginDto
        {
            [Required, EmailAddress]
            public string Email { get; set; } = "";

            [Required]
            public string Password { get; set; } = "";
        }

        // ================= VERIFY OTP =================
        public class VerifyOtpDto
        {
            [Required, EmailAddress]
            public string Email { get; set; } = "";

            [Required]
            public string OTP { get; set; } = "";
        }

        // ================= FORGOT PASSWORD =================
        public class ForgotPasswordDto
        {
            [Required, EmailAddress]
            public string Email { get; set; } = "";
        }

        // ================= RESET PASSWORD =================
public class ResetPasswordDto
{
    public string Email { get; set; }
    public string OTP { get; set; }   // ✅ ADD THIS
    public string NewPassword { get; set; }
}

        // ================= LOGOUT =================
        public class LogoutDto
        {
            [Required]
            public int UserId { get; set; }
        }
    }
}