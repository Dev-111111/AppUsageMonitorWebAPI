using ApplicationUsageMonitoring.API.Data;
using ApplicationUsageMonitoring.API.DTOs;
using ApplicationUsageMonitoring.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApplicationUsageMonitoring.API.Services;

public class ApplicationService : IApplicationService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ApplicationService> _logger;

    public ApplicationService(
        ApplicationDbContext context,
        ILogger<ApplicationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<ApplicationDto>> GetApplicationsAsync(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving monitored applications");

        return await _context.Applications
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new ApplicationDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ServerType = x.ServerType,
                IsActive = x.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ApplicationDto?> GetApplicationByIdAsync(
        int applicationId,
        CancellationToken cancellationToken)
    {
        return await _context.Applications
            .AsNoTracking()
            .Where(x => x.Id == applicationId)
            .Select(x => new ApplicationDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ServerType = x.ServerType,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}