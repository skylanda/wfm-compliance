// src/Models/ViewModels/ComplianceDashboardViewModel.cs
namespace WfmCompliance.Web.Models.ViewModels;

/// <summary>
/// Data shown on the dashboard/landing page summarizing today's compliance status.
/// </summary>
public class ComplianceDashboardViewModel
{
    /// <summary>Total number of stores in the system.</summary>
    public int TotalStores { get; set; }

    /// <summary>Number of scheduled tasks due today.</summary>
    public int TasksDueToday { get; set; }

    /// <summary>Number of tasks completed today.</summary>
    public int TasksCompletedToday { get; set; }

    /// <summary>Percentage of tasks completed today (0–100).</summary>
    public int ComplianceRateToday { get; set; }
}