using ConfigService.Api.Models;
using ConfigService.Api.Models.DTOs;
using ConfigService.Api.Repositories;

namespace ConfigService.Api.Services;

public class ConfigurationService : IConfigurationService
{
    private readonly IConfigurationRepository _configurationRepository;
    private readonly IApplicationRepository _applicationRepository;

    public ConfigurationService(
        IConfigurationRepository configurationRepository,
        IApplicationRepository applicationRepository)
    {
        _configurationRepository = configurationRepository;
        _applicationRepository = applicationRepository;
    }

    public async Task<ConfigurationResponse?> GetByIdAsync(string id)
    {
        var configuration = await _configurationRepository.GetByIdAsync(id);
        if (configuration == null)
            return null;

        return new ConfigurationResponse
        {
            Id = configuration.Id,
            ApplicationId = configuration.ApplicationId,
            Config = configuration.Config,
            CreatedAt = configuration.CreatedAt,
            UpdatedAt = configuration.UpdatedAt
        };
    }

    public async Task<ConfigurationResponse> CreateAsync(CreateConfigurationRequest request)
    {
        // Verify application exists
        if (!await _applicationRepository.ExistsAsync(request.ApplicationId))
        {
            throw new InvalidOperationException($"Application with ID '{request.ApplicationId}' does not exist");
        }

        var now = DateTimeOffset.UtcNow;
        var configuration = new Configuration
        {
            Id = Ulid.NewUlid().ToString(),
            ApplicationId = request.ApplicationId,
            Config = request.Config,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _configurationRepository.CreateAsync(configuration);

        return new ConfigurationResponse
        {
            Id = configuration.Id,
            ApplicationId = configuration.ApplicationId,
            Config = configuration.Config,
            CreatedAt = configuration.CreatedAt,
            UpdatedAt = configuration.UpdatedAt
        };
    }

    public async Task<ConfigurationResponse?> UpdateAsync(string id, UpdateConfigurationRequest request)
    {
        var configuration = await _configurationRepository.GetByIdAsync(id);
        if (configuration == null)
            return null;

        configuration.Config = request.Config;
        configuration.UpdatedAt = DateTimeOffset.UtcNow;

        await _configurationRepository.UpdateAsync(configuration);

        return new ConfigurationResponse
        {
            Id = configuration.Id,
            ApplicationId = configuration.ApplicationId,
            Config = configuration.Config,
            CreatedAt = configuration.CreatedAt,
            UpdatedAt = configuration.UpdatedAt
        };
    }

    public async Task<bool> DeleteAsync(string id)
    {
        return await _configurationRepository.DeleteAsync(id);
    }
}
