// =============================================================
// Symphony.Application — Services/ResultsService.cs
// Layer   : Application
// Purpose : Implements all business logic for the Results Engine.
//           Depends only on Domain interfaces — never on EF Core
//           or any infrastructure concern directly.
//
//   Responsibilities:
//   ① Orchestrates repository calls
//   ② Enforces business rules (roll number uniqueness, etc.)
//   ③ Maps Domain entities → Application DTOs
//   ④ Throws meaningful exceptions that controllers translate
//      into correct HTTP status codes
// =============================================================

using SymphonyLimited.Api.DTOs;
using SymphonyLimited.Api.Core;
using SymphonyLimited.Api.Infrastructure;

namespace SymphonyLimited.Api.Services;

public sealed class ResultsService(
    IResultsRepository resultsRepo,
    IExamsRepository   examsRepo) : IResultsService
{
    // ══════════════════════════════════════════════════════════
    // PUBLIC PORTAL
    // ══════════════════════════════════════════════════════════

    public async Task<ExamResultPublicDto?> GetPublicResultByRollNumberAsync(
        string rollNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(rollNumber))
            return null;

        // Normalise to upper-case — matches how we stored it
        var result = await resultsRepo.GetByRollNumberAsync(
            rollNumber.Trim().ToUpperInvariant(), ct);

        return result is null ? null : MapToPublicDto(result);
    }

    public async Task<UpcomingExamDto?> GetUpcomingExamAsync(CancellationToken ct = default)
    {
        var exam = await examsRepo.GetNextUpcomingAsync(ct);
        return exam is null ? null : MapToUpcomingDto(exam);
    }

    // ══════════════════════════════════════════════════════════
    // ADMIN — RESULTS
    // ══════════════════════════════════════════════════════════

    public async Task<IReadOnlyList<ExamResultAdminDto>> GetAllResultsByExamAsync(
        int examId, CancellationToken ct = default)
    {
        var results = await resultsRepo.GetByExamIdAsync(examId, ct);
        return results.Select(MapToAdminDto).ToList().AsReadOnly();
    }

    public async Task<ExamResultAdminDto?> GetResultByIdAsync(
        int id, CancellationToken ct = default)
    {
        var result = await resultsRepo.GetByIdAsync(id, ct);
        return result is null ? null : MapToAdminDto(result);
    }

    public async Task<ExamResultAdminDto> CreateResultAsync(
        CreateExamResultDto dto, CancellationToken ct = default)
    {
        // ── Business rule: roll number must be globally unique ──
        var normalisedRoll = dto.RollNumber.Trim().ToUpperInvariant();
        var exists = await resultsRepo.RollNumberExistsAsync(normalisedRoll, ct);

        if (exists)
            throw new InvalidOperationException(
                $"A result with roll number '{normalisedRoll}' already exists. " +
                "Roll numbers must be unique across all exam cycles.");

        // ── Validate the referenced exam exists ─────────────────
        var exam = await examsRepo.GetByIdAsync(dto.EntranceExamId, ct)
            ?? throw new KeyNotFoundException(
                $"EntranceExam with ID {dto.EntranceExamId} was not found.");

        // ── Create the domain entity (invariants enforced inside) ─
        var result = ExamResult.Create(
            entranceExamId: exam.Id,
            rollNumber:     dto.RollNumber,
            studentName:    dto.StudentName,
            marksSecured:   dto.MarksSecured,
            allocatedClass: dto.AllocatedClass,
            courseFees:     dto.CourseFees,
            paymentLastDate:dto.PaymentLastDate);

        await resultsRepo.AddAsync(result, ct);
        await resultsRepo.SaveChangesAsync(ct);

        return MapToAdminDto(result);
    }

    public async Task<ExamResultAdminDto> UpdateResultAsync(
        int id, UpdateExamResultDto dto, CancellationToken ct = default)
    {
        var result = await resultsRepo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Result with ID {id} was not found.");

        // Domain entity enforces its own invariants inside Update()
        result.Update(
            studentName:     dto.StudentName,
            marksSecured:    dto.MarksSecured,
            allocatedClass:  dto.AllocatedClass,
            courseFees:      dto.CourseFees,
            paymentLastDate: dto.PaymentLastDate);

        resultsRepo.Update(result);
        await resultsRepo.SaveChangesAsync(ct);

        return MapToAdminDto(result);
    }

    public async Task DeleteResultAsync(int id, CancellationToken ct = default)
    {
        var result = await resultsRepo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Result with ID {id} was not found.");

        resultsRepo.Delete(result);
        await resultsRepo.SaveChangesAsync(ct);
    }

    // ══════════════════════════════════════════════════════════
    // ADMIN — EXAM SCHEDULE
    // ══════════════════════════════════════════════════════════

    public async Task<IReadOnlyList<ExamAdminDto>> GetAllExamsAsync(CancellationToken ct = default)
    {
        var exams = await examsRepo.GetAllAsync(ct);
        return exams.Select(MapToExamAdminDto).ToList().AsReadOnly();
    }

    public async Task<ExamAdminDto?> GetExamByIdAsync(int id, CancellationToken ct = default)
    {
        var exam = await examsRepo.GetByIdAsync(id, ct);
        return exam is null ? null : MapToExamAdminDto(exam);
    }

    public async Task<ExamAdminDto> CreateExamAsync(
        CreateExamDto dto, CancellationToken ct = default)
    {
        var exam = EntranceExam.Create(
            examDate: dto.ExamDate,
            examTime: dto.ExamTime,
            venue:    dto.Venue,
            examFee:  dto.ExamFee);

        await examsRepo.AddAsync(exam, ct);
        await examsRepo.SaveChangesAsync(ct);

        return MapToExamAdminDto(exam);
    }

    public async Task<ExamAdminDto> UpdateExamAsync(
        int id, UpdateExamDto dto, CancellationToken ct = default)
    {
        var exam = await examsRepo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Exam with ID {id} was not found.");

        exam.Update(dto.ExamDate, dto.ExamTime, dto.Venue, dto.ExamFee);

        examsRepo.Update(exam);
        await examsRepo.SaveChangesAsync(ct);

        return MapToExamAdminDto(exam);
    }

    public async Task DeleteExamAsync(int id, CancellationToken ct = default)
    {
        var exam = await examsRepo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Exam with ID {id} was not found.");

        examsRepo.Delete(exam);
        await examsRepo.SaveChangesAsync(ct);
    }

    public async Task PublishExamAsync(int id, CancellationToken ct = default)
    {
        var exam = await examsRepo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Exam with ID {id} was not found.");

        exam.Publish();
        examsRepo.Update(exam);
        await examsRepo.SaveChangesAsync(ct);
    }

    public async Task UnpublishExamAsync(int id, CancellationToken ct = default)
    {
        var exam = await examsRepo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Exam with ID {id} was not found.");

        exam.Unpublish();
        examsRepo.Update(exam);
        await examsRepo.SaveChangesAsync(ct);
    }

    // ══════════════════════════════════════════════════════════
    // PRIVATE MAPPERS
    // Kept private & in-class — no AutoMapper dependency needed
    // for a project of this size.
    // ══════════════════════════════════════════════════════════

    private static ExamResultPublicDto MapToPublicDto(ExamResult r) => new(
        RollNumber:      r.RollNumber,
        StudentName:     r.StudentName,
        MarksSecured:    r.MarksSecured,
        AllocatedClass:  r.AllocatedClass,
        CourseFees:      r.CourseFees,
        PaymentLastDate: r.PaymentLastDate
    );

    private static ExamResultAdminDto MapToAdminDto(ExamResult r) => new(
        Id:              r.Id,
        EntranceExamId:  r.EntranceExamId,
        RollNumber:      r.RollNumber,
        StudentName:     r.StudentName,
        MarksSecured:    r.MarksSecured,
        AllocatedClass:  r.AllocatedClass,
        CourseFees:      r.CourseFees,
        PaymentLastDate: r.PaymentLastDate,
        CreatedAt:       r.CreatedAt,
        UpdatedAt:       r.UpdatedAt
    );

    private static UpcomingExamDto MapToUpcomingDto(EntranceExam e) => new(
        Id:      e.Id,
        ExamDate:e.ExamDate,
        ExamTime:e.ExamTime,
        Venue:   e.Venue,
        ExamFee: e.ExamFee
    );

    private static ExamAdminDto MapToExamAdminDto(EntranceExam e) => new(
        Id:          e.Id,
        ExamDate:    e.ExamDate,
        ExamTime:    e.ExamTime,
        Venue:       e.Venue,
        ExamFee:     e.ExamFee,
        IsPublished: e.IsPublished,
        ResultCount: e.Results.Count,
        CreatedAt:   e.CreatedAt,
        UpdatedAt:   e.UpdatedAt
    );
}
