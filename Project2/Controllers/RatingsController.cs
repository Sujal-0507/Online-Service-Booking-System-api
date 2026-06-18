using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using ServiceDB.Models;

namespace ServiceDB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatingsController : ControllerBase
    {
        private readonly string _connectionString;

        public RatingsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SqlConnection");
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddRating([FromForm] WorkerRatingRequest request)
        {
            try
            {
                // DEBUG TRACKING TRACES
                Console.WriteLine($"WorkerId: {request.WorkerId}");
                Console.WriteLine($"CustomerId: {request.CustomerId}");
                Console.WriteLine($"BookingId: {request.BookingId}");
                Console.WriteLine($"Rating: {request.Rating}");
                Console.WriteLine($"UserProfile Image: {request.UserProfile}");

                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("AddWorkerRating", conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@WorkerId", request.WorkerId);
                cmd.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                cmd.Parameters.AddWithValue("@BookingId", request.BookingId);
                cmd.Parameters.AddWithValue("@Rating", request.Rating);

                cmd.Parameters.AddWithValue("@Review",
                    string.IsNullOrWhiteSpace(request.Review) ? DBNull.Value : request.Review);

                cmd.Parameters.AddWithValue("@UserProfile",
                    string.IsNullOrWhiteSpace(request.UserProfile) ? DBNull.Value : request.UserProfile);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return Ok(new
                {
                    success = true,
                    message = "Rating submitted successfully"
                });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.ToString() });
            }
        }
    }
}