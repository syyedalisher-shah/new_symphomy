namespace SymphonyLimited.Api.Core;

public interface IResultsRepository
{
    // — Public portal queries ─────────────────────────────────

    Task<ExamResult?> GetByRollNumberAsync(
        string rollNumber,
        CancellationToken ct = default);

    // — Admin queries ─────────────────────────────────────────

    Task<IReadOnlyList<ExamResult>> GetByExamIdAsync(
        int examId,
        CancellationToken ct = default);

    Task<ExamResult?> GetByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<bool> RollNumberExistsAsync(
        string rollNumber,
        CancellationToken ct = default);

    // — Write operations ──────────────────────────────────────

    Task AddAsync(ExamResult result, CancellationToken ct = default);

    void Update(ExamResult result);

    void Delete(ExamResult result);

    Task SaveChangesAsync(CancellationToken ct = default);
}
