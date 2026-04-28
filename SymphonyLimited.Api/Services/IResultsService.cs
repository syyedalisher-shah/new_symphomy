// =============================================================
// Symphony.Application — Interfaces/IResultsService.cs
// Layer   : Application
// Purpose : Service contract for the Results Engine.
//           Controllers depend on this interface — never on the
//           concrete service class — keeping the API layer
//           decoupled from business logic implementation.
// =============================================================

using SymphonyLimited.Api.DTOs;

namespace SymphonyLimited.Api.Services;

public interface IResultsService
{
    // ── Public portal operations ──────────────────────────────

    /// <summary>
    /// Student-facing roll number lookup.
    /// Returns null (→ 404 in controller) if not found.
    /// </summary>
    Task<ExamResultPublicDto?> GetPublicResultByRollNumberAsync(
        string            rollNumber,
        CancellationToken ct = default);

    /// <summary>
    /// Returns the next upcoming published exam for the portal header.
    /// Returns null when no future exam is scheduled.
    /// </summary>
    Task<UpcomingExamDto?> GetUpcomingExamAsync(CancellationToken ct = default);

    // ── Admin result operations ───────────────────────────────

    Task<IReadOnlyList<ExamResultAdminDto>> GetAllResultsByExamAsync(
        int               examId,
        CancellationToken ct = default);

    Task<ExamResultAdminDto?> GetResultByIdAsync(
        int               id,
        CancellationToken ct = default);

    /// <summary>
    /// Creates a new result record.
    /// Throws <see cref="InvalidOperationException"/> if the
    /// roll number already exists (enforced at service layer
    /// in addition to the DB unique index).
    /// </summary>
    Task<ExamResultAdminDto> CreateResultAsync(
        CreateExamResultDto dto,
        CancellationToken   ct = default);

    Task<ExamResultAdminDto> UpdateResultAsync(
        int                 id,
        UpdateExamResultDto dto,
        CancellationToken   ct = default);

    Task DeleteResultAsync(int id, CancellationToken ct = default);

    // ── Admin exam schedule operations ────────────────────────

    Task<IReadOnlyList<ExamAdminDto>> GetAllExamsAsync(CancellationToken ct = default);

    Task<ExamAdminDto?> GetExamByIdAsync(int id, CancellationToken ct = default);

    Task<ExamAdminDto> CreateExamAsync(CreateExamDto dto, CancellationToken ct = default);

    Task<ExamAdminDto> UpdateExamAsync(int id, UpdateExamDto dto, CancellationToken ct = default);

    Task DeleteExamAsync(int id, CancellationToken ct = default);

    Task PublishExamAsync(int id, CancellationToken ct = default);

    Task UnpublishExamAsync(int id, CancellationToken ct = default);
}
