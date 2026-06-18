using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Project2.Models;
using System.Data;
using static Project2.Models.User_Dto;

namespace Project2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public ServicesController(IConfiguration config, IWebHostEnvironment env)
        {
            _config = config;
            _env = env;
        }

        // INSERT SERVICE
        [HttpPost("Insert")]
        public async Task<IActionResult> InsertService([FromForm] InsertServiceDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string imageName = "";

            if (model.ServiceImage != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "services");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                imageName = Guid.NewGuid().ToString() +
                            Path.GetExtension(model.ServiceImage.FileName);

                string path = Path.Combine(folder, imageName);

                using FileStream stream = new FileStream(path, FileMode.Create);
                await model.ServiceImage.CopyToAsync(stream);
            }

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using SqlCommand cmd = new SqlCommand("InsertService", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@CategoryId", model.CategoryId);
            cmd.Parameters.AddWithValue("@ServiceName", model.ServiceName ?? "");
            cmd.Parameters.AddWithValue("@ServiceImage", imageName);
            cmd.Parameters.AddWithValue("@Price", model.Price);
            cmd.Parameters.AddWithValue("@DurationMinutes", model.DurationMinutes);
            cmd.Parameters.AddWithValue("@Description", model.Description ?? "");
            cmd.Parameters.AddWithValue("@Status", model.Status ?? "Active");

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return Ok(new { message = "Service inserted successfully" });
        }

        // UPDATE SERVICE
        // UPDATE SERVICE
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateService([FromForm] Services_Dto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // FIX: Look at the form data for an existing file name string fallback
            string imageName = Request.Form["ExistingImage"].ToString() ?? "";

            if (model.ServiceImage != null)
            {
                string folder = Path.Combine(_env.WebRootPath, "services");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                imageName = Guid.NewGuid().ToString() +
                            Path.GetExtension(model.ServiceImage.FileName);

                string path = Path.Combine(folder, imageName);

                using FileStream stream = new FileStream(path, FileMode.Create);
                await model.ServiceImage.CopyToAsync(stream);
            }

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using SqlCommand cmd = new SqlCommand("UpdateService", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ServiceId", model.ServiceId);
            cmd.Parameters.AddWithValue("@CategoryId", model.CategoryId);
            cmd.Parameters.AddWithValue("@ServiceName", model.ServiceName ?? "");
            cmd.Parameters.AddWithValue("@ServiceImage", imageName); // Will use existing name if no new file is provided!
            cmd.Parameters.AddWithValue("@Price", model.Price);
            cmd.Parameters.AddWithValue("@DurationMinutes", model.DurationMinutes);
            cmd.Parameters.AddWithValue("@Description", model.Description ?? "");
            cmd.Parameters.AddWithValue("@Status", model.Status ?? "Active");

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return Ok(new { message = "Service updated successfully" });
        }
        // DELETE SERVICE
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            using SqlConnection con = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using SqlCommand cmd = new SqlCommand("DeleteService", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ServiceId", id);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return Ok(new { message = "Service deleted successfully" });
        }

        // GET ALL SERVICES
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllServices()
        {
            List<object> services = new();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using SqlCommand cmd = new SqlCommand("GetAllServices", con);

            cmd.CommandType = CommandType.StoredProcedure;

            await con.OpenAsync();

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                services.Add(new
                {
                    ServiceId = reader["ServiceId"],
                    CategoryId = reader["CategoryId"],
                    CategoryName = reader["CategoryName"],
                    ServiceName = reader["ServiceName"],
                    ServiceImage = reader["ServiceImage"],
                    Price = reader["Price"],
                    DurationMinutes = reader["DurationMinutes"],
                    Description = reader["Description"],
                    Status = reader["Status"]
                });
            }

            return Ok(services);
        }

        // GET SERVICES BY CATEGORY
        [HttpGet("ByCategory/{categoryId}")]
        public async Task<IActionResult> GetServicesByCategory(int categoryId)
        {
            List<object> services = new();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using SqlCommand cmd = new SqlCommand("GetServicesByCategory", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CategoryId", categoryId);

            await con.OpenAsync();

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                services.Add(new
                {
                    ServiceId = reader["ServiceId"],
                    CategoryId = reader["CategoryId"],
                    CategoryName = reader["CategoryName"],
                    ServiceName = reader["ServiceName"],
                    ServiceImage = reader["ServiceImage"],
                    Price = reader["Price"],
                    DurationMinutes = reader["DurationMinutes"],
                    Description = reader["Description"],
                    Status = reader["Status"]
                });
            }

            return Ok(services);
        }

        // GET SERVICE BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetServiceById(int id)
        {
            using SqlConnection con = new SqlConnection(_config.GetConnectionString("SqlConnection"));
            using SqlCommand cmd = new SqlCommand("GetServiceById", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ServiceId", id);

            await con.OpenAsync();

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var service = new
                {
                    ServiceId = reader["ServiceId"],
                    CategoryId = reader["CategoryId"],
                    ServiceName = reader["ServiceName"],
                    ServiceImage = reader["ServiceImage"],
                    Price = reader["Price"],
                    DurationMinutes = reader["DurationMinutes"],
                    Description = reader["Description"],
                    Status = reader["Status"]
                };

                return Ok(service);
            }

            return NotFound(new { message = "Service not found" });
        }
    }
}
