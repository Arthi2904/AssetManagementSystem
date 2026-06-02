using AssetManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AssetManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _config;
        public LoginController(IConfiguration config)
        {
            _config = config;
        }
        private byte[] ComputeHash(string password)
        {
            using var sha256 = SHA256.Create();
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
        [HttpPost("login")]
        public async Task<IActionResult> LoginRequest([FromBody] LoginRequest request)
        {
            try
            {
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                var cmd = new SqlCommand("SELECT UserId, UserName, UserPassword, UserRole FROM Users WHERE UserName = @UserName", conn);
                cmd.Parameters.AddWithValue("@UserName", request.UserName);

                await conn.OpenAsync();
                var reader = await cmd.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                    return Unauthorized(new { message = "Invalid username" });

                var userName = reader["UserName"].ToString();
                var storedPassword = (byte[])reader["UserPassword"];
                var role = reader["UserRole"].ToString();

                var incomingHash = ComputeHash(request.UserPassword);

                // ❗ compare hashes
                if (!storedPassword.SequenceEqual(incomingHash))
                    return Unauthorized(new { message = "Invalid password" });


                if (storedPassword == null)
                    return Unauthorized(new { message = "Invalid password" });

                var token = GenerateToken(request.UserName, role);

                return Ok(new
                {
                    token,
                    role,
                    userName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        private string GenerateToken(string username, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiryMinutes = Convert.ToInt32(_config["Jwt:ExpiryMinutes"]);
            var claims = new[]
     {
    new Claim(ClaimTypes.Name, username),
    new Claim(ClaimTypes.Role, role)
};

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        // [Authorize(Roles = "Admin")]
        [Authorize]
        [HttpPost("create-asset")]
        public IActionResult CreateAsset()
        {
            return Ok("Only Admin can access this");
        }
        [Authorize]
        [HttpGet("my-assets")]
        public IActionResult GetMyAssets()
        {
            return Ok("User-specific data");
        }
    }
}
