namespace ApplicationUsageMonitoring.API.DTOs;

public class ApplicationDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string ServerType { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}