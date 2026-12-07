using System;
using System.Collections.Generic;
using System.Text;

namespace Hass.Domain.Common;

public abstract class TenantEntity : BaseEntity
{
    public Guid TenantId { get; set; }
}
