using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApexCare.Application.Common.Interfaces;
using ApexCare.Domain.Entities;
using ApexCare.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ApexCare.WebApi.Controllers;

public class AuthController : ApiControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly IApplicationDbContext _context;

    public AuthController(IConfiguration configuration, IApplicationDbContext context)
    {
        _configuration = configuration;
        _context = context;
    }

    [HttpPost("mock-login")]
    public async Task<IActionResult> MockLogin([FromBody] LoginRequest request)
    {
        // 1. Verify mock login is allowed in config
        var useMock = _configuration.GetValue<bool>("Aws:UseMockAws", true);
        if (!useMock)
        {
            return BadRequest(new { Message = "Mock authentication is disabled in production." });
        }

        // 2. Validate email and fetch user from DB
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());
        if (user == null)
        {
            // Auto-provision if mock login with non-existent seeded email
            var cognitoSub = request.Email.Contains("doctor") ? "doctor-1" : "patient-1";
            var role = request.Email.Contains("doctor") ? UserRole.Doctor : UserRole.Patient;
            var name = request.Email.Contains("doctor") ? "Dr. Jane Smith" : "John Doe";

            user = new User
            {
                Id = Guid.NewGuid(),
                CognitoSub = cognitoSub,
                Email = request.Email,
                FullName = name,
                Role = role,
                Timezone = "America/New_York"
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync(default);
        }

        // 3. Generate symmetric JWT token matching backend validations
        var tokenHandler = new JwtSecurityTokenHandler();
        var secretKey = _configuration["Jwt:MockSecret"] ?? "ApexCareSuperSecretMockSecurityKey123!";
        var key = Encoding.UTF8.GetBytes(secretKey);
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.CognitoSub),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("sub", user.CognitoSub),
                new Claim("role", user.Role.ToString())
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            Issuer = "ApexCareIssuer",
            Audience = "ApexCareAudience",
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return Ok(new
        {
            Token = tokenString,
            User = new
            {
                user.Id,
                user.Email,
                user.FullName,
                Role = user.Role.ToString(),
                user.Timezone
            }
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (string.IsNullOrEmpty(sub))
        {
            return Unauthorized();
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.CognitoSub == sub);
        if (user == null)
        {
            return NotFound(new { Message = "User profile not found." });
        }

        return Ok(new
        {
            user.Id,
            user.Email,
            user.FullName,
            Role = user.Role.ToString(),
            user.Timezone
        });
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
}
