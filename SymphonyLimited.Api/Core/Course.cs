// =============================================================
// Symphony.Domain — Entities/Course.cs
// Layer   : Domain  (innermost — zero dependencies)
// Purpose : The Course aggregate root.
//
//   If you already have a Course entity in your project, compare
//   it with this file and ADD any missing members (private setters,
//   the Update() method, CreatedAt/UpdatedAt, and the factory).
//   Do NOT simply replace if you have existing data migrations.
//
//   Key design decisions:
//   • Private setters  — the object is only mutated through
//     named domain methods, preventing accidental mass-assignment
//   • Factory method   — validates all invariants at creation time
//     so an invalid entity can never be persisted
//   • No EF annotations — Fluent API in DbContext handles mapping
// =============================================================

using Microsoft.EntityFrameworkCore;
namespace SymphonyLimited.Api.Core; 

public class Course
{
    // ── Primary key ───────────────────────────────────────────
    public int Id { get; private set; }

    // ── Core properties ───────────────────────────────────────

    /// <summary>Course title, e.g. "IT Certification — With Basics".</summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>
    /// Total course fee in USD.
    /// Admin-configurable per spec: "fees will be decided by the
    /// admin alone and can be varied from time to time."
    /// Typical values: $6,000 (With Basics) / $4,275 (Without Basics).
    /// </summary>
    public decimal Fee { get; private set; }

    /// <summary>Total duration of the course track in calendar months.</summary>
    public int DurationInMonths { get; private set; }

    /// <summary>
    /// Determines whether this course starts from fundamentals.
    /// true  → "With Basics"    track (longer, higher fee)
    /// false → "Without Basics" track (shorter, lower fee)
    /// This flag drives placement after the entrance exam.
    /// </summary>
    public bool IncludesBasics { get; private set; }

    // ── Audit ─────────────────────────────────────────────────
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // ── EF Core requires a parameterless constructor ──────────
    // Keep private to enforce use of the factory method.
    private Course() { }

    // ── Factory method ────────────────────────────────────────

    /// <summary>
    /// Creates a validated Course instance.
    /// All business invariants are checked here so bad data
    /// is rejected before it ever reaches the repository.
    /// </summary>
    public static Course Create(
        string  title,
        decimal fee,
        int     durationInMonths,
        bool    includesBasics)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        if (fee <= 0)
            throw new ArgumentOutOfRangeException(nameof(fee),
                "Course fee must be greater than zero.");

        if (durationInMonths < 1 || durationInMonths > 24)
            throw new ArgumentOutOfRangeException(nameof(durationInMonths),
                "Duration must be between 1 and 24 months.");

        return new Course
        {
            Title            = title.Trim(),
            Fee              = fee,
            DurationInMonths = durationInMonths,
            IncludesBasics   = includesBasics,
            CreatedAt        = DateTime.UtcNow,
            UpdatedAt        = DateTime.UtcNow,
        };
    }

    // ── Domain behaviour ──────────────────────────────────────

    /// <summary>
    /// Updates all mutable course properties.
    /// Runs the same invariant checks as the factory method so
    /// update operations cannot produce an invalid state.
    /// </summary>
    public void Update(
        string  title,
        decimal fee,
        int     durationInMonths,
        bool    includesBasics)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        if (fee <= 0)
            throw new ArgumentOutOfRangeException(nameof(fee),
                "Course fee must be greater than zero.");

        if (durationInMonths < 1 || durationInMonths > 24)
            throw new ArgumentOutOfRangeException(nameof(durationInMonths),
                "Duration must be between 1 and 24 months.");

        Title            = title.Trim();
        Fee              = fee;
        DurationInMonths = durationInMonths;
        IncludesBasics   = includesBasics;
        UpdatedAt        = DateTime.UtcNow;
    }
}
