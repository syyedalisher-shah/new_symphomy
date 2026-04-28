using Microsoft.EntityFrameworkCore;
using SymphonyLimited.Api.Core;

namespace SymphonyLimited.Api.Infrastructure
{
    public interface ISymphonyDbContext
    {
        DbSet<Course> Courses { get; init; }
        DbSet<EntranceExam> EntranceExams { get; init; }
        DbSet<ExamResult> ExamResults { get; init; }

        void Deconstruct(out DbSet<Course> Courses, out DbSet<EntranceExam> EntranceExams, out DbSet<ExamResult> ExamResults);
        bool Equals(DbContext? other);
        bool Equals(object? obj);
        bool Equals(SymphonyDbContext? other);
        int GetHashCode();
        string ToString();
    }
}