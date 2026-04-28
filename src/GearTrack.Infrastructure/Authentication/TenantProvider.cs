using GearTrack.Application.Common.Interfaces; // Upewnij się, że masz tu poprawny using do interfejsu
using GearTrack.Application.Common.Interfaces.Common;
using Microsoft.AspNetCore.Http; // Potrzebne do IHttpContextAccessor
using System;

namespace GearTrack.Infrastructure.Authentication;


public class TenantProvider(IHttpContextAccessor httpContextAccessor) : ITenantProvider
{
    public Guid GetTenantId()
    {
        // 1. Pobieramy obecnego użytkownika z kontekstu HTTP
        var user = httpContextAccessor.HttpContext?.User;

        if (user == null)
        {
            // Brak użytkownika (np. żądanie niezalogowane lub background job)
            return Guid.Empty;
        }

        // 2. Szukamy claimsa "tenantId", dokładnie tak samo jak nazwałeś go w JwtProvider
        var tenantIdClaim = user.FindFirst("tenantId");

        // 3. Jeśli claim istnieje i da się go sparsować na Guid, zwracamy go
        if (tenantIdClaim != null && Guid.TryParse(tenantIdClaim.Value, out var tenantId))
        {
            return tenantId;
        }

        // Zabezpieczenie, jeśli coś pójdzie nie tak
        return Guid.Empty;
    }
}