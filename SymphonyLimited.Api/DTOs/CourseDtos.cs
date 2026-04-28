// =============================================================
// Symphony.Application — DTOs/CourseDtos.cs
// Layer   : Application
// Purpose : All Data Transfer Objects for the Courses Engine.
//
//   ┌─ Public (AllowAnonymous) ───────────────────────────────┐
//   │  CourseResponseDto  — returned for GET endpoints        │
//   └─────────────────────────────────────────────────────────┘
//   ┌─ Admin (Roles = "Admin") ───────────────────────────────┐
//   │  CreateCourseDto    — POST /api/courses body            │
//   │  UpdateCourseDto    — PUT  /api/courses/{id} body       │
//   └─────────────────────────────────────────────────────────┘
//
//   Field naming deliberately matches the JS property names
//   expected by courses.html (camelCase via JSON serialisation):
//     title, fee, durationInMonths, includesBasics
// =============================================================

using System.ComponentModel.DataAnnotations;

namespace SymphonyLimited.Api.DTOs;

// ─────────────────────────────────────────────────────────────
// PUBLIC RESPONSE DTO
// ─────────────────────────────────────────────────────────────

/// <summary>
/// Returned by both GET /api/courses and GET /api/courses/{id}.
/// Read-only record — deserialized once, never mutated.
/// </summary>
public sealed record CourseResponseDto(
    int      Id,
    string   Title,
    decimal  Fee,
    int      DurationInMonths,
    bool     IncludesBasics,
    /// <summary>
    /// Human-readable track label derived in the service layer.
    /// Matches the badge text rendered in courses.html:
    ///   "With Basics" | "Without Basics"
    /// </summary>
    string   TrackLabel,
    /// <summary>
    /// Monthly fee breakdown (Fee ÷ DurationInMonths).
    /// Pre-calculated server-side so the frontend fee-preview
    /// strip never needs to divide — just display the value.
    /// </summary>
    decimal  FeePerMonth,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

// ─────────────────────────────────────────────────────────────
// ADMIN — CREATE DTO
// ─────────────────────────────────────────────────────────────

/// <summary>
/// Request body for POST /api/courses.
///
/// Validation mirrors the client-side validation in courses.html
/// so both layers reject bad data with consistent error messages.
///
/// Per spec values (enforced as suggestions, not hard limits):
///   With Basics    → 6 months · $6,000
///   Without Basics → 4 months · $4,275
/// Admin may set custom values; the spec amounts are just defaults.
/// </summary>
public sealed class CreateCourseDto
{
    [Required(ErrorMessage = "Course title is required.")]
    [StringLength(200, MinimumLength = 3,
        ErrorMessage = "Title must be between 3 and 200 characters.")]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = "Course fee is required.")]
    [Range(0.01, 999_999.99,
        ErrorMessage = "Fee must be greater than zero.")]
    public decimal Fee { get; init; }

    [Required(ErrorMessage = "Duration is required.")]
    [Range(1, 24,
        ErrorMessage = "Duration must be between 1 and 24 months.")]
    public int DurationInMonths { get; init; }

    /// <summary>
    /// true  → With Basics track (typically 6 months, $6,000)
    /// false → Without Basics track (typically 4 months, $4,275)
    /// </summary>
    [Required]
    public bool IncludesBasics { get; init; }
}

// ─────────────────────────────────────────────────────────────
// ADMIN — UPDATE DTO
// ─────────────────────────────────────────────────────────────

/// <summary>
/// Request body for PUT /api/courses/{id}.
/// All fields are updatable — unlike ExamResult where RollNumber
/// is immutable, Course has no truly immutable business key.
/// </summary>
public sealed class UpdateCourseDto
{
    [Required(ErrorMessage = "Course title is required.")]
    [StringLength(200, MinimumLength = 3,
        ErrorMessage = "Title must be between 3 and 200 characters.")]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = "Course fee is required.")]
    [Range(0.01, 999_999.99,
        ErrorMessage = "Fee must be greater than zero.")]
    public decimal Fee { get; init; }

    [Required(ErrorMessage = "Duration is required.")]
    [Range(1, 24,
        ErrorMessage = "Duration must be between 1 and 24 months.")]
    public int DurationInMonths { get; init; }

    [Required]
    public bool IncludesBasics { get; init; }
}
