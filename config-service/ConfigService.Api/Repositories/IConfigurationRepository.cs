using ConfigService.Api.Models;

namespace ConfigService.Api.Repositories;

public interface IConfigurationRepository
{
    Task<Configuration?> GetByIdAsync(string id);
    Task<IEnumerable<Configuration>> GetByApplicationIdAsync(string applicationId);
    Task<IEnumerable<string>> GetConfigurationIdsByApplicationIdAsync(string applicationId);
    Task<Configuration> CreateAsync(Configuration configuration);
    Task<bool> UpdateAsync(Configuration configuration);
    Task<bool> DeleteAsync(string id);
    Task<bool> ExistsAsync(string id);
}
