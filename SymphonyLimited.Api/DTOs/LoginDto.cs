// =============================================================
// Symphony.Application — DTOs/LoginDto.cs
// Layer   : Application
// Purpose : Request body and response envelope for the login
//           endpoint. Kept in the Application layer so the
//           API layer depends on DTOs, never on raw strings.
// =============================================================

using System.ComponentModel.DataAnnotations;

namespace SymphonyLimited.Api.DTOs;

// ── Request ───────────────────────────────────────────────────

/// <summary>
/// POST /api/auth/login  — request body.
/// [Required] + [StringLength] validate at the API boundary
/// before the credential check runs.
/// </summary>
public sealed class LoginRequestDto
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 1)]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 1)]
    public string Password { get; init; } = string.Empty;
}

// ── Response ──────────────────────────────────────────────────

/// <summary>
/// Returned to the client on successful authentication.
///
/// ExpiresAt is included so the frontend can schedule a
/// proactive token refresh or redirect to login before the
/// token silently expires mid-session.
/// </summary>
public sealed record LoginResponseDto(
    string   Token,
    string   Username,
    string   Role,
    DateTime ExpiresAt
);
