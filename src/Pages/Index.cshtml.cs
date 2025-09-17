using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using WfmCompliance.Web.Services;
using WfmCompliance.Web.Models.ViewModels;

namespace WfmCompliance.Web.Pages;

/// <summary>
/// Landing page that displays the compliance snapshot for today.
/// </summary>
public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly ReportingService _reporting;

    /// <summary>Computed snapshot values for today.</summary>
    public ComplianceDashboardViewModel Snapshot { get; private set; } = new();

    /// <summary>Today in UTC converted to a <see cref="DateOnly"/> for display.</summary>
    public DateOnly Today { get; private set; } = DateOnly.FromDateTime(DateTime.UtcNow.Date);

    public IndexModel(ILogger<IndexModel> logger, ReportingService reporting)
    {
        _logger = logger;
        _reporting = reporting;
    }

    /// <summary>
    /// Handles GET requests and populates the dashboard snapshot.
    /// </summary>
    public async Task OnGet()
    {
        Snapshot = await _reporting.GetComplianceSnapshotAsync();
    }
}
