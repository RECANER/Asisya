using Asisya.ProviderOptimizer.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Asisya.ProviderOptimizer.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Authenticates an ASISYA operator or admin user and issues a signed JWT Bearer Token with roles.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { Message = "Email and Password are required." });
        }

        if (request.Password != "admin123")
        {
            return Unauthorized(new { Message = "Credenciales inválidas. Usa password: admin123" });
        }

        // Determine user role (Admin for admin@asisya.com, Operator for others)
        string role = request.Email.StartsWith("admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Operator";

        var secretKey = _configuration["Jwt:SecretKey"] ?? "ASISYA_SUPER_SECRET_JWT_KEY_2026_PRODUCTION_SECURE_123456789!";
        var issuer = _configuration["Jwt:Issuer"] ?? "AsisyaAuthServer";
        var audience = _configuration["Jwt:Audience"] ?? "AsisyaClients";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiresAt = DateTime.UtcNow.AddHours(8);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, request.Email),
            new Claim(JwtRegisteredClaimNames.Email, request.Email),
            new Claim(ClaimTypes.Role, role),
            new Claim("Role", role),
            new Claim("TenantId", "ASISYA-COLOMBIA"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds
        );

        var jwtString = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new AuthResponseDto(jwtString, request.Email, role, expiresAt));
    }
}
