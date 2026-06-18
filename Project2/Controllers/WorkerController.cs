using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Project2.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Project2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkersController : ControllerBase
    {
        private readonly IConfiguration _config;

        public WorkersController(IConfiguration config)
        {
            _config = config;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_config.GetConnectionString("SqlConnection"));
        }

        // ---------------- GET ALL WORKERS ----------------
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllWorkers()
        {
            try
            {
                List<Worker_Dto> workers = new();

                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new("GetAllWorkers", con);
                cmd.CommandType = CommandType.StoredProcedure;

                await con.OpenAsync();
                using SqlDataReader dr = await cmd.ExecuteReaderAsync();

                while (await dr.ReadAsync())
                {
                    workers.Add(MapWorker(dr));
                }

                return Ok(new { success = true, data = workers });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ---------------- GET WORKER BY ID ----------------
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetWorkerById(int id)
        {
            try
            {
                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new("GetWorkerById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@WorkerId", id);

                await con.OpenAsync();
                using SqlDataReader dr = await cmd.ExecuteReaderAsync();

                if (!await dr.ReadAsync())
                    return NotFound(new { success = false, message = "Worker not found" });

                return Ok(new { success = true, data = MapWorker(dr) });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ---------------- GET WORKERS BY CATEGORY (FIXED MAPPING) ----------------
        [HttpGet("ByCategory/{categoryId}")]
        public async Task<IActionResult> GetWorkersByCategory(int categoryId)
        {
            try
            {
                List<Worker_Dto> workers = new();

                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new("GetWorkersByCategory", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);

                await con.OpenAsync();
                using SqlDataReader dr = await cmd.ExecuteReaderAsync();

                while (await dr.ReadAsync())
                {
                    workers.Add(new Worker_Dto
                    {
                        WorkerId = Convert.ToInt32(dr["WorkerId"]),
                        UserId = Convert.ToInt32(dr["UserId"]),
                        UserName = dr["UserName"] == DBNull.Value ? null : dr["UserName"].ToString(),
                        UserProfile = dr["UserProfile"] == DBNull.Value ? null : dr["UserProfile"].ToString(),
                        HourlyRate = dr["HourlyRate"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["HourlyRate"]),
                        ExperienceYears = dr["ExperienceYears"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ExperienceYears"]),
                        Phone = dr["Phone"] == DBNull.Value ? null : dr["Phone"].ToString(),
                        CategoryName = dr["CategoryName"] == DBNull.Value ? null : dr["CategoryName"].ToString(),
                        AvailabilityStatus = dr["AvailabilityStatus"] == DBNull.Value ? null : dr["AvailabilityStatus"].ToString(),
                        ApprovalStatus = dr["ApprovalStatus"] == DBNull.Value ? null : dr["ApprovalStatus"].ToString(),

                        // 🔥 FIXED: Added missing tracking fields to match your SQL select output
                        AverageRating = dr["AverageRating"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["AverageRating"]),
                        TotalReviews = dr["TotalReviews"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TotalReviews"])
                    });
                }

                return Ok(new { success = true, data = workers });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ---------------- INSERT, UPDATE, DELETE & OPERATIONS ----------------
        [HttpPost("Insert")]
        public async Task<IActionResult> InsertWorker([FromForm] WorkerInsertDto worker)
        {
            try
            {
                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new("InsertWorker", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", worker.UserId);
                cmd.Parameters.AddWithValue("@CategoryId", worker.CategoryId);
                cmd.Parameters.AddWithValue("@ExperienceYears", worker.ExperienceYears);
                cmd.Parameters.AddWithValue("@HourlyRate", worker.HourlyRate);

                cmd.Parameters.AddWithValue("@Address", (object?)worker.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Area", (object?)worker.Area ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@City", (object?)worker.City ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Pincode", (object?)worker.Pincode ?? DBNull.Value);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return Ok(new { success = true, message = "Worker profile created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateWorker([FromForm] WorkerUpdateDto worker)
        {
            try
            {
                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new("UpdateWorker", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@WorkerId", worker.WorkerId);
                cmd.Parameters.AddWithValue("@CategoryId", worker.CategoryId);
                cmd.Parameters.AddWithValue("@ExperienceYears", worker.ExperienceYears);
                cmd.Parameters.AddWithValue("@HourlyRate", worker.HourlyRate);

                cmd.Parameters.AddWithValue("@Address", (object?)worker.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Area", (object?)worker.Area ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@City", (object?)worker.City ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Pincode", (object?)worker.Pincode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", worker.Status);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return Ok(new { success = true, message = "Worker updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteWorker(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { success = false, message = "WorkerId required" });

                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new("DeleteWorker", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@WorkerId", id);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return Ok(new { success = true, message = "Worker deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("ApproveWorker/{id}")]
        public async Task<IActionResult> ApproveWorker(int id)
        {
            try
            {
                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new("ApproveWorker", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@WorkerId", id);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return Ok(new { success = true, message = "Worker Approved" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("RejectWorker/{id}")]
        public async Task<IActionResult> RejectWorker(int id)
        {
            try
            {
                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new("RejectWorker", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@WorkerId", id);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return Ok(new { success = true, message = "Worker Rejected" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("CompleteWorker/{id}")]
        public async Task<IActionResult> CompleteWorker(int id)
        {
            try
            {
                using SqlConnection con = GetConnection();
                using SqlCommand cmd = new("CompleteWorker", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@WorkerId", id);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return Ok(new { success = true, message = "Worker Completed" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ---------------- MAP WORKER HELPER (FIXED MAPPING) ----------------
        private Worker_Dto MapWorker(SqlDataReader dr)
        {
            // Utility structural check context parameters
            bool hasAverageRating = HasColumn(dr, "AverageRating");
            bool hasTotalReviews = HasColumn(dr, "TotalReviews");

            return new Worker_Dto
            {
                WorkerId = Convert.ToInt32(dr["WorkerId"]),
                UserId = Convert.ToInt32(dr["UserId"]),
                CategoryId = Convert.ToInt32(dr["CategoryId"]),
                Address = dr["Address"] == DBNull.Value ? null : dr["Address"].ToString(),
                Area = dr["Area"] == DBNull.Value ? null : dr["Area"].ToString(),
                City = dr["City"] == DBNull.Value ? null : dr["City"].ToString(),
                Pincode = dr["Pincode"] == DBNull.Value ? null : dr["Pincode"].ToString(),
                ExperienceYears = Convert.ToInt32(dr["ExperienceYears"]),
                HourlyRate = Convert.ToDecimal(dr["HourlyRate"]),
                AvailabilityStatus = dr["AvailabilityStatus"] == DBNull.Value ? null : dr["AvailabilityStatus"].ToString(),
                ApprovalStatus = dr["ApprovalStatus"] == DBNull.Value ? null : dr["ApprovalStatus"].ToString(),
                Status = dr["Status"] == DBNull.Value ? null : dr["Status"].ToString(),
                CreatedAt = HasColumn(dr, "CreatedAt") && dr["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(dr["CreatedAt"]) : DateTime.MinValue,
                UserName = dr["UserName"] == DBNull.Value ? null : dr["UserName"].ToString(),
                Email = HasColumn(dr, "Email") && dr["Email"] != DBNull.Value ? dr["Email"].ToString() : null,
                Phone = dr["Phone"] == DBNull.Value ? null : dr["Phone"].ToString(),
                UserProfile = dr["UserProfile"] == DBNull.Value ? null : dr["UserProfile"].ToString(),
                CategoryName = dr["CategoryName"] == DBNull.Value ? null : dr["CategoryName"].ToString(),

                // 🔥 FIXED: Maps calculations safely for standard GetAll / GetById queries
                AverageRating = hasAverageRating && dr["AverageRating"] != DBNull.Value ? Convert.ToDecimal(dr["AverageRating"]) : 0,
                TotalReviews = hasTotalReviews && dr["TotalReviews"] != DBNull.Value ? Convert.ToInt32(dr["TotalReviews"]) : 0
            };
        }

        // Helper framework script ensuring columns exist before conversion execution to prevent reader errors
        private static bool HasColumn(SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}