using ApplicationUsageMonitoring.API.DTOs;
using ApplicationUsageMonitoring.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationUsageMonitoring.API.Controllers;

[ApiController]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;

    public ApplicationsController(
        IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ApplicationDto>>> GetApplications(
        CancellationToken cancellationToken)
    {
        var applications = await _applicationService
            .GetApplicationsAsync(cancellationToken);

        return Ok(applications);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApplicationDto>> GetApplicationById(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("Application ID must be greater than zero.");
        }

        var application = await _applicationService
            .GetApplicationByIdAsync(id, cancellationToken);

        if (application == null)
        {
            return NotFound();
        }

        return Ok(application);
    }
}