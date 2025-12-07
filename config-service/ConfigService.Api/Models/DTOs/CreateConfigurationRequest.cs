namespace ConfigService.Api.Models.DTOs;

public class CreateConfigurationRequest
{
    public string ApplicationId { get; set; } = string.Empty;
    public Dictionary<string, string> Config { get; set; } = new();
}
