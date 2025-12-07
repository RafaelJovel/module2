namespace ConfigService.Api.Models.DTOs;

public class UpdateConfigurationRequest
{
    public Dictionary<string, string> Config { get; set; } = new();
}
