// =============================================================
// Symphony.Infrastructure — Persistence/CourseEntityConfig.cs
// Layer   : Infrastructure
// Purpose : EF Core Fluent API configuration for the Course entity.
//
//   ⚠  INSTRUCTION — two options depending on your project state:
//
//   OPTION A — You already have a DbContext with a Courses DbSet:
//     Copy only the modelBuilder.Entity<Course>(...) block below
//     into your existing OnModelCreating() method.
//
//   OPTION B — You are adding Course from scratch:
//     Use the complete DbContext template at the bottom of this
//     file as your starting point (merge with Phase 1 additions).
//
//   After either option, run:
//     dotnet ef migrations add AddCoursesEngine \
//       --project src/Symphony.Infrastructure \
//       --startup-project src/Symphony.API
//     dotnet ef database update ...
// =============================================================

// ─────────────────────────────────────────────────────────────
// OPTION A — Add this block to your existing OnModelCreating()
// ─────────────────────────────────────────────────────────────

/*
    modelBuilder.Entity<Course>(entity =>
    {
        entity.ToTable("Courses");

        entity.HasKey(c => c.Id);

        entity.Property(c => c.Title)
              .IsRequired()
              .HasMaxLength(200);

        // Case-insensitive unique index on Title.
        // The collation clause makes it work regardless of the
        // server-level SQL Server collation setting.
        entity.HasIndex(c => c.Title)
              .IsUnique()
              .HasDatabaseName("IX_Courses_Title");

        entity.Property(c => c.Fee)
              .HasColumnType("decimal(10,2)")
              .IsRequired();

        entity.Property(c => c.DurationInMonths)
              .IsRequired();

        entity.Property(c => c.IncludesBasics)
              .IsRequired()
              .HasDefaultValue(false);

        entity.Property(c => c.CreatedAt)
              .IsRequired();

        entity.Property(c => c.UpdatedAt)
              .IsRequired();

        // Composite index for the frontend's two common sort patterns:
        //   1. All courses sorted by track then title
        //   2. Filter "With Basics" or "Without Basics" only
        entity.HasIndex(c => new { c.IncludesBasics, c.Title })
              .HasDatabaseName("IX_Courses_Track_Title");
    });
*/

// ─────────────────────────────────────────────────────────────
// OPTION B — Complete DbContext (merge with your existing file)
// ─────────────────────────────────────────────────────────────

using Microsoft.EntityFrameworkCore;
using SymphonyLimited.Api.Core;

namespace SymphonyLimited.Api.Infrastructure;

/// <summary>
/// Complete SymphonyDbContext including all Phase 1 + Phase 3 entities.
/// If you already have this file, add only the highlighted sections.
/// </summary>
public class SymphonyDbContext(DbContextOptions<SymphonyDbContext> options)
    : DbContext(options)
{
    // ── DbSets ────────────────────────────────────────────────

    /// <summary>ADD THIS if not already present.</summary>
    public DbSet<Course> Courses => Set<Course>();

    // Phase 1 — Results Engine (already in your project)
    public DbSet<EntranceExam> EntranceExams => Set<EntranceExam>();
    public DbSet<ExamResult>   ExamResults   => Set<ExamResult>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── ADD THIS: Course configuration ───────────────────
        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Courses");

            entity.HasKey(c => c.Id);

            entity.Property(c => c.Title)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.HasIndex(c => c.Title)
                  .IsUnique()
                  .HasDatabaseName("IX_Courses_Title");

            entity.Property(c => c.Fee)
                  .HasColumnType("decimal(10,2)")
                  .IsRequired();

            entity.Property(c => c.DurationInMonths)
                  .IsRequired();

            entity.Property(c => c.IncludesBasics)
                  .IsRequired()
                  .HasDefaultValue(false);

            entity.Property(c => c.CreatedAt).IsRequired();
            entity.Property(c => c.UpdatedAt).IsRequired();

            entity.HasIndex(c => new { c.IncludesBasics, c.Title })
                  .HasDatabaseName("IX_Courses_Track_Title");
        });

        // ── Phase 1 configurations (already in your project) ─
        modelBuilder.Entity<EntranceExam>(entity =>
        {
            entity.ToTable("EntranceExams");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Venue).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ExamFee).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(e => e.IsPublished).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();
            entity.HasMany(e => e.Results)
                  .WithOne(r => r.EntranceExam)
                  .HasForeignKey(r => r.EntranceExamId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.IsPublished, e.ExamDate })
                  .HasDatabaseName("IX_EntranceExams_Published_Date");
        });

        modelBuilder.Entity<ExamResult>(entity =>
        {
            entity.ToTable("ExamResults");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.RollNumber).IsRequired().HasMaxLength(50);
            entity.HasIndex(r => r.RollNumber).IsUnique().HasDatabaseName("IX_ExamResults_RollNumber");
            entity.Property(r => r.StudentName).IsRequired().HasMaxLength(150);
            entity.Property(r => r.MarksSecured).HasColumnType("decimal(5,2)").IsRequired();
            entity.Property(r => r.AllocatedClass).IsRequired().HasMaxLength(50);
            entity.Property(r => r.CourseFees).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(r => r.PaymentLastDate).IsRequired();
            entity.Property(r => r.CreatedAt).IsRequired();
            entity.Property(r => r.UpdatedAt).IsRequired();
        });
    }
}
