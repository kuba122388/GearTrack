// GearTrack.Infrastructure/Identity/TenantProvider.cs
using GearTrack.Application.Common.Interfaces.Common;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace GearTrack.Infrastructure.Repositories;

public class TenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid GetTenantId()
    {
        var claim = _httpContextAccessor.HttpContext?
            .User.FindFirstValue("tenantId");

        if (Guid.TryParse(claim, out var tenantId))
            return tenantId;

        throw new InvalidOperationException("TenantId not found in token. Is the user authenticated?");
    }
}