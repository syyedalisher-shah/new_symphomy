// =============================================================
// Symphony.Domain — Interfaces/IExamsRepository.cs
// Layer   : Domain
// Purpose : Repository contract for EntranceExam persistence.
// =============================================================

using Microsoft.EntityFrameworkCore;
using SymphonyLimited.Api.Core;

namespace SymphonyLimited.Api.Infrastructure;

public interface IExamsRepository
{
    /// <summary>
    /// Returns the next upcoming published exam (ExamDate >= today).
    /// Used by the public portal to show "Upcoming Exam" info.
    /// Returns null when no published future exam exists.
    /// </summary>
    Task<EntranceExam?> GetNextUpcomingAsync(CancellationToken ct = default);

    Task<EntranceExam?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<EntranceExam>> GetAllAsync(CancellationToken ct = default);

    Task AddAsync(EntranceExam exam, CancellationToken ct = default);

    void Update(EntranceExam exam);

    void Delete(EntranceExam exam);

    Task SaveChangesAsync(CancellationToken ct = default);
}
