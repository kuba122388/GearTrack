// GearTrack.Infrastructure/Data/AppDbContextDesignTimeFactory.cs
using GearTrack.Application.Common.Interfaces.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GearTrack.Infrastructure.Data;

public class AppDbContextDesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {


        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=GearTrackDb;Username=admin;Password=TwojeTajneHaslo123");

        return new AppDbContext(optionsBuilder.Options);
    }
}

public class DesignTimeTenantProvider : ITenantProvider
{
    public Guid GetTenantId() => Guid.Empty;
}