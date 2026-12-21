using ApplicationUsageMonitoring.API.DTOs;
using ApplicationUsageMonitoring.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationUsageMonitoring.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsageController : ControllerBase
{
    private readonly IUsageService _usageService;

    public UsageController(IUsageService usageService)
    {
        _usageService = usageService;
    }

    [HttpGet("summary/{applicationId:int}")]
    public async Task<ActionResult<UsageSummaryDto>> GetUsageSummary(
        int applicationId)
    {
        if (applicationId <= 0)
        {
            return BadRequest("Application ID must be greater than zero.");
        }

        var summary = await _usageService
            .GetUsageSummaryAsync(applicationId);

        if (summary == null)
        {
            return NotFound(
                $"Application with ID {applicationId} was not found.");
        }

        return Ok(summary);
    }
}