using ApplicationUsageMonitoring.API.Data;
using ApplicationUsageMonitoring.API.DTOs;
using ApplicationUsageMonitoring.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApplicationUsageMonitoring.API.Services;

public class UsageService : IUsageService
{
    private readonly ApplicationDbContext _context;

    public UsageService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UsageSummaryDto?> GetUsageSummaryAsync(
        int applicationId)
    {
        var application = await _context.Applications
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == applicationId);

        if (application == null)
        {
            return null;
        }

        var usageQuery = _context.ApplicationUsages
            .AsNoTracking()
            .Where(x => x.ApplicationId == applicationId);

        var totalRequests = await usageQuery.CountAsync();

        var uniqueUsers = await usageQuery
            .Where(x => x.UserId != null && x.UserId != "")
            .Select(x => x.UserId)
            .Distinct()
            .CountAsync();

        return new UsageSummaryDto
        {
            ApplicationId = application.Id,
            ApplicationName = application.Name,
            TotalRequests = totalRequests,
            UniqueUsers = uniqueUsers
        };
    }
}
