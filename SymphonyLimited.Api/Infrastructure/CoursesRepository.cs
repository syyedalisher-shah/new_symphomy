using Microsoft.EntityFrameworkCore;
using SymphonyLimited.Api.Core;

namespace SymphonyLimited.Api.Infrastructure; // آپ کا مین فولڈر

public sealed class CoursesRepository(SymphonyDbContext db) : ICoursesRepository
{
    // ── Queries ───────────────────────────────────────────────

    public async Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Courses
            // With Basics courses first (true > false in descending boolean sort),
            // then alphabetical by title within each group.
            .OrderByDescending(c => c.IncludesBasics)
            .ThenBy(c => c.Title)
            .AsNoTracking()          // read-only query — no change tracking needed
            .ToListAsync(ct);
    }

    public async Task<Course?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        // No AsNoTracking here — the result may be passed to Update() or Delete()
        // which require the entity to be tracked by EF.
        return await db.Courses
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<bool> TitleExistsAsync(
        string title, int? excludeId = null, CancellationToken ct = default)
    {
        // Normalise both sides to lower-case for a case-insensitive comparison
        // that works across all SQL Server collations.
        var normalised = title.Trim().ToLowerInvariant();

        return await db.Courses
            .AsNoTracking()
            .AnyAsync(c =>
                c.Title.ToLower() == normalised &&
                (excludeId == null || c.Id != excludeId.Value),
                ct);
    }

    // ── Write operations ──────────────────────────────────────

    public async Task AddAsync(Course course, CancellationToken ct = default)
        => await db.Courses.AddAsync(course, ct);

    public void Update(Course course)
        => db.Courses.Update(course);

    public void Delete(Course course)
        => db.Courses.Remove(course);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}