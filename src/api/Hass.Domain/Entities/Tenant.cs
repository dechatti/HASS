using System;
using System.Collections.Generic;
using System.Text;

using Hass.Domain.Common;

namespace Hass.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string TimeZoneId { get; set; } = "Africa/Lagos";
    public bool IsActive { get; set; } = true;
}
