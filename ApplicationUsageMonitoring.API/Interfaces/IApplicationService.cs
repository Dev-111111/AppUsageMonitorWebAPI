using ApplicationUsageMonitoring.API.DTOs;

namespace ApplicationUsageMonitoring.API.Interfaces;

public interface IApplicationService
{
    Task<List<ApplicationDto>> GetApplicationsAsync(
        CancellationToken cancellationToken);

    Task<ApplicationDto?> GetApplicationByIdAsync(
        int applicationId,
        CancellationToken cancellationToken);
}