using AssetManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AssetManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignAssetController : ControllerBase
    {
        private readonly IConfiguration _config;
        public AssignAssetController(IConfiguration config) {
            _config = config;
        }
        [HttpGet("search-assign-asset")]
        public async Task<IActionResult> SearchAssetMethod([FromQuery] string? search)
        {
            try
            {
                var list = new List<SearchAssignAsset>();
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("SearchAssignAsset", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                };
                cmd.Parameters.AddWithValue("@search", (object?)search ?? DBNull.Value);
                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new SearchAssignAsset
                    {
                        AssetId = Convert.ToInt32(reader["AssetId"]),
                        AssetName = reader["AssetName"].ToString(),
                        CategoryName = reader["CategoryName"].ToString(), 
                        AssetStatus = reader["AssetStatus"].ToString(),
                    });
                }
                return Ok(new { success = true, message = "Search Returned successfully.",data = list});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("assign")]
        public async Task<IActionResult> AssignAsset([FromBody] AssignAsset assignAsset)
        {
            try
            {
                if (assignAsset == null)
                    return BadRequest(new { success = false, message = "Invalid request" });
                var createdBy = string.IsNullOrWhiteSpace(assignAsset.CreatedBy) ? "System" : assignAsset.CreatedBy;
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("AssignAsset", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add("@UserId", SqlDbType.VarChar).Value = assignAsset.UserId;
                cmd.Parameters.Add("@AssetId", SqlDbType.Int).Value = assignAsset.AssetId;
                cmd.Parameters.Add("@ReturnedDate", SqlDbType.Date).Value = assignAsset.ReturnedDate;
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                var opcode = new SqlParameter("@OpCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var opmsg = new SqlParameter("@OpMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(opcode);
                cmd.Parameters.Add(opmsg);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                int errcode = (int)opcode.Value;
                string errmsg = opmsg.Value?.ToString() ?? "";
                if (errcode != 0)
                    return BadRequest(new { success = false, message = errmsg });
                return Ok(new { success = true, message = "Asset Assigned successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet("search-return-asset")]
        public async Task<IActionResult> SearchReturnMethod([FromQuery] string? search)
        {
            try
            {
                var list = new List<SearchAssignAsset>();
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("SearchReturnAsset", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                };
                cmd.Parameters.AddWithValue("@search", (object?)search ?? DBNull.Value);
                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new SearchAssignAsset
                    {
                        AssetId = Convert.ToInt32(reader["AssetId"]),
                        AssetName = reader["AssetName"].ToString(),
                        CategoryName = reader["CategoryName"].ToString(),
                        AssetStatus = reader["AssetStatus"].ToString(),
                    });
                }
                return Ok(new { success = true, message = "Search Returned successfully.", data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpPost("return")]
        public async Task<IActionResult> ReturnAsset([FromBody] ReturnAsset returnAsset)
        {
            try
            {
                if (returnAsset == null)
                    return BadRequest(new { success = false, message = "Invalid request" });
                if (returnAsset.AssetId <= 0)
                    return BadRequest(new { success = false, message = "AssetId is required" });
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("ReturnAsset", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.Add("@AssetId", SqlDbType.Int).Value = returnAsset.AssetId;
                var opcode = new SqlParameter("@OpCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var opmsg = new SqlParameter("@OpMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(opcode);
                cmd.Parameters.Add(opmsg);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                int errcode = (int)opcode.Value;
                string errmsg = opmsg.Value?.ToString() ?? "";
                if (errcode != 0)
                    return BadRequest(new { success = false, message = errmsg });
                return Ok(new { success = true, message = "Asset Returned successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet("assignment-history")]
        public async Task<IActionResult> GetAssignmentHistory()
        {
            try
            {
                var list = new List<AssignmentHistory>();
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("AssignmentHistory", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new AssignmentHistory
                    {
                        AssetName = reader["AssetName"].ToString(),
                        UserName = reader["UserName"].ToString(),
                        AssignedDate = reader["AssignedDate"].ToString(), 
                        ReturnedDate = reader["ReturnedDate"].ToString()
                    });
                }

                return Ok(new { success = true, message = "GetAssignmentHistory successfully.", data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
