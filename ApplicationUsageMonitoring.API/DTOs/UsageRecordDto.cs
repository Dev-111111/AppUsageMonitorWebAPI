namespace ApplicationUsageMonitoring.API.DTOs;

public class UsageRecordDto
{
    public long Id { get; set; }

    public int ApplicationId { get; set; }

    public string? UserId { get; set; }

    public DateTime AccessTime { get; set; }

    public string RequestPath { get; set; } = string.Empty;

    public string HttpMethod { get; set; } = string.Empty;

    public int StatusCode { get; set; }
}