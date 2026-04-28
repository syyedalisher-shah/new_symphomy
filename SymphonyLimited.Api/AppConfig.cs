// =============================================================
// Symphony.API — Config/JwtConfig.cs
// Layer   : API
// Purpose : Strongly-typed configuration POCOs bound directly
//           from appsettings.json via IOptions<T>.
//
//   This pattern gives you:
//   ✓ Compile-time property names (no magic strings)
//   ✓ Automatic validation via [Required] on startup
//   ✓ Easy unit testing — just new up the config object
// =============================================================

using System.ComponentModel.DataAnnotations;

namespace Symphony.API.Config;

// ─────────────────────────────────────────────────────────────
// JWT signing & validation parameters
// ─────────────────────────────────────────────────────────────
public sealed class JwtConfig
{
    public const string SectionName = "Jwt";

    /// <summary>
    /// HMAC-SHA256 signing key.
    /// MUST be at least 32 characters (256 bits).
    /// Set via environment variable in production:
    ///   JWT__SecretKey=your-very-long-random-secret
    /// </summary>
    [Required(ErrorMessage = "Jwt:SecretKey is required.")]
    [MinLength(32, ErrorMessage = "Jwt:SecretKey must be at least 32 characters.")]
    public string SecretKey { get; init; } = string.Empty;

    /// <summary>Identifies the token producer. Usually your API URL.</summary>
    [Required]
    public string Issuer { get; init; } = string.Empty;

    /// <summary>Identifies the intended consumer. Usually your frontend URL.</summary>
    [Required]
    public string Audience { get; init; } = string.Empty;

    /// <summary>Token lifetime in hours. Default: 8 (a full working day).</summary>
    [Range(1, 72)]
    public int ExpiryHours { get; init; } = 8;
}

// ─────────────────────────────────────────────────────────────
// Hardcoded admin credential (Phase 2 — single admin)
// ─────────────────────────────────────────────────────────────
public sealed class AdminCredentialsConfig
{
    public const string SectionName = "AdminCredentials";

    [Required]
    public string Username { get; init; } = string.Empty;

    /// <summary>
    /// BCrypt hash of the admin password.
    /// NEVER store the plain-text password — only the hash.
    ///
    /// To generate a new hash, run this once in a scratch console:
    ///   Console.WriteLine(BCrypt.Net.BCrypt.HashPassword("your_password"));
    ///
    /// Default hash below = "password123" (work factor 12).
    /// CHANGE THIS before any deployment.
    /// </summary>
    [Required]
    public string PasswordHash { get; init; } = string.Empty;
}
