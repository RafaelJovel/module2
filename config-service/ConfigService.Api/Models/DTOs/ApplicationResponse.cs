namespace ConfigService.Api.Models.DTOs;

public class ApplicationResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public List<string> ConfigurationIds { get; set; } = new();
}
