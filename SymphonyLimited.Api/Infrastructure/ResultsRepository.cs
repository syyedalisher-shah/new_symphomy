using Microsoft.EntityFrameworkCore;
using SymphonyLimited.Api.Core;

namespace SymphonyLimited.Api.Infrastructure;

public sealed class ResultsRepository(SymphonyDbContext db) : IResultsRepository
{
    public async Task<ExamResult?> GetByRollNumberAsync(
        string rollNumber, CancellationToken ct = default)
    {
        return await db.ExamResults
            .Include(r => r.EntranceExam)
            .FirstOrDefaultAsync(
                r => r.RollNumber == rollNumber.ToUpperInvariant(), ct);
    }

    public async Task<IReadOnlyList<ExamResult>> GetByExamIdAsync(
        int examId, CancellationToken ct = default)
    {
        return await db.ExamResults
            .Where(r => r.EntranceExamId == examId)
            .OrderBy(r => r.RollNumber)
            .ToListAsync(ct);
    }

    public async Task<ExamResult?> GetByIdAsync(
        int id, CancellationToken ct = default)
    {
        return await db.ExamResults
            .Include(r => r.EntranceExam)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<bool> RollNumberExistsAsync(
        string rollNumber, CancellationToken ct = default)
    {
        return await db.ExamResults
            .AnyAsync(r => r.RollNumber == rollNumber.ToUpperInvariant(), ct);
    }

    public async Task AddAsync(ExamResult result, CancellationToken ct = default)
        => await db.ExamResults.AddAsync(result, ct);

    public void Update(ExamResult result)
        => db.ExamResults.Update(result);

    public void Delete(ExamResult result)
        => db.ExamResults.Remove(result);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}


public sealed class ExamsRepository(SymphonyDbContext db) : IExamsRepository
{
    public async Task<EntranceExam?> GetNextUpcomingAsync(CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return await db.EntranceExams
            .Where(e => e.IsPublished && e.ExamDate >= today)
            .OrderBy(e => e.ExamDate)
            .ThenBy(e => e.ExamTime)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<EntranceExam?> GetByIdAsync(int id, CancellationToken ct = default)
        => await db.EntranceExams
               .Include(e => e.Results)
               .FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<EntranceExam>> GetAllAsync(CancellationToken ct = default)
        => await db.EntranceExams
               .Include(e => e.Results)
               .OrderByDescending(e => e.ExamDate)
               .ToListAsync(ct);

    public async Task AddAsync(EntranceExam exam, CancellationToken ct = default)
        => await db.EntranceExams.AddAsync(exam, ct);

    public void Update(EntranceExam exam)
        => db.EntranceExams.Update(exam);

    public void Delete(EntranceExam exam)
        => db.EntranceExams.Remove(exam);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}
