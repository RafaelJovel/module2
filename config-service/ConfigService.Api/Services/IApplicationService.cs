using ConfigService.Api.Models.DTOs;

namespace ConfigService.Api.Services;

public interface IApplicationService
{
    Task<ApplicationResponse?> GetByIdAsync(string id);
    Task<IEnumerable<ApplicationResponse>> GetAllAsync();
    Task<ApplicationResponse> CreateAsync(CreateApplicationRequest request);
    Task<ApplicationResponse?> UpdateAsync(string id, UpdateApplicationRequest request);
    Task<bool> DeleteAsync(string id);
}
