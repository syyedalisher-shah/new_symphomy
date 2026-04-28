// =============================================================
// Symphony.Domain — Interfaces/ICoursesRepository.cs
// Layer   : Domain  (innermost — zero dependencies)
// Purpose : Repository contract for Course persistence.
//
//   The Domain declares WHAT it needs.
//   Infrastructure (EF Core) decides HOW to provide it.
//   This inversion means the Domain never references EF Core,
//   making it independently testable and ORM-agnostic.
// =============================================================

using Microsoft.EntityFrameworkCore;
namespace SymphonyLimited.Api.Core;

public interface ICoursesRepository
{
    // ── Queries ───────────────────────────────────────────────

    /// <summary>
    /// Returns all courses ordered by track (With Basics first)
    /// then by title. Used by the public course listing page
    /// and the admin courses table.
    /// </summary>
    Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Returns a single course by primary key.
    /// Returns null if no matching record exists.
    /// </summary>
    Task<Course?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Checks whether a course with the exact same title already
    /// exists (case-insensitive). Used to prevent duplicate titles
    /// during both creation and update.
    /// </summary>
    Task<bool> TitleExistsAsync(
        string            title,
        int?              excludeId = null,   // pass the current ID on update to exclude self
        CancellationToken ct = default);

    // ── Write operations ──────────────────────────────────────

    Task AddAsync(Course course, CancellationToken ct = default);

    /// <summary>
    /// Marks the entity as Modified in the EF change tracker.
    /// The caller is responsible for calling SaveChangesAsync.
    /// </summary>
    void Update(Course course);

    void Delete(Course course);

    Task SaveChangesAsync(CancellationToken ct = default);
}
