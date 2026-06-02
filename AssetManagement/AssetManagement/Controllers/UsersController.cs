using AssetManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AssetManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        public readonly IConfiguration _config;

        public UsersController(IConfiguration config)
        {
            _config = config;
        }
        private byte[] HashPassword(string password)
        {
            using var sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] AddUser userDto)
        {
            try
            {
                if (userDto == null)
                    return BadRequest(new { success = false, message = "Request body is required" });

                if (string.IsNullOrWhiteSpace(userDto.UserName) || string.IsNullOrWhiteSpace(userDto.UserPassword) || string.IsNullOrWhiteSpace(userDto.UserRole))
                    return BadRequest(new { success = false, message = "UserName, Password, and Role are required" });

                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("CreateUser", conn) { CommandType = CommandType.StoredProcedure };

                cmd.Parameters.AddWithValue("@UserId", userDto.UserId);
                cmd.Parameters.AddWithValue("@UserName", userDto.UserName);
                cmd.Parameters.AddWithValue("@UserGender", userDto.UserGender);
                cmd.Parameters.Add("@UserPassword", SqlDbType.VarBinary).Value = HashPassword(userDto.UserPassword);
                cmd.Parameters.AddWithValue("@UserRole", userDto.UserRole);
                cmd.Parameters.AddWithValue("@UserStatus", userDto.UserStatus);
                cmd.Parameters.AddWithValue("@CreatedBy", string.IsNullOrEmpty(userDto.CreatedBy) ? "System" : userDto.CreatedBy);

                var opErrCode = new SqlParameter("@OpCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var opErrMsg = new SqlParameter("@OpMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(opErrCode);
                cmd.Parameters.Add(opErrMsg);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                int errCode = (int)opErrCode.Value;
                string errMsg = opErrMsg.Value?.ToString() ?? "";

                if (errCode != 0) return BadRequest(new { success = false, message = errMsg });
                return Ok(new { success = true, message = "User created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "An unexpected error occurred.Please try again later." });
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUser request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { success = false, message = "Request body is required" });

                if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.UserRole) || string.IsNullOrWhiteSpace(request.UserStatus))
                    return BadRequest(new { success = false, message = "UserName,UserRole,status are required" });

                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("UpdateUser", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@UserId", id);
                cmd.Parameters.AddWithValue("@UserName", request.UserName);
                cmd.Parameters.AddWithValue("UserGender", request.UserGender);
                cmd.Parameters.AddWithValue("@UserRole", request.UserRole);
                cmd.Parameters.AddWithValue("@UserStatus", request.UserStatus);
                cmd.Parameters.AddWithValue("@ModifiedBy", string.IsNullOrEmpty(request.ModifiedBy) ? "System" : request.ModifiedBy);

                var opErrCode = new SqlParameter("@OpCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var opErrMsg = new SqlParameter("@OpMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(opErrCode);
                cmd.Parameters.Add(opErrMsg);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                int errCode = (int)opErrCode.Value;
                string errMsg = opErrMsg.Value?.ToString() ?? "";

                if (errCode != 0) return BadRequest(new { success = false, message = errMsg });
                return Ok(new { success = true, message = "User Updated successfully" });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAllUser()
        {
            try
            {
                var users = new List<UserData>();

                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("GetUsers", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                await conn.OpenAsync();
                var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    users.Add(new UserData
                    {
                        UserId = reader["UserId"].ToString(),
                        UserName = reader["UserName"].ToString(),
                        UserGender = reader["UserGender"].ToString(),
                        UserRole = reader["UserRole"].ToString(),
                        UserStatus = reader["UserStatus"].ToString(),
                        CreatedBy = reader["CreatedBy"].ToString(),
                        CreatedOn = reader["CreatedOn"] == DBNull.Value ? null : Convert.ToDateTime(reader["CreatedOn"]),
                        ModifiedBy = reader["ModifiedBy"].ToString(),
                        ModifiedOn = reader["ModifiedOn"] == DBNull.Value ? null : Convert.ToDateTime(reader["ModifiedOn"])
                    });
                }
                return Ok(new { success = true, message = "Users loaded successfully", data = users });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet("search-user")]
        public async Task<IActionResult> SearchUserMethod([FromQuery] string? search, [FromQuery] int page, [FromQuery] int pagesize)
        {
            try
            {
                int totalRecords = 0;
                var list = new List<SearchUser>();
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("SearchUser", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@Search", (object?)search ?? DBNull.Value);
                cmd.Parameters.AddWithValue("Page", page);
                cmd.Parameters.AddWithValue("Pagesize", pagesize);
                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    totalRecords = Convert.ToInt32(reader["TotalRecords"]);
                }
                await reader.NextResultAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new SearchUser
                    {
                        UserId = reader["UserId"].ToString(),
                        UserName = reader["UserName"].ToString(),
                        UserGender = reader["UserGender"].ToString(),
                        UserRole = reader["UserRole"].ToString(),
                        UserStatus = reader["UserStatus"].ToString(),
                        CreatedBy = reader["CreatedBy"].ToString(),
                        CreatedOn = reader["CreatedOn"] == DBNull.Value
                                        ? DateTime.MinValue
                                        : Convert.ToDateTime(reader["CreatedOn"]),
                    });
                }
                return Ok(new { success = true, message = "Search loaded successfully", totalRecords, page, PageSize = pagesize, data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            try
            {
                if (id == null)
                    return BadRequest(new { success = false, message = "Valid AssetId is required" });
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using var cmd = new SqlCommand("DeleteUser", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@UserId", id);
                var opcode = new SqlParameter("@OpCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var opmsg = new SqlParameter("@OpMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(opcode);
                cmd.Parameters.Add(opmsg);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                int errcode = (int)opcode.Value;
                string errmsg = opmsg.Value.ToString() ?? "";
                if (errcode != 0)
                    return BadRequest(new { success = false, message = errmsg });
                return Ok(new { success = true, message = "User deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
