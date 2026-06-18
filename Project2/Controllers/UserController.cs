using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Project2.Models;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using static Project2.Models.User_Dto;

namespace Project2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IConfiguration _config;

        public UsersController(IConfiguration config)
        {
            _config = config;
        }

        // ================= REGISTER =================

        [HttpPost("Customer/Register")]
        public async Task<IActionResult> RegisterCustomer([FromForm] RegisterUserRequest model)
        {
            string? imagePath = await SaveImage(model.UserProfile);

            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("RegisterCustomer", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserProfile", (object?)imagePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UserName", model.UserName);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Password", model.Password);
            cmd.Parameters.AddWithValue("@Phone", model.Phone);

            con.Open();
            cmd.ExecuteNonQuery();

            return Ok(new { success = true, message = "Customer Registered Successfully" });
        }

        [HttpPost("Worker/Register")]
        public async Task<IActionResult> RegisterWorker([FromForm] RegisterUserRequest model)
        {
            string? imagePath = await SaveImage(model.UserProfile);

            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("RegisterWorker", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserProfile", (object?)imagePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UserName", model.UserName);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Password", model.Password);
            cmd.Parameters.AddWithValue("@Phone", model.Phone);

            con.Open();
            cmd.ExecuteNonQuery();

            return Ok(new { success = true, message = "Worker Registered Successfully" });
        }



        [HttpPost("Admin/Register")]
        public async Task<IActionResult> RegisterAdmin([FromForm] RegisterUserRequest model)
        {
            string? imagePath = await SaveImage(model.UserProfile);

            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("RegisterAdmin", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserProfile", (object?)imagePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UserName", model.UserName);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Password", model.Password);
            cmd.Parameters.AddWithValue("@Phone", model.Phone);

            con.Open();
            cmd.ExecuteNonQuery();

            return Ok(new { success = true, message = "Admin Registered Successfully" });
        }

        // ================= UPDATE =================

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateUser([FromForm] UpdateUserRequest model)
        {
            string? imagePath = await SaveImage(model.UserProfile);

            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("UpdateUser", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserId", model.UserId);
            cmd.Parameters.AddWithValue("@UserProfile", (object?)imagePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UserName", (object?)model.UserName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)model.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Password", (object?)model.Password ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", (object?)model.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", (object?)model.Status ?? DBNull.Value);

            con.Open();
            cmd.ExecuteNonQuery();

            return Ok(new { success = true, message = "User Updated Successfully" });
        }

        // ================= DELETE =================

        [HttpDelete("Delete/{id}")]
        public IActionResult DeleteUser(int id)
        {
            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("DeleteUser", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserId", id);

            con.Open();
            cmd.ExecuteNonQuery();

            return Ok(new { success = true, message = "User Deleted Successfully" });
        }

        // ================= SEARCH / GET =================

        [HttpGet("Search")]
        public IActionResult SearchUser(string name)
        {
            List<User_Dto.User> users = new();

            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("SearchUserByName", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Name", name);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User_Dto.User
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserName = reader["UserName"].ToString(),
                    Email = reader["Email"].ToString(),
                    Phone = reader["Phone"].ToString(),
                    Role = reader["Role"].ToString()
                });
            }

            return Ok(users);
        }

        [HttpGet("GetByRole/{role}")]
        public IActionResult GetUsersByRole(string role)
        {
            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("GetUsersByRole", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Role", role);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            var users = new List<object>();

            while (reader.Read())
            {
                users.Add(new
                {
                    UserId = reader["UserId"],
                    UserName = reader["UserName"].ToString(),
                    Email = reader["Email"].ToString(),
                    Phone = reader["Phone"].ToString(),
                    Status = reader["Status"].ToString(),
                    UserProfile = reader["UserProfile"].ToString(),
                    CreatedAt = reader["CreatedAt"]
                });
            }

            return Ok(users);
        }

        [HttpGet("{userId}")]
        public IActionResult GetUserById(int userId)
        {
            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("GetUserById", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserId", userId);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return Ok(new
                {
                    UserId = reader["UserId"],
                    UserName = reader["UserName"].ToString(),
                    Email = reader["Email"].ToString(),
                    Phone = reader["Phone"].ToString(),
                    Status = reader["Status"].ToString(),
                    Role = reader["Role"].ToString()
                });
            }

            return NotFound();
        }

        [HttpGet("All")]
        public IActionResult GetAllUsers()
        {
            List<User_Dto.User> users = new();

            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            using SqlCommand cmd = new("GetAllUsers", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User_Dto.User
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserProfile = reader["UserProfile"]?.ToString(), // Add this
                    UserName = reader["UserName"]?.ToString(),
                    Email = reader["Email"]?.ToString(),
                    Phone = reader["Phone"]?.ToString(),
                    Role = reader["Role"]?.ToString(),
                    Status = reader["Status"]?.ToString(),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                });
            }

            return Ok(users);
        }

        // ================= LOGIN OTP =================

        [HttpPost("Customer/Login")]
        [HttpPost("Worker/Login")]
        [HttpPost("Admin/Login")]
        public IActionResult Login([FromForm] UserLoginDto model)
        {
            string role = Request.Path.Value!.Contains("Customer") ? "Customer" :
                          Request.Path.Value!.Contains("Worker") ? "Worker" : "Admin";

            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("Login_GenerateOTP", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Password", model.Password);
            cmd.Parameters.AddWithValue("@Role", role);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
                return Unauthorized(new { message = "Invalid credentials" });

            string status = reader["Status"].ToString();

            if (status != "OTP_SENT")
                return Unauthorized(new { message = status });

            string otp = reader["OTP"].ToString();
            SendOtpEmail(model.Email, otp);

            return Ok(new { message = "OTP sent" });
        }

        // ================= VERIFY OTP (FIXED) =================

        [HttpPost("VerifyOtp")]
        public IActionResult VerifyOtp([FromForm] VerifyOtpDto model)
        {
            using SqlConnection con =
                new(_config.GetConnectionString("SqlConnection"));

            SqlCommand cmd =
                new("VerifyLoginOTP", con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@OTP", model.OTP);

            con.Open();

            SqlDataReader reader =
                cmd.ExecuteReader();

            if (!reader.Read())
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid OTP"
                });
            }

            string status =
                reader["Status"].ToString();

            if (status != "LOGIN_SUCCESS")
            {
                return Unauthorized(new
                {
                    success = false,
                    message = status
                });
            }

            return Ok(new
            {
                success = true,
                message = "Login Success",

                user = new
                {
                    userId = Convert.ToInt32(reader["UserId"]),
                    userName = reader["UserName"].ToString(),
                    email = reader["Email"].ToString(),
                    role = reader["Role"].ToString(),
                    userProfile = reader["UserProfile"].ToString()
                }
            });
        }

        // ================= RESEND OTP (NEW) =================

        [HttpPost("ResendOtp")]
        public IActionResult ResendOtp([FromForm] string email)
        {
            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("ResendLoginOTP", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Email", email);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
                return BadRequest(new { message = "Failed to resend OTP" });

            string status = reader["Status"].ToString();

            if (status != "OTP_RESENT")
                return BadRequest(new { message = status });

            string otp = reader["OTP"].ToString();

            SendOtpEmail(email, otp);

            return Ok(new { message = "OTP Resent Successfully" });
        }

        // ================= FORGOT PASSWORD =================

        [HttpPost("ForgotPassword")]
        public IActionResult ForgotPassword([FromForm] ForgotPasswordDto dto)
        {
            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("GenerateResetOTP", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Email", dto.Email);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
                return BadRequest(new { message = "Email not found" });

            string status = reader["Status"].ToString();

            if (status != "RESET_OTP_SENT")
                return BadRequest(new { message = status });

            string otp = reader["OTP"].ToString();
            SendOtpEmail(dto.Email, otp);

            return Ok(new { message = "Reset OTP sent" });
        }

        // ================= RESET PASSWORD =================

        [HttpPost("ResetPassword")]
        public IActionResult ResetPassword([FromForm] ResetPasswordDto dto)
        {
            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("ResetPassword", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Email", dto.Email);
            cmd.Parameters.AddWithValue("@OTP", dto.OTP);
            cmd.Parameters.AddWithValue("@NewPassword", dto.NewPassword);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
                return BadRequest(new { message = "Reset failed" });

            string status = reader["Status"].ToString();

            if (status != "PASSWORD_RESET_SUCCESS")
                return BadRequest(new { message = status });

            return Ok(new { message = "Password reset successful" });
        }

        // ================= LOGOUT =================

        [HttpPost("Logout")]
        public IActionResult Logout([FromForm] LogoutDto dto)
        {
            using SqlConnection con = new(_config.GetConnectionString("SqlConnection"));
            SqlCommand cmd = new("LogoutUser", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserId", dto.UserId);

            con.Open();
            cmd.ExecuteNonQuery();

            return Ok(new { message = "Logout successful" });
        }

        // ================= HELPERS =================

        private void SendOtpEmail(string toEmail, string otp)
        {
            try
            {
                string email = _config["EmailSettings:Email"];
                string password = _config["EmailSettings:Password"];
                string host = _config["EmailSettings:Host"];
                int port = int.Parse(_config["EmailSettings:Port"]);

                MailMessage mail = new()
                {
                    From = new MailAddress(email, "Service App"),
                    Subject = "OTP",
                    Body = $"Your OTP is {otp}"
                };

                mail.To.Add(toEmail);

                SmtpClient smtp = new(host)
                {
                    Port = port,
                    Credentials = new NetworkCredential(email, password),
                    EnableSsl = true
                };

                smtp.Send(mail);
            }
            catch { }
        }


        [HttpPost("VerifyResetOtp")]
        public IActionResult VerifyResetOtp([FromForm] VerifyOtpDto model)
        {
            using SqlConnection con =
                new(_config.GetConnectionString("SqlConnection"));

            SqlCommand cmd =
                new("VerifyResetOTP", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@OTP", model.OTP);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid OTP"
                });
            }

            string status = reader["Status"].ToString();

            if (status != "OTP_VERIFIED")
            {
                return BadRequest(new
                {
                    success = false,
                    message = status
                });
            }

            return Ok(new
            {
                success = true,
                message = "OTP Verified"
            });
        }

        private async Task<string?> SaveImage(IFormFile? file)
        {
            if (file == null) return null;

            string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/User");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            string path = Path.Combine(folder, fileName);

            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return "/User/" + fileName;
        }

        private string GenerateJwtToken(string email, string role, int workerId = 0)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            if (workerId > 0)
                claims.Add(new Claim("WorkerId", workerId.ToString()));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}