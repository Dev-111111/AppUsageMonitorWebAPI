namespace ApplicationUsageMonitoring.API.Models;

public class ApplicationUsage
{
    public long Id { get; set; }

    public int ApplicationId { get; set; }

    public string? UserId { get; set; }

    public string? SystemIdentifier { get; set; }

    public DateTime AccessTime { get; set; }

    public string RequestPath { get; set; } = string.Empty;

    public string HttpMethod { get; set; } = string.Empty;

    public int StatusCode { get; set; }

    public string SourceRecordId { get; set; } = string.Empty;

    public Application Application { get; set; } = null!;
}