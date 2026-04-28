// Application/Common/Interfaces/IAppDbContextFactory.cs
namespace GearTrack.Application.Common.Interfaces;

public interface IAppDbContextFactory
{
    IAppDbContext CreateDbContext();
}