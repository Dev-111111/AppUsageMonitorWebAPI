using ApplicationUsageMonitoring.API.Data;
using ApplicationUsageMonitoring.API.DTOs;
using ApplicationUsageMonitoring.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApplicationUsageMonitoring.API.Services;

public class UsageService : IUsageService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UsageService> _logger;

    public UsageService(
        ApplicationDbContext context,
        ILogger<UsageService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<UsageSummaryDto?> GetUsageSummaryAsync(
        int applicationId,
        DateTime? fromDate,
        DateTime? toDate,
        CancellationToken cancellationToken)
    {
        var application = await _context.Applications
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == applicationId,
                cancellationToken);

        if (application == null)
        {
            _logger.LogWarning(
                "Application not found. ApplicationId: {ApplicationId}",
                applicationId);

            return null;
        }

        var usageQuery = _context.ApplicationUsages
            .AsNoTracking()
            .Where(x => x.ApplicationId == applicationId);

        if (fromDate.HasValue)
        {
            var startDate = fromDate.Value.Date;

            usageQuery = usageQuery.Where(
                x => x.AccessTime >= startDate);
        }

        if (toDate.HasValue)
        {
            var endDateExclusive = toDate.Value.Date.AddDays(1);

            usageQuery = usageQuery.Where(
                x => x.AccessTime < endDateExclusive);
        }

        var totalRequests = await usageQuery.CountAsync(
            cancellationToken);

        var uniqueUsers = await usageQuery
            .Where(x => x.UserId != null && x.UserId != "")
            .Select(x => x.UserId)
            .Distinct()
            .CountAsync(cancellationToken);

        _logger.LogInformation(
            "Usage summary retrieved. ApplicationId: {ApplicationId}, TotalRequests: {TotalRequests}, UniqueUsers: {UniqueUsers}",
            applicationId,
            totalRequests,
            uniqueUsers);

        return new UsageSummaryDto
        {
            ApplicationId = application.Id,
            ApplicationName = application.Name,
            TotalRequests = totalRequests,
            UniqueUsers = uniqueUsers
        };
    }

    public async Task<PagedResultDto<UsageRecordDto>> GetUsageRecordsAsync(
        UsageFilterDto filter,
        CancellationToken cancellationToken)
    {
        var query = _context.ApplicationUsages
            .AsNoTracking()
            .AsQueryable();

        // Filter by application
        if (filter.ApplicationId.HasValue)
        {
            query = query.Where(
                x => x.ApplicationId == filter.ApplicationId.Value);
        }

        // Filter by user
        if (!string.IsNullOrWhiteSpace(filter.UserId))
        {
            query = query.Where(
                x => x.UserId == filter.UserId);
        }

        // Filter by start date
        if (filter.FromDate.HasValue)
        {
            var startDate = filter.FromDate.Value.Date;

            query = query.Where(
                x => x.AccessTime >= startDate);
        }

        // Filter by end date
        if (filter.ToDate.HasValue)
        {
            var endDateExclusive =
                filter.ToDate.Value.Date.AddDays(1);

            query = query.Where(
                x => x.AccessTime < endDateExclusive);
        }

        // Count records before pagination
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        query = filter.SortDirection.Equals(
            "asc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderBy(x => x.AccessTime).ThenBy(x => x.Id)
            : query.OrderByDescending(x => x.AccessTime)
                .ThenByDescending(x => x.Id);

        // Apply pagination
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new UsageRecordDto
            {
                Id = x.Id,
                ApplicationId = x.ApplicationId,
                UserId = x.UserId,
                AccessTime = x.AccessTime,
                RequestPath = x.RequestPath,
                HttpMethod = x.HttpMethod,
                StatusCode = x.StatusCode
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<UsageRecordDto>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(
                (double)totalCount / filter.PageSize)
        };
    }
}