// =============================================================
// Symphony.Application — DTOs/ResultDtos.cs
// Layer   : Application
// Purpose : All Data Transfer Objects for the Results Engine.
//
//   ┌─ Public (no auth) ──────────────────────────────────────┐
//   │  ExamResultPublicDto   — student-facing result card      │
//   │  UpcomingExamDto       — public portal exam info panel   │
//   └─────────────────────────────────────────────────────────┘
//   ┌─ Admin (requires JWT) ──────────────────────────────────┐
//   │  ExamResultAdminDto    — full result row for admin table │
//   │  CreateExamResultDto   — POST body (create result)       │
//   │  UpdateExamResultDto   — PUT body  (edit result)         │
//   │  CreateExamDto         — POST body (schedule exam)       │
//   │  UpdateExamDto         — PUT body  (edit exam)           │
//   │  ExamAdminDto          — full exam row for admin table   │
//   └─────────────────────────────────────────────────────────┘
// =============================================================

using System.ComponentModel.DataAnnotations;

namespace SymphonyLimited.Api.DTOs;

// ─────────────────────────────────────────────────────────────
// PUBLIC DTOs  (returned to unauthenticated students)
// Never expose internal IDs or admin-only fields here.
// ─────────────────────────────────────────────────────────────

/// <summary>
/// The result card shown to a student after a roll-number lookup.
/// Maps directly to the 6-field result card in the UI spec.
/// </summary>
public sealed record ExamResultPublicDto(
    string  RollNumber,
    string  StudentName,
    decimal MarksSecured,
    string  AllocatedClass,
    decimal CourseFees,
    DateOnly PaymentLastDate
);

/// <summary>
/// Upcoming exam info shown in the portal header panel
/// so students know when and where to sit the next exam.
/// </summary>
public sealed record UpcomingExamDto(
    int      Id,
    DateOnly ExamDate,
    TimeOnly ExamTime,
    string   Venue,
    decimal  ExamFee
);


// ─────────────────────────────────────────────────────────────
// ADMIN DTOs  (returned to / accepted from authenticated admin)
// ─────────────────────────────────────────────────────────────

/// <summary>Full result row for the admin results management table.</summary>
public sealed record ExamResultAdminDto(
    int      Id,
    int      EntranceExamId,
    string   RollNumber,
    string   StudentName,
    decimal  MarksSecured,
    string   AllocatedClass,
    decimal  CourseFees,
    DateOnly PaymentLastDate,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

/// <summary>
/// Request body for POST /api/admin/results.
/// Validation attributes enforce all business rules at the API boundary
/// before the data ever reaches the service layer.
/// </summary>
public sealed class CreateExamResultDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "A valid EntranceExamId is required.")]
    public int EntranceExamId { get; init; }

    [Required]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Roll number must be between 2 and 50 characters.")]
    public string RollNumber { get; init; } = string.Empty;

    [Required]
    [StringLength(150, MinimumLength = 2,
        ErrorMessage = "Student name must be between 2 and 150 characters.")]
    public string StudentName { get; init; } = string.Empty;

    [Required]
    [Range(0, 100, ErrorMessage = "Marks secured must be between 0 and 100.")]
    public decimal MarksSecured { get; init; }

    [Required]
    [StringLength(50, ErrorMessage = "Allocated class cannot exceed 50 characters.")]
    public string AllocatedClass { get; init; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Course fees must be greater than zero.")]
    public decimal CourseFees { get; init; }

    [Required]
    public DateOnly PaymentLastDate { get; init; }
}

/// <summary>
/// Request body for PUT /api/admin/results/{id}.
/// RollNumber is deliberately excluded — it is an immutable
/// identifier. A correction to a roll number requires deleting
/// and re-creating the record.
/// </summary>
public sealed class UpdateExamResultDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string StudentName { get; init; } = string.Empty;

    [Required]
    [Range(0, 100)]
    public decimal MarksSecured { get; init; }

    [Required]
    [StringLength(50)]
    public string AllocatedClass { get; init; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal CourseFees { get; init; }

    [Required]
    public DateOnly PaymentLastDate { get; init; }
}

// ─────────────────────────────────────────────────────────────
// EXAM SCHEDULE DTOs
// ─────────────────────────────────────────────────────────────

/// <summary>Full exam row for admin exam management table.</summary>
public sealed record ExamAdminDto(
    int      Id,
    DateOnly ExamDate,
    TimeOnly ExamTime,
    string   Venue,
    decimal  ExamFee,
    bool     IsPublished,
    int      ResultCount,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public sealed class CreateExamDto
{
    [Required]
    public DateOnly ExamDate { get; init; }

    [Required]
    public TimeOnly ExamTime { get; init; }

    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Venue { get; init; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Exam fee must be greater than zero.")]
    public decimal ExamFee { get; init; }
}

public sealed class UpdateExamDto
{
    [Required]
    public DateOnly ExamDate { get; init; }

    [Required]
    public TimeOnly ExamTime { get; init; }

    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Venue { get; init; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal ExamFee { get; init; }
}
