using AssetManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AssetManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetManagementController : ControllerBase
    {
        public readonly IConfiguration _config;

        public AssetManagementController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost]
        public async Task<IActionResult> AddAssets ([FromBody] AddAsset request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { success = false,message = "Invalid request"});
                if (string.IsNullOrWhiteSpace(request.AssetName))
                    return BadRequest(new { success = false, message = "AssetName is required" });
                if(request.CategoryId <= 0 )
                    return BadRequest(new { success = false, message = "Valid CategoryId is required" });
                if(request.Price == null || request.Price < 0 )
                    return BadRequest(new { success = false, message = "Price must be greater than 0" });
                if(request.PurchaseDate != null && request.PurchaseDate > DateOnly.FromDateTime(DateTime.UtcNow))
                    return BadRequest(new { success = false, message = "Purchase date cannot be in the future" });

                var assetStatus = "Available";
                var createdBy = string.IsNullOrWhiteSpace(request.CreatedBy) ? "System" : request.CreatedBy;
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("CreateAsset", conn)
                {
                    CommandType = CommandType.StoredProcedure     
                };
                cmd.Parameters.AddWithValue("@AssetName", request.AssetName);
                cmd.Parameters.AddWithValue("@CategoryId", request.CategoryId);
                cmd.Parameters.AddWithValue("@PurchaseDate", (object?)request.PurchaseDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price",SqlDbType.Decimal).Value = request.Price;
                cmd.Parameters.AddWithValue("@AssetStatus", assetStatus);
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                var opcode = new SqlParameter("@OPCODE", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var opmsg = new SqlParameter("@OPMESSAGE", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output};
                cmd.Parameters.Add(opcode);
                cmd.Parameters.Add(opmsg);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                int errcode = (int)opcode.Value;
                string errmsg = opmsg.Value.ToString() ??  "";
                if (errcode != 0)
                    return BadRequest(new { success = false, message = errmsg });

                return Ok(new { success = true, message = "Asset added successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new {success = false, message = ex.Message});
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsset (int id, UpdateAsset request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { success = false, message = "Invalid request" });
                if (string.IsNullOrWhiteSpace(request.AssetName))
                    return BadRequest(new { success = false, message = "AssetName is required" });
                if (request.CategoryId <= 0)
                    return BadRequest(new { success = false, message = "Valid CategoryId is required" });
                if (request.Price == null || request.Price < 0)
                    return BadRequest(new { success = false, message = "Price must be greater than 0" });
                if (request.PurchaseDate != null && request.PurchaseDate > DateOnly.FromDateTime(DateTime.UtcNow))
                    return BadRequest(new { success = false, message = "Purchase date cannot be in the future" });

                var modifiedBy = string.IsNullOrWhiteSpace(request.ModifiedBy) ? "System" : request.ModifiedBy;
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("UpdateAsset", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@AssetId", id);
                cmd.Parameters.AddWithValue("@AssetName", request.AssetName);
                cmd.Parameters.AddWithValue("@CategoryId", request.CategoryId);
                cmd.Parameters.AddWithValue("@AssetStatus", request.AssetStatus);
                cmd.Parameters.AddWithValue("@PurchaseDate", (object?)request.PurchaseDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", SqlDbType.Decimal).Value = request.Price;
             
                cmd.Parameters.AddWithValue("@ModifiedBy", modifiedBy);
                var opcode = new SqlParameter("@OPCODE", SqlDbType.Int) { Direction = ParameterDirection.Output};
                var opmsg = new SqlParameter("@OPMESSAGE", SqlDbType.VarChar,1000) { Direction = ParameterDirection.Output};
                cmd.Parameters.Add(opcode);
                cmd.Parameters.Add(opmsg);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                int errcode = (int)opcode.Value;
                string errmsg = opmsg.Value.ToString() ?? "";
                if(errcode !=0)
                    return BadRequest(new {success = false,message=errmsg});
                return Ok(new { success = true, message = "Asset updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message});
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { success = false, message = "Valid AssetId is required" } );
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("DeleteAssets", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@AssetId", id);
                var opcode = new SqlParameter("@OpCode",SqlDbType.Int) { Direction=ParameterDirection.Output};
                var opmsg = new SqlParameter("@OpMessage", SqlDbType.VarChar,1000) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(opcode);
                cmd.Parameters.Add(opmsg);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                int errcode = (int)opcode.Value;
                string errmsg = opmsg.Value.ToString() ?? "";
                if (errcode != 0)
                    return BadRequest(new { success = false, message = errmsg });
                return Ok(new { success = true, message = "Asset deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new {success = false, message = ex.Message});
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsset()
        {
            try
            {
                var assetlist = new List<AssetDetails>();
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("GetAssets", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                await conn.OpenAsync();
                var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    assetlist.Add(new AssetDetails
                    {
                        AssetId = reader["AssetId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["AssetId"]),
                        AssetName = reader["AssetName"]?.ToString(),
                        CategoryId = reader["CategoryId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CategoryId"]),
                        PurchaseDate = reader["PurchaseDate"] == DBNull.Value ? null : DateOnly.FromDateTime(Convert.ToDateTime(reader["PurchaseDate"])),
                        Price = reader["Price"] == DBNull.Value ? null : Convert.ToDecimal(reader["Price"]),
                      

                    });

                 }
                return Ok(new { success = true, message = "Asset loaded successfully.",data= assetlist });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        //[HttpPost("assign")]
        //public async Task<IActionResult> AssignAsset([FromBody] AssignAsset assignAsset)
        //{
        //    try
        //    {
        //        if (assignAsset == null)
        //            return BadRequest(new { success = false, message = "Invalid request" });
        //        //if ((assignAsset.UserId == 0) || (assignAsset.AssetId == 0))
        //        //    return BadRequest(new { success = false, message = "UserId and AssetId are required" });
        //        var createdBy = string.IsNullOrWhiteSpace(assignAsset.CreatedBy) ? "System" : assignAsset.CreatedBy;
        //        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        //        using var cmd = new SqlCommand("AssignAsset", conn)
        //        {
        //            CommandType = CommandType.StoredProcedure
        //        };
        //        cmd.Parameters.Add("@UserId",SqlDbType.Int).Value = assignAsset.UserId;
        //        cmd.Parameters.Add("@AssetId",SqlDbType.Int).Value= assignAsset.AssetId;
        //        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
        //        var opcode = new SqlParameter("@OpCode", SqlDbType.Int) { Direction = ParameterDirection.Output};
        //        var opmsg = new SqlParameter("@OpMessage", SqlDbType.VarChar , 1000) { Direction = ParameterDirection.Output };
        //        cmd.Parameters.Add(opcode);
        //        cmd.Parameters.Add(opmsg);
        //        await conn.OpenAsync();
        //        await cmd.ExecuteNonQueryAsync();
        //        int errcode = (int)opcode.Value;
        //        string errmsg = opmsg.Value?.ToString() ?? "";
        //        if(errcode != 0)
        //            return BadRequest(new { success = false, message = errmsg });
        //        return Ok(new { success = true, message = "Asset Assigned successfully."});
        //    }
        //    catch(Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = ex.Message });
        //    }
        //}
        //[HttpPost("return")]
        //public async Task<IActionResult> ReturnAsset([FromBody] ReturnAsset returnAsset)
        //{
        //    try
        //    {
        //        if(returnAsset == null ) 
        //            return BadRequest(new {success = false, message = "Invalid request"});
        //        if(returnAsset.AssetId <= 0)
        //            return BadRequest(new { success = false, message = "AssetId is required" });
        //        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        //        using var cmd = new SqlCommand("ReturnAsset", conn)
        //        {
        //            CommandType = CommandType.StoredProcedure
        //        };
        //        cmd.Parameters.Add("@AssetId", SqlDbType.Int).Value = returnAsset.AssetId;
        //        var opcode = new SqlParameter("@OpCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //        var opmsg = new SqlParameter("@OpMessage", SqlDbType.VarChar,1000) { Direction = ParameterDirection.Output };
        //        cmd.Parameters.Add(opcode);
        //        cmd.Parameters.Add(opmsg);
        //        await conn.OpenAsync();
        //        await cmd.ExecuteNonQueryAsync();
        //        int errcode = (int)opcode.Value;
        //        string errmsg = opmsg.Value?.ToString() ?? "";
        //        if (errcode != 0)
        //            return BadRequest(new {success = false, message = errmsg});
        //        return Ok(new { success = true, message = "Asset Returned successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = ex.Message });
        //    }
        //}
        [HttpGet("search-asset")]
        public async Task<IActionResult> SearchAssetMethod([FromQuery] string? search, [FromQuery] int page=1, [FromQuery] int pagesize=10)
        {
            try
            {
                var list = new List<SearchAsset>();
                int totalRecords = 0;
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("SearchAsset", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                };
                cmd.Parameters.AddWithValue("@search", (object?) search ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Page", page);
                cmd.Parameters.AddWithValue("@Pagesize", pagesize);
                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if(await reader.ReadAsync())
                {
                    totalRecords = Convert.ToInt32(reader["TotalRecords"]);
                }
                await reader.NextResultAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new SearchAsset
                    {
                        AssetId = Convert.ToInt32(reader["AssetId"]),
                        AssetName = reader["AssetName"].ToString(),
                        CategoryId = Convert.ToInt32(reader["CategoryId"]),
                        CategoryName = reader["CategoryName"].ToString(),
                        PurchaseDate= reader["PurchaseDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["PurchaseDate"]),
                        Price = reader["Price"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["Price"]),
                        AssetStatus = reader["AssetStatus"].ToString(),
                        AssignedDate = reader["AssignedDate"].ToString(),
                        CreatedBy = reader["CreatedBy"].ToString(),
                        CreatedOn = reader["CreatedOn"] == DBNull.Value ? null : Convert.ToDateTime(reader["CreatedOn"]),
                     
                    });
                }
                return Ok(new { success = true, message = "Search Returned successfully.", totalRecords,page,Pagesize=pagesize, data=list });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
