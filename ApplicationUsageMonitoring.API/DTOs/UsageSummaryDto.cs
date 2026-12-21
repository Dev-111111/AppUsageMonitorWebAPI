namespace ApplicationUsageMonitoring.API.DTOs;

public class UsageSummaryDto
{
    public int ApplicationId { get; set; }

    public string ApplicationName { get; set; } = string.Empty;

    public int TotalRequests { get; set; }

    public int UniqueUsers { get; set; }
}