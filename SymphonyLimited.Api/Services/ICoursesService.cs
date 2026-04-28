// =============================================================
// Symphony.Application — Interfaces/ICoursesService.cs
// Layer   : Application
// Purpose : Service contract for the Courses Engine.
//
//   The CoursesController depends on this interface — never on
//   the concrete CoursesService class. This keeps the API layer
//   decoupled from business logic and trivially testable with
//   a mock implementation.
//
//   Exception contract (controllers translate these to HTTP):
//   ┌─────────────────────────────────────────────────────────┐
//   │  KeyNotFoundException      → 404 Not Found              │
//   │  InvalidOperationException → 409 Conflict               │
//   │  ArgumentException         → 400 Bad Request            │
//   └─────────────────────────────────────────────────────────┘
// =============================================================

using SymphonyLimited.Api.DTOs ;

namespace SymphonyLimited.Api.Services;

public interface ICoursesService
{
    // ── Public portal operations ──────────────────────────────

    /// <summary>Returns all courses. Ordered: With Basics first, then by title.</summary>
    Task<IReadOnlyList<CourseResponseDto>> GetAllCoursesAsync(CancellationToken ct = default);

    /// <summary>
    /// Returns a single course by ID.
    /// Throws <see cref="KeyNotFoundException"/> if not found.
    /// </summary>
    Task<CourseResponseDto> GetCourseByIdAsync(int id, CancellationToken ct = default);

    // ── Admin operations ──────────────────────────────────────

    /// <summary>
    /// Creates a new course.
    /// Throws <see cref="InvalidOperationException"/> if a course
    /// with the same title already exists (case-insensitive).
    /// </summary>
    Task<CourseResponseDto> CreateCourseAsync(
        CreateCourseDto   dto,
        CancellationToken ct = default);

    /// <summary>
    /// Updates an existing course.
    /// Throws <see cref="KeyNotFoundException"/> if not found.
    /// Throws <see cref="InvalidOperationException"/> if the new
    /// title conflicts with another existing course.
    /// </summary>
    Task<CourseResponseDto> UpdateCourseAsync(
        int               id,
        UpdateCourseDto   dto,
        CancellationToken ct = default);

    /// <summary>
    /// Permanently deletes a course.
    /// Throws <see cref="KeyNotFoundException"/> if not found.
    /// </summary>
    Task DeleteCourseAsync(int id, CancellationToken ct = default);
}
