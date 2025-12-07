using Microsoft.AspNetCore.Mvc;
using ConfigService.Api.Models;
using ConfigService.Api.Models.DTOs;
using ConfigService.Api.Services;

namespace ConfigService.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ConfigurationsController : ControllerBase
{
    private readonly IConfigurationService _configurationService;
    private readonly ILogger<ConfigurationsController> _logger;

    public ConfigurationsController(
        IConfigurationService configurationService,
        ILogger<ConfigurationsController> logger)
    {
        _configurationService = configurationService;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ConfigurationResponse>>> GetById(string id)
    {
        try
        {
            var configuration = await _configurationService.GetByIdAsync(id);
            if (configuration == null)
            {
                return NotFound(ApiResponse<ConfigurationResponse>.ErrorResponse($"Configuration with ID '{id}' not found"));
            }

            return Ok(ApiResponse<ConfigurationResponse>.SuccessResponse(configuration));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving configuration with ID {Id}", id);
            return StatusCode(500, ApiResponse<ConfigurationResponse>.ErrorResponse("An error occurred while retrieving the configuration"));
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ConfigurationResponse>>> Create([FromBody] CreateConfigurationRequest request)
    {
        try
        {
            var configuration = await _configurationService.CreateAsync(request);
            return CreatedAtAction(
                nameof(GetById),
                new { id = configuration.Id },
                ApiResponse<ConfigurationResponse>.SuccessResponse(configuration, "Configuration created successfully"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation while creating configuration");
            return BadRequest(ApiResponse<ConfigurationResponse>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating configuration");
            return StatusCode(500, ApiResponse<ConfigurationResponse>.ErrorResponse("An error occurred while creating the configuration"));
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ConfigurationResponse>>> Update(string id, [FromBody] UpdateConfigurationRequest request)
    {
        try
        {
            var configuration = await _configurationService.UpdateAsync(id, request);
            if (configuration == null)
            {
                return NotFound(ApiResponse<ConfigurationResponse>.ErrorResponse($"Configuration with ID '{id}' not found"));
            }

            return Ok(ApiResponse<ConfigurationResponse>.SuccessResponse(configuration, "Configuration updated successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating configuration with ID {Id}", id);
            return StatusCode(500, ApiResponse<ConfigurationResponse>.ErrorResponse("An error occurred while updating the configuration"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(string id)
    {
        try
        {
            var deleted = await _configurationService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.ErrorResponse($"Configuration with ID '{id}' not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Configuration deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting configuration with ID {Id}", id);
            return StatusCode(500, ApiResponse<object>.ErrorResponse("An error occurred while deleting the configuration"));
        }
    }
}
