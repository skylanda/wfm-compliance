using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using WfmCompliance.Web.Services;
using WfmCompliance.Web.Models.ViewModels;

namespace WfmCompliance.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly ReportingService _reporting;

    public ComplianceDashboardViewModel Snapshot { get; private set; } = new();
    public DateOnly Today { get; private set; } = DateOnly.FromDateTime(DateTime.UtcNow.Date);

    public IndexModel(ILogger<IndexModel> logger, ReportingService reporting)
    {
        _logger = logger;
        _reporting = reporting;
    }

    public async Task OnGet()
    {
        Snapshot = await _reporting.GetComplianceSnapshotAsync();
    }
}
