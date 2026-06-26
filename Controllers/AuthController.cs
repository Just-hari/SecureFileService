using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SecureFileService.Models;
using SecureFileService.Data;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace SecureFileService.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly byte[] _jwtKey;
        private readonly string _jwtIssuer;
        private readonly string _jwtAudience;

        public AuthController(AppDbContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;

            var configuredKey = configuration["Jwt:Key"];
            _jwtIssuer = configuration["Jwt:Issuer"] ?? string.Empty;
            _jwtAudience = configuration["Jwt:Audience"] ?? string.Empty;

            if (string.IsNullOrWhiteSpace(configuredKey) || configuredKey.Length < 32)
            {
                throw new InvalidOperationException("JWT key is missing or too short. Use at least 32 characters in Jwt:Key.");
            }

            _jwtKey = Encoding.UTF8.GetBytes(configuredKey);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (request == null)
                return BadRequest("Request body is required");

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var passwordErrors = ValidatePassword(request.Password);
            if (passwordErrors.Count > 0)
            {
                return BadRequest(new
                {
                    error = "Password validation failed",
                    details = passwordErrors
                });
            }

            var normalizedUsername = request.Username.Trim();
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var userExists = await _dbContext.Users.AnyAsync(u =>
                u.Username.ToLower() == normalizedUsername.ToLower() ||
                u.Email.ToLower() == normalizedEmail);

            if (userExists)
                return Conflict(new { error = "User already exists" });

            var user = new User
            {
                Username = normalizedUsername,
                Email = normalizedEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "User registered successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is required");

                if (!ModelState.IsValid)
                    return ValidationProblem(ModelState);

                var input = request.UsernameOrEmail.Trim();

                var user = await _dbContext.Users.FirstOrDefaultAsync(u =>
                    u.Username.ToLower() == input.ToLower() ||
                    u.Email.ToLower() == input.ToLower());

                if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                    return Unauthorized("Invalid credentials");

                user.LastLogin = DateTime.UtcNow;
                await _dbContext.SaveChangesAsync();

                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Name, user.Username)
                    }),
                    Issuer = _jwtIssuer,
                    Audience = _jwtAudience,
                    Expires = DateTime.UtcNow.AddHours(1),
                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(_jwtKey),
                        SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);

                return Ok(new { token = tokenHandler.WriteToken(token) });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        private static List<string> ValidatePassword(string password)
        {
            var errors = new List<string>();

            if (password.Length < 8)
                errors.Add("Password must be at least 8 characters long");

            if (!Regex.IsMatch(password, "[A-Z]"))
                errors.Add("Password must include at least one uppercase letter");

            if (!Regex.IsMatch(password, "[a-z]"))
                errors.Add("Password must include at least one lowercase letter");

            if (!Regex.IsMatch(password, "[0-9]"))
                errors.Add("Password must include at least one numeric digit");

            if (!Regex.IsMatch(password, "[^a-zA-Z0-9]"))
                errors.Add("Password must include at least one special character");

            return errors;
        }
    }
}