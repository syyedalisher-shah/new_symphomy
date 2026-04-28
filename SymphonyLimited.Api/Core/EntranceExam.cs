// =============================================================
// Symphony.Domain — Entities/EntranceExam.cs
// Layer   : Domain (innermost — zero dependencies)
// Purpose : Represents a scheduled entrance examination event.
//           Admin creates one record per exam cycle. Students
//           view the upcoming exam info on the public portal.
// =============================================================

using Microsoft.EntityFrameworkCore;
namespace SymphonyLimited.Api.Core;

public class EntranceExam
{
    // ── Primary key ──────────────────────────────────────────
    public int Id { get; private set; }

    // ── Core scheduling fields ───────────────────────────────

    /// <summary>Calendar date the exam will be held.</summary>
    public DateOnly ExamDate { get; private set; }

    /// <summary>Time the exam starts (stored as TimeOnly for clarity).</summary>
    public TimeOnly ExamTime { get; private set; }

    /// <summary>
    /// Human-readable venue description, e.g. "Main Branch — Hall A".
    /// Not a FK — branch management is a separate bounded context.
    /// </summary>
    public string Venue { get; private set; } = string.Empty;

    // ── Fee (admin-controlled, varies each cycle) ────────────

    /// <summary>
    /// Entrance exam fee set by the admin for this specific cycle.
    /// Per the spec: "fees will be decided by the admin alone and
    /// can be varied from time to time."
    /// </summary>
    public decimal ExamFee { get; private set; }

    // ── Visibility flag ──────────────────────────────────────

    /// <summary>
    /// Only published exams are visible on the public portal.
    /// Admin can prepare a record in draft before making it live.
    /// </summary>
    public bool IsPublished { get; private set; }

    // ── Audit ────────────────────────────────────────────────
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // ── Navigation (one exam → many results) ─────────────────
    private readonly List<ExamResult> _results = [];
    public IReadOnlyCollection<ExamResult> Results => _results.AsReadOnly();

    // ── EF Core requires a parameterless constructor ─────────
    private EntranceExam() { }

    // ── Factory method (enforces invariants on creation) ─────
    public static EntranceExam Create(
        DateOnly  examDate,
        TimeOnly  examTime,
        string    venue,
        decimal   examFee)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(venue);

        if (examFee < 0)
            throw new ArgumentOutOfRangeException(nameof(examFee),
                "Exam fee cannot be negative.");

        return new EntranceExam
        {
            ExamDate    = examDate,
            ExamTime    = examTime,
            Venue       = venue.Trim(),
            ExamFee     = examFee,
            IsPublished = false,          // always starts unpublished (draft)
            CreatedAt   = DateTime.UtcNow,
            UpdatedAt   = DateTime.UtcNow,
        };
    }

    // ── Domain behaviour methods ─────────────────────────────

    public void Publish()
    {
        IsPublished = true;
        UpdatedAt   = DateTime.UtcNow;
    }

    public void Unpublish()
    {
        IsPublished = false;
        UpdatedAt   = DateTime.UtcNow;
    }

    public void Update(DateOnly examDate, TimeOnly examTime, string venue, decimal examFee)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(venue);

        if (examFee < 0)
            throw new ArgumentOutOfRangeException(nameof(examFee),
                "Exam fee cannot be negative.");

        ExamDate  = examDate;
        ExamTime  = examTime;
        Venue     = venue.Trim();
        ExamFee   = examFee;
        UpdatedAt = DateTime.UtcNow;
    }
}
