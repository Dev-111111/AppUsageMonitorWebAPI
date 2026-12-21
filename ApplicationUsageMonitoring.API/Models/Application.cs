namespace ApplicationUsageMonitoring.API.Models;

public class Application
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string ServerType { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<ApplicationUsage> ApplicationUsages
        { get; set; } = new List<ApplicationUsage>();
}