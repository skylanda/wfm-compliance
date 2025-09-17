namespace WfmCompliance.Web.Models.ViewModels;

/// <summary>
/// Row used to display store performance within a date range.
/// </summary>
public record StoreLeaderboardRow(
    /// <summary>Store identifier.</summary>
    int StoreId,
    /// <summary>Store display name.</summary>
    string Store,
    /// <summary>Region of the store.</summary>
    string Region,
    /// <summary>Total tasks due in the window.</summary>
    int Due,
    /// <summary>Total tasks completed in the window.</summary>
    int Completed,
    /// <summary>Tasks missed (Due - Completed, not below 0).</summary>
    int Missed,
    /// <summary>Completion percentage (0–100).</summary>
    int CompliancePercent
);
