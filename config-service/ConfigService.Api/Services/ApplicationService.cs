using ConfigService.Api.Models;
using ConfigService.Api.Models.DTOs;
using ConfigService.Api.Repositories;

namespace ConfigService.Api.Services;

public class ApplicationService : IApplicationService
{
    private readonly IApplicationRepository _applicationRepository;
    private readonly IConfigurationRepository _configurationRepository;

    public ApplicationService(
        IApplicationRepository applicationRepository,
        IConfigurationRepository configurationRepository)
    {
        _applicationRepository = applicationRepository;
        _configurationRepository = configurationRepository;
    }

    public async Task<ApplicationResponse?> GetByIdAsync(string id)
    {
        var application = await _applicationRepository.GetByIdAsync(id);
        if (application == null)
            return null;

        var configurationIds = await _configurationRepository.GetConfigurationIdsByApplicationIdAsync(id);

        return new ApplicationResponse
        {
            Id = application.Id,
            Name = application.Name,
            Comments = application.Comments,
            CreatedAt = application.CreatedAt,
            UpdatedAt = application.UpdatedAt,
            ConfigurationIds = configurationIds.ToList()
        };
    }

    public async Task<IEnumerable<ApplicationResponse>> GetAllAsync()
    {
        var applications = await _applicationRepository.GetAllAsync();
        var responses = new List<ApplicationResponse>();

        foreach (var application in applications)
        {
            var configurationIds = await _configurationRepository.GetConfigurationIdsByApplicationIdAsync(application.Id);
            responses.Add(new ApplicationResponse
            {
                Id = application.Id,
                Name = application.Name,
                Comments = application.Comments,
                CreatedAt = application.CreatedAt,
                UpdatedAt = application.UpdatedAt,
                ConfigurationIds = configurationIds.ToList()
            });
        }

        return responses;
    }

    public async Task<ApplicationResponse> CreateAsync(CreateApplicationRequest request)
    {
        // Check if name already exists
        if (await _applicationRepository.NameExistsAsync(request.Name))
        {
            throw new InvalidOperationException($"An application with the name '{request.Name}' already exists");
        }

        var now = DateTimeOffset.UtcNow;
        var application = new Application
        {
            Id = Ulid.NewUlid().ToString(),
            Name = request.Name,
            Comments = request.Comments,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _applicationRepository.CreateAsync(application);

        return new ApplicationResponse
        {
            Id = application.Id,
            Name = application.Name,
            Comments = application.Comments,
            CreatedAt = application.CreatedAt,
            UpdatedAt = application.UpdatedAt,
            ConfigurationIds = new List<string>()
        };
    }

    public async Task<ApplicationResponse?> UpdateAsync(string id, UpdateApplicationRequest request)
    {
        var application = await _applicationRepository.GetByIdAsync(id);
        if (application == null)
            return null;

        // Check if new name conflicts with another application
        if (await _applicationRepository.NameExistsAsync(request.Name, id))
        {
            throw new InvalidOperationException($"An application with the name '{request.Name}' already exists");
        }

        application.Name = request.Name;
        application.Comments = request.Comments;
        application.UpdatedAt = DateTimeOffset.UtcNow;

        await _applicationRepository.UpdateAsync(application);

        var configurationIds = await _configurationRepository.GetConfigurationIdsByApplicationIdAsync(id);

        return new ApplicationResponse
        {
            Id = application.Id,
            Name = application.Name,
            Comments = application.Comments,
            CreatedAt = application.CreatedAt,
            UpdatedAt = application.UpdatedAt,
            ConfigurationIds = configurationIds.ToList()
        };
    }

    public async Task<bool> DeleteAsync(string id)
    {
        return await _applicationRepository.DeleteAsync(id);
    }
}
