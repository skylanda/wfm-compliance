using Microsoft.EntityFrameworkCore;
using WfmCompliance.Web.Data;
using WfmCompliance.Web.Models.ViewModels;

namespace WfmCompliance.Web.Services;

/// <summary>
/// Read-only reporting queries for compliance snapshots, task lists, and leaderboards.
/// </summary>
public class ReportingService
{
    private readonly AppDbContext db;
    public ReportingService(AppDbContext db) => this.db = db;

    /// <summary>
    /// Computes a simple dashboard snapshot for today: total stores, tasks due/completed, and compliance rate.
    /// </summary>
    public async Task<ComplianceDashboardViewModel> GetComplianceSnapshotAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow.Date);

        var totalStores    = await db.Stores.CountAsync();
        var tasksDueToday  = await db.TaskSchedules.CountAsync(ts => ts.DueDate == today);
        var completedToday = await db.TaskCompletions.CountAsync(c => c.TaskSchedule.DueDate == today);
        var rate           = tasksDueToday == 0 ? 0 : (int)Math.Round(100.0 * completedToday / tasksDueToday);

        return new ComplianceDashboardViewModel
        {
            TotalStores         = totalStores,
            TasksDueToday       = tasksDueToday,
            TasksCompletedToday = completedToday,
            ComplianceRateToday = rate
        };
    }

// --- Tasks due list (used by /Tasks) ---
public record TaskDueRow(int TaskScheduleId, string Store, string Task, TimeOnly DueBy, bool IsCompleted);

/// <summary>
/// Returns tasks due on a given date, optionally filtered by store or task type.
/// Includes store and task names via eager loading, and flags completion via an existence check.
/// </summary>
public async Task<List<TaskDueRow>> GetTasksDueAsync(DateOnly date, int? storeId = null, int? taskTypeId = null)
{
    var q = db.TaskSchedules
        .AsNoTracking()
        .Include(ts => ts.Store)
        .Include(ts => ts.TaskType)
        .Where(ts => ts.DueDate == date);

    if (storeId.HasValue)    q = q.Where(ts => ts.StoreId == storeId.Value);
    if (taskTypeId.HasValue) q = q.Where(ts => ts.TaskTypeId == taskTypeId.Value);

    return await q
        .Select(ts => new TaskDueRow(
            ts.TaskScheduleId,
            ts.Store.Name,
            ts.TaskType.Name,
            ts.DueByTime,
            db.TaskCompletions.Any(c => c.TaskScheduleId == ts.TaskScheduleId)
        ))
        .OrderBy(r => r.Store).ThenBy(r => r.Task)
        .ToListAsync();
}

    /// <summary>
    /// Computes a store leaderboard between two dates (inclusive) ordered by compliance percentage.
    /// </summary>
    public async Task<List<StoreLeaderboardRow>> GetStoreLeaderboardAsync(DateOnly from, DateOnly to)
    {
        var dueByStore = await db.TaskSchedules
            .Where(ts => ts.DueDate >= from && ts.DueDate <= to)
            .GroupBy(ts => ts.StoreId)
            .Select(g => new { StoreId = g.Key, Due = g.Count() })
            .ToListAsync();

        var completedByStore = await db.TaskCompletions
            .Where(tc => tc.TaskSchedule.DueDate >= from && tc.TaskSchedule.DueDate <= to)
            .GroupBy(tc => tc.TaskSchedule.StoreId)
            .Select(g => new { StoreId = g.Key, Completed = g.Count() })
            .ToListAsync();

        var stores = await db.Stores
            .Select(s => new { s.StoreId, s.Name, s.Region })
            .ToListAsync();

        var rows = stores.Select(s =>
        {
            var due       = dueByStore.FirstOrDefault(x => x.StoreId == s.StoreId)?.Due ?? 0;
            var completed = completedByStore.FirstOrDefault(x => x.StoreId == s.StoreId)?.Completed ?? 0;
            var missed    = Math.Max(due - completed, 0);
            var pct       = due == 0 ? 100 : (int)Math.Round(100.0 * completed / due);
            return new StoreLeaderboardRow(s.StoreId, s.Name, s.Region, due, completed, missed, pct);
        })
        .OrderByDescending(r => r.CompliancePercent)
        .ThenBy(r => r.Store)
        .ToList();

        return rows;
    }
}
