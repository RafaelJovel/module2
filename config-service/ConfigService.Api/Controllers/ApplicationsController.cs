using Microsoft.AspNetCore.Mvc;
using ConfigService.Api.Models;
using ConfigService.Api.Models.DTOs;
using ConfigService.Api.Services;

namespace ConfigService.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;
    private readonly ILogger<ApplicationsController> _logger;

    public ApplicationsController(
        IApplicationService applicationService,
        ILogger<ApplicationsController> logger)
    {
        _applicationService = applicationService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ApplicationResponse>>>> GetAll()
    {
        try
        {
            var applications = await _applicationService.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<ApplicationResponse>>.SuccessResponse(applications));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all applications");
            return StatusCode(500, ApiResponse<IEnumerable<ApplicationResponse>>.ErrorResponse("An error occurred while retrieving applications"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ApplicationResponse>>> GetById(string id)
    {
        try
        {
            var application = await _applicationService.GetByIdAsync(id);
            if (application == null)
            {
                return NotFound(ApiResponse<ApplicationResponse>.ErrorResponse($"Application with ID '{id}' not found"));
            }

            return Ok(ApiResponse<ApplicationResponse>.SuccessResponse(application));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving application with ID {Id}", id);
            return StatusCode(500, ApiResponse<ApplicationResponse>.ErrorResponse("An error occurred while retrieving the application"));
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ApplicationResponse>>> Create([FromBody] CreateApplicationRequest request)
    {
        try
        {
            var application = await _applicationService.CreateAsync(request);
            return CreatedAtAction(
                nameof(GetById),
                new { id = application.Id },
                ApiResponse<ApplicationResponse>.SuccessResponse(application, "Application created successfully"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation while creating application");
            return BadRequest(ApiResponse<ApplicationResponse>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating application");
            return StatusCode(500, ApiResponse<ApplicationResponse>.ErrorResponse("An error occurred while creating the application"));
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ApplicationResponse>>> Update(string id, [FromBody] UpdateApplicationRequest request)
    {
        try
        {
            var application = await _applicationService.UpdateAsync(id, request);
            if (application == null)
            {
                return NotFound(ApiResponse<ApplicationResponse>.ErrorResponse($"Application with ID '{id}' not found"));
            }

            return Ok(ApiResponse<ApplicationResponse>.SuccessResponse(application, "Application updated successfully"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation while updating application {Id}", id);
            return BadRequest(ApiResponse<ApplicationResponse>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating application with ID {Id}", id);
            return StatusCode(500, ApiResponse<ApplicationResponse>.ErrorResponse("An error occurred while updating the application"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(string id)
    {
        try
        {
            var deleted = await _applicationService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.ErrorResponse($"Application with ID '{id}' not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Application deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting application with ID {Id}", id);
            return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred while deleting the application"));
        }
    }
}
