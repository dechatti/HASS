using System.Reflection;
using Asp.Versioning;
using Hass.Api.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Hass.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/system")]
public class SystemController(
    IOptions<AppOptions> options,
    IHostEnvironment environment) : ControllerBase
{
    [HttpGet("info")]
    [ProducesResponseType<SystemInfoResponse>(StatusCodes.Status200OK)]
    public ActionResult<SystemInfoResponse> GetInfo()
    {
        var version = typeof(SystemController).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion ?? "unknown";

        return new SystemInfoResponse(
            options.Value.Name,
            version,
            environment.EnvironmentName,
            DateTime.UtcNow);
    }
}

public sealed record SystemInfoResponse(
    string Name,
    string Version,
    string Environment,
    DateTime ServerTimeUtc);