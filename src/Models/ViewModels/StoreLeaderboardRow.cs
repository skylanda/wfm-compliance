namespace WfmCompliance.Web.Models.ViewModels;

public record StoreLeaderboardRow(
    int StoreId,
    string Store,
    string Region,
    int Due,
    int Completed,
    int Missed,
    int CompliancePercent
);
