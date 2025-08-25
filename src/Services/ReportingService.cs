// src/Services/ReportingService.cs
using Microsoft.EntityFrameworkCore;
using WfmCompliance.Web.Data;
using WfmCompliance.Web.Models.ViewModels;

namespace WfmCompliance.Web.Services;

public class ReportingService(AppDbContext db)
{
    public async Task<ComplianceDashboardViewModel> GetComplianceSnapshotAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow.Date);

        var totalStores    = await db.Stores.CountAsync();
        var tasksDueToday  = await db.TaskSchedules.CountAsync(x => x.DueDate == today);
        var completedToday = await db.TaskCompletions.CountAsync(tc => tc.TaskSchedule.DueDate == today);
        var complianceRate = tasksDueToday == 0 ? 0
            : (int)Math.Round((double)completedToday / tasksDueToday * 100);

        return new ComplianceDashboardViewModel
        {
            TotalStores = totalStores,
            TasksDueToday = tasksDueToday,
            TasksCompletedToday = completedToday,
            ComplianceRateToday = complianceRate
        };
    }
}
