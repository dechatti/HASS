using System.ComponentModel.DataAnnotations;

namespace Hass.Api.Configuration;

public sealed class AppOptions
{
    public const string SectionName = "App";

    [Required]
    public string Name { get; set; } = string.Empty;
}