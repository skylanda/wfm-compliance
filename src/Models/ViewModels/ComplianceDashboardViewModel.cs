// src/Models/ViewModels/ComplianceDashboardViewModel.cs
namespace WfmCompliance.Web.Models.ViewModels;

public class ComplianceDashboardViewModel
{
    public int TotalStores { get; set; }
    public int TasksDueToday { get; set; }
    public int TasksCompletedToday { get; set; }
    public int ComplianceRateToday { get; set; }
}