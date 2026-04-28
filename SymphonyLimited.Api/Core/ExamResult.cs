// =============================================================
// Symphony.Domain — Entities/ExamResult.cs
// Layer   : Domain (innermost — zero dependencies)
// Purpose : Represents a single student's entrance exam result.
//           This is the central entity of the Results Engine.
//           Admin enters one record per student after marking.
//           Students look up their record by RollNumber.
// =============================================================

using Microsoft.EntityFrameworkCore;
namespace SymphonyLimited.Api.Core;

public class ExamResult
{
    // ── Primary key ──────────────────────────────────────────
    public int Id { get; private set; }

    // ── Foreign key → EntranceExam ───────────────────────────
    public int EntranceExamId { get; private set; }
    public EntranceExam EntranceExam { get; private set; } = null!;

    // ── Student identification ───────────────────────────────

    /// <summary>
    /// The unique roll number printed on the student's
    /// acknowledgement card when they applied for the exam.
    /// This is the public lookup key — indexed + unique in DB.
    /// Stored normalised to UPPER-CASE for case-insensitive lookups.
    /// </summary>
    public string RollNumber { get; private set; } = string.Empty;

    public string StudentName { get; private set; } = string.Empty;

    // ── Exam outcome ─────────────────────────────────────────

    /// <summary>Raw marks scored in the entrance examination.</summary>
    public decimal MarksSecured { get; private set; }

    /// <summary>
    /// The class the student is allocated to based on their score.
    /// Expected values: "With Basics" | "Without Basics"
    /// Stored as a string so admin can extend without a migration.
    /// </summary>
    public string AllocatedClass { get; private set; } = string.Empty;

    // ── Fee & payment deadline ───────────────────────────────

    /// <summary>
    /// Course fees applicable to this student (varies by class
    /// and by whatever the admin set for this cycle).
    /// With Basics: $6,000 | Without Basics: $4,275 (spec values,
    /// but admin-configurable so we store the actual amount here).
    /// </summary>
    public decimal CourseFees { get; private set; }

    /// <summary>
    /// The last date by which the student must pay and register.
    /// Per the spec: student must visit at least 1 day before
    /// their class commences.
    /// </summary>
    public DateOnly PaymentLastDate { get; private set; }

    // ── Audit ────────────────────────────────────────────────
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // ── EF Core requires a parameterless constructor ─────────
    private ExamResult() { }

    // ── Factory method ───────────────────────────────────────
    public static ExamResult Create(
        int      entranceExamId,
        string   rollNumber,
        string   studentName,
        decimal  marksSecured,
        string   allocatedClass,
        decimal  courseFees,
        DateOnly paymentLastDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rollNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(studentName);
        ArgumentException.ThrowIfNullOrWhiteSpace(allocatedClass);

        if (marksSecured < 0)
            throw new ArgumentOutOfRangeException(nameof(marksSecured),
                "Marks secured cannot be negative.");

        if (courseFees < 0)
            throw new ArgumentOutOfRangeException(nameof(courseFees),
                "Course fees cannot be negative.");

        return new ExamResult
        {
            EntranceExamId  = entranceExamId,
            RollNumber      = rollNumber.Trim().ToUpperInvariant(), // normalise for lookup
            StudentName     = studentName.Trim(),
            MarksSecured    = marksSecured,
            AllocatedClass  = allocatedClass.Trim(),
            CourseFees      = courseFees,
            PaymentLastDate = paymentLastDate,
            CreatedAt       = DateTime.UtcNow,
            UpdatedAt       = DateTime.UtcNow,
        };
    }

    // ── Domain behaviour ─────────────────────────────────────

    /// <summary>
    /// Admin corrects a result after initial entry.
    /// RollNumber is intentionally NOT updatable — it is an
    /// immutable identifier. Create a new record instead.
    /// </summary>
    public void Update(
        string   studentName,
        decimal  marksSecured,
        string   allocatedClass,
        decimal  courseFees,
        DateOnly paymentLastDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(studentName);
        ArgumentException.ThrowIfNullOrWhiteSpace(allocatedClass);

        if (marksSecured < 0)
            throw new ArgumentOutOfRangeException(nameof(marksSecured),
                "Marks secured cannot be negative.");

        if (courseFees < 0)
            throw new ArgumentOutOfRangeException(nameof(courseFees),
                "Course fees cannot be negative.");

        StudentName     = studentName.Trim();
        MarksSecured    = marksSecured;
        AllocatedClass  = allocatedClass.Trim();
        CourseFees      = courseFees;
        PaymentLastDate = paymentLastDate;
        UpdatedAt       = DateTime.UtcNow;
    }
}
