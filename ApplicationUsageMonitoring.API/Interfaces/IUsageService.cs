using ApplicationUsageMonitoring.API.DTOs;

namespace ApplicationUsageMonitoring.API.Interfaces;

public interface IUsageService
{
    Task<UsageSummaryDto?> GetUsageSummaryAsync(
        int applicationId,
        DateTime? fromDate,
        DateTime? toDate,
        CancellationToken cancellationToken);

    Task<PagedResultDto<UsageRecordDto>> GetUsageRecordsAsync(
        UsageFilterDto filter,
        CancellationToken cancellationToken);
}