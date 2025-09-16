using Microsoft.EntityFrameworkCore;
using WfmCompliance.Web.Domain;

namespace WfmCompliance.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<TaskType> TaskTypes => Set<TaskType>();
    public DbSet<TaskSchedule> TaskSchedules => Set<TaskSchedule>();
    public DbSet<TaskCompletion> TaskCompletions => Set<TaskCompletion>();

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
