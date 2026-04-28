using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Symphony.API.Config;
using SymphonyLimited.Api.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SymphonyLimited.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    IOptions<AdminCredentialsConfig> adminConfig,
    IOptions<JwtConfig> jwtConfig) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequestDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var admin = adminConfig.Value;
        var jwt = jwtConfig.Value;

        // ── Step 1: Verify username (case-sensitive) ─────────
        if (!string.Equals(dto.Username, admin.Username, StringComparison.Ordinal))
        {
            return Unauthorized(InvalidCredentialsProblem());
        }

        // ── Step 2: Verify password against BCrypt hash ──────
        // BCrypt.Verify is timing-safe — prevents timing attacks.
        // The hash in appsettings.json was generated with:
        //   BCrypt.Net.BCrypt.HashPassword("your_password")
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, admin.PasswordHash))
        {
            return Unauthorized(InvalidCredentialsProblem());
        }

        // ── Step 3: Build JWT claims ─────────────────────────
        var expiresAt = DateTime.UtcNow.AddHours(jwt.ExpiryHours);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,   admin.Username),
            new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64),
            new Claim(ClaimTypes.Name,               admin.Username),
            new Claim(ClaimTypes.Role,               "Admin"),
        };

        // ── Step 4: Sign and encode the token ────────────────
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwt.Issuer,
            audience: jwt.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new LoginResponseDto(
            Token: tokenString,
            Username: admin.Username,
            Role: "Admin",
            ExpiresAt: expiresAt
        ));
    }

    private static ProblemDetails InvalidCredentialsProblem() => new()
    {
        Title = "Authentication failed.",
        Detail = "The username or password is incorrect.",
        Status = StatusCodes.Status401Unauthorized,
    };
}
