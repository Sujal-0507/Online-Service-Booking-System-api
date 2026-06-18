using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Project2.Models;
using System.Data;

namespace Project2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceCategoryController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public ServiceCategoryController(IConfiguration config, IWebHostEnvironment env)
        {
            _config = config;
            _env = env;
        }

        private string GetConnection() => _config.GetConnectionString("SqlConnection");

        // ====================== INSERT CATEGORY ======================
        [HttpPost("Insert")]
        public async Task<IActionResult> InsertCategory([FromForm] ServiceCategory_Dto dto)
        {
            try
            {
                string fileName = null;

                if (dto.ImageFile != null)
                {
                    string folderPath = Path.Combine(_env.WebRootPath, "servicecategory");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.ImageFile.FileName);
                    string filePath = Path.Combine(folderPath, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await dto.ImageFile.CopyToAsync(stream);
                }

                using var con = new SqlConnection(GetConnection());
                using var cmd = new SqlCommand("InsertServiceCategory", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@CategoryImage", fileName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CategoryName", dto.CategoryName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", dto.Status ?? (object)DBNull.Value);

                con.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { success = true, message = "Category inserted successfully." });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = $"Database error: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ====================== UPDATE CATEGORY ======================
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateCategory([FromForm] ServiceCategory_Dto dto)
        {
            try
            {
                string fileName = dto.CategoryImage;

                if (dto.ImageFile != null)
                {
                    string folderPath = Path.Combine(_env.WebRootPath, "servicecategory");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.ImageFile.FileName);
                    string filePath = Path.Combine(folderPath, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await dto.ImageFile.CopyToAsync(stream);
                }

                using var con = new SqlConnection(GetConnection());
                using var cmd = new SqlCommand("UpdateServiceCategory", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@CategoryId", dto.CategoryId);
                cmd.Parameters.AddWithValue("@CategoryImage", fileName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CategoryName", dto.CategoryName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", dto.Status ?? (object)DBNull.Value);

                con.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { success = true, message = "Category updated successfully." });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = $"Database error: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ====================== DELETE CATEGORY ======================
        [HttpDelete("Delete/{id}")]
        public IActionResult DeleteCategory(int id)
        {
            try
            {
                using var con = new SqlConnection(GetConnection());
                using var cmd = new SqlCommand("DeleteServiceCategory", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@CategoryId", id);

                con.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { success = true, message = "Category deleted successfully." });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = $"Database error: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ====================== GET ALL CATEGORIES ======================
        [HttpGet("GetAll")]
        public IActionResult GetAllCategories()
        {
            try
            {
                var list = new List<ServiceCategory_Dto>();

                using var con = new SqlConnection(GetConnection());
                using var cmd = new SqlCommand("GetAllServiceCategories", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                con.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new ServiceCategory_Dto
                    {
                        CategoryId = Convert.ToInt32(reader["CategoryId"]),
                        CategoryImage = reader["CategoryImage"].ToString(),
                        CategoryName = reader["CategoryName"].ToString(),
                        Status = reader["Status"].ToString()
                    });
                }

                return Ok(list);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = $"Database error: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ====================== SEARCH CATEGORY ======================
        [HttpGet("Search")]
        public IActionResult SearchCategory(string name)
        {
            try
            {
                var list = new List<ServiceCategory_Dto>();

                using var con = new SqlConnection(GetConnection());
                using var cmd = new SqlCommand("SearchServiceCategoryByName", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@CategoryName", name ?? (object)DBNull.Value);

                con.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new ServiceCategory_Dto
                    {
                        CategoryId = Convert.ToInt32(reader["CategoryId"]),
                        CategoryImage = reader["CategoryImage"].ToString(),
                        CategoryName = reader["CategoryName"].ToString(),
                        Status = reader["Status"].ToString()
                    });
                }

                return Ok(list);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = $"Database error: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Server error: {ex.Message}" });
            }
        }
    }
}