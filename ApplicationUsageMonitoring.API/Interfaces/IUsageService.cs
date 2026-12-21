using ApplicationUsageMonitoring.API.DTOs;

namespace ApplicationUsageMonitoring.API.Interfaces;

public interface IUsageService
{
    Task<UsageSummaryDto?> GetUsageSummaryAsync(
        int applicationId);
}