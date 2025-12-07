using ConfigService.Api.Models;

namespace ConfigService.Api.Repositories;

public interface IApplicationRepository
{
    Task<Application?> GetByIdAsync(string id);
    Task<IEnumerable<Application>> GetAllAsync();
    Task<Application> CreateAsync(Application application);
    Task<bool> UpdateAsync(Application application);
    Task<bool> DeleteAsync(string id);
    Task<bool> ExistsAsync(string id);
    Task<bool> NameExistsAsync(string name, string? excludeId = null);
}
