using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;
using System.Net.Mail;
using Project2.Models;

namespace Project2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IConfiguration _config;

        public BookingController(IConfiguration config)
        {
            _config = config;
        }

        string GetConnection()
        {
            return _config.GetConnectionString("SqlConnection");
        }

        // ================= CREATE BOOKING =================

        [HttpPost("Create")]
        public async Task<IActionResult> CreateBooking([FromForm] Booking_Dto booking)
        {
            try
            {
                using SqlConnection con = new SqlConnection(GetConnection());

                using SqlCommand cmd = new SqlCommand("CreateBooking", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CustomerId", booking.CustomerId);
                cmd.Parameters.AddWithValue("@ServiceId", booking.ServiceId);
                cmd.Parameters.AddWithValue("@WorkerId", (object?)booking.WorkerId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BookingDate", booking.BookingDate);
                cmd.Parameters.AddWithValue("@TimeSlot", booking.TimeSlot ?? "");
                cmd.Parameters.AddWithValue("@FullAddress", booking.FullAddress ?? "");
                cmd.Parameters.AddWithValue("@Area", booking.Area ?? "");
                cmd.Parameters.AddWithValue("@Pincode", booking.Pincode ?? "");
                cmd.Parameters.AddWithValue("@Latitude", booking.Latitude);
                cmd.Parameters.AddWithValue("@Longitude", booking.Longitude);
                cmd.Parameters.AddWithValue("@TotalAmount", booking.TotalAmount);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return Ok(new
                {
                    success = true,
                    message = "Booking created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // ================= UPDATE STATUS =================

        [HttpPut("UpdateStatus")]
        public async Task<IActionResult> UpdateBookingStatus(
            int bookingId,
            string status,
            string statusMessage,
            int? workerId // 🔥 ADD THIS
        )
        {
            try
            {
                using SqlConnection con = new SqlConnection(GetConnection());

                using SqlCommand cmd = new SqlCommand("UpdateBookingStatus", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BookingId", bookingId);
                cmd.Parameters.AddWithValue("@Status", status ?? "");
                cmd.Parameters.AddWithValue("@StatusMessage", statusMessage ?? "");

                // 🔥 IMPORTANT FIX
                cmd.Parameters.AddWithValue("@WorkerId", workerId ?? (object)DBNull.Value);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return Ok(new
                {
                    success = true,
                    message = "Booking status updated successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // ================= GET CUSTOMER BOOKINGS =================

        // ================= GET CUSTOMER BOOKINGS =================
        [HttpGet("Customer/{customerId}")]
        public async Task<IActionResult> GetCustomerBookings(int customerId)
        {
            try
            {
                List<Booking_Dto> bookings = new();

                using SqlConnection con = new SqlConnection(GetConnection());
                using SqlCommand cmd = new SqlCommand("GetCustomerBookings", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", customerId);

                await con.OpenAsync();
                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    bookings.Add(new Booking_Dto
                    {
                        BookingId = Convert.ToInt32(reader["BookingId"]),
                        CustomerId = Convert.ToInt32(reader["CustomerId"]),
                        ServiceId = Convert.ToInt32(reader["ServiceId"]),
                        WorkerId = reader["WorkerId"] == DBNull.Value ? null : Convert.ToInt32(reader["WorkerId"]),
                        BookingDate = Convert.ToDateTime(reader["BookingDate"]),
                        TimeSlot = reader["TimeSlot"]?.ToString(),
                        FullAddress = reader["FullAddress"]?.ToString(),
                        Area = reader["Area"]?.ToString(),
                        Pincode = reader["Pincode"]?.ToString(),
                        Latitude = Convert.ToDecimal(reader["Latitude"]),
                        Longitude = Convert.ToDecimal(reader["Longitude"]),
                        TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                        Status = reader["Status"]?.ToString(),
                        StatusMessage = reader["StatusMessage"]?.ToString(),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        WorkerName = reader["WorkerName"]?.ToString(),
                        WorkerPhone = reader["WorkerPhone"]?.ToString(),

                        //  MAPPED FROM NEW STORED PROCEDURE COLUMN OUTPUT
                        UserProfile = reader["UserProfile"] == DBNull.Value ? null : reader["UserProfile"].ToString(),

                        ServiceName = reader["ServiceName"]?.ToString(),
                        ServiceImage = reader["ServiceImage"]?.ToString(),
                        TotalMinutes = reader["TotalMinutes"] == DBNull.Value ? null : Convert.ToInt32(reader["TotalMinutes"]),
                        PaymentStatus = reader["PaymentStatus"]?.ToString()
                    });
                }

                return Ok(new { success = true, data = bookings });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ================= GET WORKER BOOKINGS =================

        [HttpGet("Worker/{workerId}")]
        public async Task<IActionResult> GetWorkerBookings(int workerId)
        {
            try
            {
                List<object> bookings = new();

                using SqlConnection con = new SqlConnection(GetConnection());

                using SqlCommand cmd = new SqlCommand("GetWorkerBookings", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@WorkerId", workerId);

                await con.OpenAsync();

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    bookings.Add(new
                    {
                        bookingId = reader["BookingId"],
                        customerName = reader["CustomerName"],

                        serviceName = reader["ServiceName"],
                        serviceImage = reader["ServiceImage"],

                        bookingDate = reader["BookingDate"],
                        timeSlot = reader["TimeSlot"],

                        fullAddress = reader["FullAddress"],
                        area = reader["Area"],
                        pincode = reader["Pincode"],

                        latitude = reader["Latitude"],
                        longitude = reader["Longitude"],

                        totalAmount = reader["TotalAmount"],

                        totalMinutes = reader["TotalMinutes"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["TotalMinutes"]),

                        workStartTime = reader["WorkStartTime"] == DBNull.Value
                            ? null
                            : reader["WorkStartTime"],

                        workEndTime = reader["WorkEndTime"] == DBNull.Value
                            ? null
                            : reader["WorkEndTime"],

                        status = reader["Status"],
                        statusMessage = reader["StatusMessage"],

                        createdAt = reader["CreatedAt"],

                        paymentStatus = reader["PaymentStatus"]
                    });
                }
                return Ok(new
                {
                    success = true,
                    data = bookings
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // ================= END WORK + GENERATE OTP =================

        [HttpPost("end-work")]
        public async Task<IActionResult> EndWorkGenerateOTP([FromForm] EndWorkRequest request)
        {
            try
            {
                int otp = 0;
                string email = "";

                using SqlConnection con = new SqlConnection(GetConnection());

                using SqlCommand cmd = new SqlCommand("EndWorkGenerateOTP", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BookingId", request.BookingId);

                await con.OpenAsync();

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    otp = Convert.ToInt32(reader["OTP"]);
                }

                reader.Close();

                // Get customer email
                SqlCommand emailCmd = new SqlCommand(@"
            SELECT u.Email 
            FROM Users u 
            JOIN Bookings b ON u.UserId = b.CustomerId
            WHERE b.BookingId = @BookingId", con);

                emailCmd.Parameters.AddWithValue("@BookingId", request.BookingId);

                var result = await emailCmd.ExecuteScalarAsync();

                if (result != null)
                {
                    email = result.ToString();
                }

                if (!string.IsNullOrEmpty(email))
                {
                    SendOtpEmail(email, otp);
                }

                return Ok(new
                {
                    success = true,
                    message = "OTP sent to customer email"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // ================= VERIFY OTP =================

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromForm] VerifyOtpRequest request)
        {
            try
            {
                using SqlConnection con = new SqlConnection(GetConnection());

                using SqlCommand cmd = new SqlCommand("VerifyBookingOTP", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BookingId", request.BookingId);
                cmd.Parameters.AddWithValue("@Otp", request.Otp);

                await con.OpenAsync();

                string result = "";

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    result = reader["Result"].ToString();
                }

                if (result == "SUCCESS")
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Booking completed successfully"
                    });
                }

                return Ok(new
                {
                    success = false,
                    message = "Invalid OTP"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // ================= SEND OTP EMAIL =================

        private void SendOtpEmail(string toEmail, int otp)
        {
            try
            {
                MailMessage mail = new()
                {
                    From = new MailAddress("sujalpatel2038@gmail.com", "Online Service Booking System"),
                    Subject = "Service Completion OTP",
                    Body = $"Your OTP for completing the service is {otp}. Please share this OTP with the worker to confirm service completion."
                };

                mail.To.Add(toEmail);

                SmtpClient smtp = new("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(
                        "sujalpatel2038@gmail.com",
                        "votqqhbvrdtiugwt"   // Gmail App Password
                    ),
                    EnableSsl = true
                };

                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Email Error: " + ex.Message);
            }
        }


        [HttpGet("GetWorkerIdByUser/{userId}")]
        public async Task<IActionResult> GetWorkerIdByUser(int userId)
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(GetConnection());

                string query = @"
            SELECT TOP 1 WorkerId
            FROM Workers
            WHERE UserId = @UserId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@UserId", userId);

                await con.OpenAsync();

                var result = await cmd.ExecuteScalarAsync();

                if (result == null)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "Worker Not Found"
                    });
                }

                return Ok(new
                {
                    success = true,
                    workerId = Convert.ToInt32(result)
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }



        [HttpGet("Dashboard/{workerId}")]
        public IActionResult GetWorkerDashboard(int workerId)
        {
            WorkerDashboardResponseDto dashboard = new();

            dashboard.WorkerId = workerId;

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("SqlConnection"));

            con.Open();

            using SqlCommand cmd =
                new SqlCommand("GetWorkerDashboardSummary", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@WorkerId", workerId);

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                dashboard.TotalJobs =
                    Convert.ToInt32(reader["TotalJobs"]);

                dashboard.CompletedJobs =
                    Convert.ToInt32(reader["CompletedJobs"]);

                dashboard.PendingJobs =
                    Convert.ToInt32(reader["PendingJobs"]);
            }

            return Ok(new
            {
                success = true,
                data = dashboard
            });
        }



        [HttpGet("customer/dashboard/{customerId}")]
        public IActionResult GetCustomerDashboard(int customerId)     
        {
            CustomerDashboardModel dashboard = new CustomerDashboardModel();

            using (SqlConnection con = new SqlConnection(GetConnection()))
            {
                using (SqlCommand cmd = new SqlCommand("GetCustomerDashboardSummary", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dashboard.CustomerId = customerId;
                            dashboard.TotalBookings = Convert.ToInt32(reader["TotalBookings"]);
                            dashboard.CompletedBookings = Convert.ToInt32(reader["CompletedBookings"]);
                            dashboard.ActiveBookings = Convert.ToInt32(reader["ActiveBookings"]);
                            dashboard.CancelledBookings = Convert.ToInt32(reader["CancelledBookings"]);
                        }
                    }
                }
            }

            return Ok(dashboard);
        }
    }



}
