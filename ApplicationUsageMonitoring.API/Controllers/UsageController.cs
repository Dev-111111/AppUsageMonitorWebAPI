using ApplicationUsageMonitoring.API.DTOs;
using ApplicationUsageMonitoring.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationUsageMonitoring.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsageController : ControllerBase
{
    private readonly IUsageService _usageService;
    private readonly ILogger<UsageController> _logger;

    public UsageController(
        IUsageService usageService,
        ILogger<UsageController> logger)
    {
        _usageService = usageService;
        _logger = logger;
    }

    [HttpGet("summary/{applicationId:int}")]
    public async Task<ActionResult<UsageSummaryDto>> GetUsageSummary(
        [FromRoute] int applicationId,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        CancellationToken cancellationToken)
        {
            var request = new UsageSummaryRequestDto
            {
                ApplicationId = applicationId,
                FromDate = fromDate,
                ToDate = toDate
            };

            if (!TryValidateModel(request))
            {
                return ValidationProblem(ModelState);
            }

            _logger.LogInformation(
                "Fetching usage summary for ApplicationId: {ApplicationId}",
                applicationId);

            var summary = await _usageService.GetUsageSummaryAsync(
                applicationId,
                fromDate,
                toDate,
                cancellationToken);

            if (summary == null)
            {
                return NotFound(
                    $"Application with ID {applicationId} was not found.");
            }

            return Ok(summary);
        }

        [HttpGet]
    public async Task<ActionResult<PagedResultDto<UsageRecordDto>>>
        GetUsageRecords(
            [FromQuery] UsageFilterDto filter,
            CancellationToken cancellationToken)
        {
            var result = await _usageService.GetUsageRecordsAsync(
                filter,
                cancellationToken);

            return Ok(result);
        }
}