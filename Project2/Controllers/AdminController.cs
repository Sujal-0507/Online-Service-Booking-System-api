using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Project2.Models;
using System.Data;

[Route("api/[controller]")]
[ApiController]
public class AdminController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AdminController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("DashboardCounts")]
    public IActionResult DashboardCounts()
    {
        try
        {
            DashboardCountModel dashboard = new();

            using SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("SqlConnection"));

            using SqlCommand cmd = new SqlCommand("AdminDashboardCounts", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                dashboard.TotalUsers = Convert.ToInt32(dr["TotalUsers"]);
                dashboard.TotalCustomers = Convert.ToInt32(dr["TotalCustomers"]);
                dashboard.TotalWorkers = Convert.ToInt32(dr["TotalWorkers"]);
                dashboard.TotalServiceCategories = Convert.ToInt32(dr["TotalServiceCategories"]);
                dashboard.TotalServices = Convert.ToInt32(dr["TotalServices"]);
                dashboard.TotalCompletedJobs = Convert.ToInt32(dr["TotalCompletedJobs"]);
            }

            return Ok(new
            {
                success = true,
                data = dashboard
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
}