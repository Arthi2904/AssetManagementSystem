using AssetManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AssetManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryManagementController : ControllerBase
    {
        private readonly IConfiguration _config;

        public CategoryManagementController(IConfiguration config)
        {
            _config = config;
        }
   
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] AddCategory addCategory)
        {
            try
            {
                if (addCategory == null)
                    return BadRequest(new { success = false, message = "Invalid request" });
                if(string.IsNullOrWhiteSpace(addCategory.CategoryName))
                    return BadRequest(new { success = false, message = "CategoryName is required" });
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("CreateCategory", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@CategoryName", addCategory.CategoryName);
                var opcode = new SqlParameter("@OpCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var opmsg = new SqlParameter("@OpMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(opcode);
                cmd.Parameters.Add(opmsg);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                int errcode = (int)opcode.Value;
                string errmsg = opmsg.Value?.ToString() ?? "";
                if (errcode != 0)
                {
                    return BadRequest(new { success = false, message = errmsg });
                }
                return Ok(new { success = true, message = "Category added successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
     
        [HttpGet]
        public async Task<IActionResult> GetAllCategory()
        {
            try
            {
                var list = new List<CategoryDetails>();
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("GetCategory", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new CategoryDetails
                    {
                        CategoryId =(int) reader["CategoryId"],
                        CategoryName = reader["CategoryName"].ToString()
                    });
                }

                return Ok(new { success = true, message = "Category loaded successfully" ,data = list});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet("search-category")]
        public async Task<IActionResult> SearchCategoryMethod([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pagesize = 10)
        {
            try
            {
                var list = new List<SearchCategory>();
                int totalRecords = 0;
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("SearchCategory", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                };
                cmd.Parameters.AddWithValue("@search", (object?)search ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Page", page);
                cmd.Parameters.AddWithValue("@Pagesize", pagesize);
                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    totalRecords = Convert.ToInt32(reader["TotalRecords"]);
                }
                await reader.NextResultAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new SearchCategory
                    {
                        CategoryId = Convert.ToInt32(reader["CategoryId"]),
                        CategoryName = reader["CategoryName"].ToString(),

                    });
                }
                return Ok(new { success = true, message = "Search Returned successfully.", totalRecords, page, Pagesize = pagesize, data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
      
    }
}
