using ConfigService.Api.Models.DTOs;

namespace ConfigService.Api.Services;

public interface IConfigurationService
{
    Task<ConfigurationResponse?> GetByIdAsync(string id);
    Task<ConfigurationResponse> CreateAsync(CreateConfigurationRequest request);
    Task<ConfigurationResponse?> UpdateAsync(string id, UpdateConfigurationRequest request);
    Task<bool> DeleteAsync(string id);
}
