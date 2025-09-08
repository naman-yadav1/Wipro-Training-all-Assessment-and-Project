using Microsoft.AspNetCore.Mvc;
using Data;
using Models;
using Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly JwtService _jwt;
        public AuthController(ApplicationDbContext db, JwtService jwt)
        {
            _db = db; _jwt = jwt;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (await _db.Users.AnyAsync(u => u.Username == dto.Username)) return BadRequest(new { message = "Username already exists" });
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8) return BadRequest(new { message = "Invalid input" });
            using var hmac = new HMACSHA256();
            var user = new User
            {
                Username = dto.Username,
                PasswordSalt = hmac.Key,
                PasswordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(dto.Password))
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok(new { message = "User registered successfully. Please log in." });
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _db.Users.SingleOrDefaultAsync(u => u.Username == dto.Username);
            if (user == null) return Unauthorized(new { message = "Invalid credentials" });
            using var hmac = new HMACSHA256(user.PasswordSalt);
            var computed = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(dto.Password));
            for (int i = 0; i < computed.Length; i++) if (computed[i] != user.PasswordHash[i]) return Unauthorized(new { message = "Invalid credentials" });
            var token = _jwt.GenerateToken(user);
            return Ok(new { token, expires_in = 3600, user = new { username = user.Username } });
        }
    }
    public class RegisterDto { public string Username { get; set; } public string Password { get; set; } }
    public class LoginDto { public string Username { get; set; } public string Password { get; set; } }
}
