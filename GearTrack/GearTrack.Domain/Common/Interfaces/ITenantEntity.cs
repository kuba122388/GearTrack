using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Domain.Common.Interfaces;

public interface ITenantEntity
{
    Guid TenantId { get; }
}