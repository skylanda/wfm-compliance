using Microsoft.EntityFrameworkCore;
using WfmCompliance.Web.Domain;

namespace WfmCompliance.Web.Data;

/// <summary>
/// Application Entity Framework Core context.
/// Configures tables for stores, employees, task types, schedules, and completions.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>Retail locations in the organization.</summary>
    public DbSet<Store> Stores => Set<Store>();

    /// <summary>Employees who work at specific stores.</summary>
    public DbSet<Employee> Employees => Set<Employee>();

    /// <summary>Reusable task definitions (e.g., Opening checks, H&S inspection).</summary>
    public DbSet<TaskType> TaskTypes => Set<TaskType>();

    /// <summary>Scheduled tasks for a store on a specific date/time.</summary>
    public DbSet<TaskSchedule> TaskSchedules => Set<TaskSchedule>();

    /// <summary>Recorded completions for scheduled tasks.</summary>
    public DbSet<TaskCompletion> TaskCompletions => Set<TaskCompletion>();

    /// <summary>
    /// Configure indexes and relationships.
    /// - Index on <see cref="TaskSchedule"/> by (StoreId, DueDate) for dashboard queries
    /// - Index on <see cref="TaskType"/> Name for filtering
    /// - One-to-one between <see cref="TaskSchedule"/> and <see cref="TaskCompletion"/>
    /// </summary>
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<TaskSchedule>().HasIndex(x => new { x.StoreId, x.DueDate });
        b.Entity<TaskType>().HasIndex(x => x.Name);
        b.Entity<TaskSchedule>()
            .HasOne(s => s.Completion)
            .WithOne(c => c.TaskSchedule!)
            .HasForeignKey<TaskCompletion>(c => c.TaskScheduleId);
    }
}
