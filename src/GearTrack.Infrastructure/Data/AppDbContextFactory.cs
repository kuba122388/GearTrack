using GearTrack.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GearTrack.Infrastructure.Data;

public class AppDbContextFactory : IAppDbContextFactory
{
    private readonly IDbContextFactory<AppDbContext> _pooledFactory;

    public AppDbContextFactory(IDbContextFactory<AppDbContext> pooledFactory)
    {
        _pooledFactory = pooledFactory;
    }

    public IAppDbContext CreateDbContext()
    {
        return _pooledFactory.CreateDbContext();
    }
}