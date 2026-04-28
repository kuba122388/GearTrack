using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Common.Interfaces.Common;
using GearTrack.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using System.Data.Common;

namespace GearTrack.Infrastructure.Data.Interceptors;

public class TenantInterceptor(IServiceProvider serviceProvider) : DbCommandInterceptor
{
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken ct)
    {
        using var scope = serviceProvider.CreateScope();
        var provider = scope.ServiceProvider.GetRequiredService<ITenantProvider>();
        var tenantId = provider.GetTenantId();

        command.CommandText = $"SET LOCAL app.tenant_id = '{tenantId}'; " + command.CommandText;
        return base.ReaderExecutingAsync(command, eventData, result, ct);
    }
}