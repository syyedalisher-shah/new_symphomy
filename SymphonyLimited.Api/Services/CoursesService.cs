// =============================================================
// Symphony.Application — Services/CoursesService.cs
// Layer   : Application
// Purpose : All business logic for the Courses Engine.
//
//   Responsibilities:
//   ① Orchestrate repository calls (no raw DbContext here)
//   ② Enforce business rules (title uniqueness, fee validation)
//   ③ Map Domain entities → Application DTOs
//   ④ Throw typed exceptions that controllers translate to HTTP
//
//   Deliberately has no dependency on EF Core, HTTP, or ASP.NET.
//   This keeps the business logic independently unit-testable.
// =============================================================

using SymphonyLimited.Api.DTOs;
using SymphonyLimited.Api.Core;

namespace SymphonyLimited.Api.Services;

public sealed class CoursesService(ICoursesRepository repo) : ICoursesService
{
    // ══════════════════════════════════════════════════════════
    // PUBLIC — Read operations
    // ══════════════════════════════════════════════════════════

    public async Task<IReadOnlyList<CourseResponseDto>> GetAllCoursesAsync(
        CancellationToken ct = default)
    {
        var courses = await repo.GetAllAsync(ct);

        // Map all entities to DTOs in one pass.
        // ToList() materialises before AsReadOnly() to satisfy
        // the IReadOnlyList<T> return type cleanly.
        return courses
            .Select(MapToDto)
            .ToList()
            .AsReadOnly();
    }

    public async Task<CourseResponseDto> GetCourseByIdAsync(
        int id, CancellationToken ct = default)
    {
        var course = await repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException(
                $"Course with ID {id} was not found.");

        return MapToDto(course);
    }

    // ══════════════════════════════════════════════════════════
    // ADMIN — Write operations
    // ══════════════════════════════════════════════════════════

    public async Task<CourseResponseDto> CreateCourseAsync(
        CreateCourseDto dto, CancellationToken ct = default)
    {
        // ── Business rule: title must be unique ───────────────
        var titleExists = await repo.TitleExistsAsync(dto.Title, excludeId: null, ct);
        if (titleExists)
            throw new InvalidOperationException(
                $"A course titled '{dto.Title}' already exists. " +
                "Course titles must be unique.");

        // ── Create domain entity (invariants enforced inside) ─
        var course = Course.Create(
            title: dto.Title,
            fee: dto.Fee,
            durationInMonths: dto.DurationInMonths,
            includesBasics: dto.IncludesBasics);

        await repo.AddAsync(course, ct);
        await repo.SaveChangesAsync(ct);

        return MapToDto(course);
    }

    public async Task<CourseResponseDto> UpdateCourseAsync(
        int id, UpdateCourseDto dto, CancellationToken ct = default)
    {
        // ── Guard: course must exist ──────────────────────────
        var course = await repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException(
                $"Course with ID {id} was not found.");

        // ── Business rule: new title must not conflict ────────
        // excludeId = id  →  allows the course to keep its own title
        var titleConflict = await repo.TitleExistsAsync(dto.Title, excludeId: id, ct);
        if (titleConflict)
            throw new InvalidOperationException(
                $"Another course titled '{dto.Title}' already exists. " +
                "Course titles must be unique.");

        // ── Apply changes through the domain method ───────────
        course.Update(
            title: dto.Title,
            fee: dto.Fee,
            durationInMonths: dto.DurationInMonths,
            includesBasics: dto.IncludesBasics);

        repo.Update(course);
        await repo.SaveChangesAsync(ct);

        return MapToDto(course);
    }

    public async Task DeleteCourseAsync(int id, CancellationToken ct = default)
    {
        var course = await repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException(
                $"Course with ID {id} was not found.");

        repo.Delete(course);
        await repo.SaveChangesAsync(ct);
    }

    // ══════════════════════════════════════════════════════════
    // PRIVATE MAPPER
    // ══════════════════════════════════════════════════════════

    /// <summary>
    /// Maps a Course entity to the response DTO.
    ///
    /// Business logic baked in here (not in the controller):
    ///   • TrackLabel  — human-readable string matching badge
    ///                   text in courses.html
    ///   • FeePerMonth — pre-calculated to avoid division on
    ///                   the frontend; rounds to 2 decimal places
    ///                   and guards against zero-duration edge case
    /// </summary>
    private static CourseResponseDto MapToDto(Course c) => new(
        Id: c.Id,
        Title: c.Title,
        Fee: c.Fee,
        DurationInMonths: c.DurationInMonths,
        IncludesBasics: c.IncludesBasics,
        TrackLabel: c.IncludesBasics ? "With Basics" : "Without Basics",
        FeePerMonth: c.DurationInMonths > 0
                              ? Math.Round(c.Fee / c.DurationInMonths, 2)
                              : c.Fee,
        CreatedAt: c.CreatedAt,
        UpdatedAt: c.UpdatedAt
    );
}
