using AssetManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AssetManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _config;
        public ReportsController(IConfiguration config)
        {
            _config = config;
        }
        [HttpGet("TotalAssets")]
        public async Task<IActionResult> GetTotalAssets()
        {
            try
            {
                int totalAsset = 0;
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("TotalAssets", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while(await reader.ReadAsync())
                {
                    totalAsset = Convert.ToInt32(reader["AssetCount"]);
                }
                return Ok(new { success = true, message = "TotalData calculated successfully", TotalAsset = totalAsset });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet("asset-status-summary")]
        public async Task<IActionResult> GetAssetStatusSummary()
        {
            try
            {
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                var cmd = new SqlCommand("AssetStatusSummary", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if(await reader.ReadAsync())
                {
                    return Ok(new { success = true, Available = reader["Available"], Assigned = reader["Assigned"], Repaired = reader["Repaired"] });
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("assets-by-category")]
        public async Task<IActionResult> GetAssetsByCategory()
        {
            try
            {
                var list = new List<AssetCategory>();

                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                using var cmd = new SqlCommand("AssetsByCategory", conn)
                {
                    CommandType = CommandType.StoredProcedure  
                };

                await conn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new AssetCategory
                    {
                        CategoryName = reader["CategoryName"]?.ToString(),
                        Total = reader["TotalCount"] != DBNull.Value
                            ? Convert.ToInt32(reader["TotalCount"])
                            : 0
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = list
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

        [HttpGet("AssetAssignmentHistory")]
        public async Task<IActionResult> GetAssetAssignmentHistory()
        {
            try
            {
                var assetAssignmentHistory = new List<AssetAssignmentHistory>();
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("GetAssetAssignmentHistory", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    assetAssignmentHistory.Add(new AssetAssignmentHistory
                    {
                        AssignmentId = Convert.ToInt32(reader["AssignmentId"]),
                        AssetId = Convert.ToInt32(reader["AssetId"]),
                        AssetName = reader["AssetName"]?.ToString(),
                        UserId =reader["UserId"].ToString(),
                        UserName = reader["UserName"]?.ToString(),
                        AssetStatus = reader["AssetStatus"].ToString(),
                        AssignedDate = reader["AssignedDate"].ToString(),
                        ReturnedDate = reader["ReturnedDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["ReturnedDate"]),
                        //CreatedBy = reader["CreatedBy"]?.ToString()
                    });
                }
             
                return Ok(new { success = true, message = "Asset Histroy Returned successfully.", data = assetAssignmentHistory });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
       
        [HttpGet("recent-assignments")]
        public async Task<IActionResult> GetRecentAssignments()
        {
            try
            {
                var list = new List<RecentAssignment>();
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("RecentAssignments", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new RecentAssignment
                    {
                        AssetName = reader["AssetName"].ToString(),
                        UserName = reader["UserName"].ToString(),
                        AssignedDate = reader["AssignedDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["AssignedDate"])
                    });
                }

                return Ok(new { success = true, message = "GetRecentAssignments successfully." ,data = list});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet("get-total-user")]
        public async Task<IActionResult> GetTotalUser()
        {
            try
            {
                int TotalUserCount = 0;
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("TotalUsers", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                await conn.OpenAsync();
                var reader = await cmd.ExecuteReaderAsync();
                while(await reader.ReadAsync())
                {
                    TotalUserCount = Convert.ToInt32(reader["UserCount"]);
                }
                return Ok(new { success = true, message = "GetRecentAssignments successfully.", UserCount = TotalUserCount });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet("get-total-category")]
        public async Task<IActionResult> GetTotalCategory()
        {
            try
            {
                int TotalUserCategory = 0;
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("TotalCategory", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                await conn.OpenAsync();
                var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    TotalUserCategory = Convert.ToInt32(reader["TotalCategory"]);
                }
                return Ok(new { success = true, message = "GetRecentAssignments successfully.", UserCategory = TotalUserCategory });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }

        }
    }
}
