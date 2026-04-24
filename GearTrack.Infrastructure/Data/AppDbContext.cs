using GearTrack.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using GearTrack.Domain.Common;

namespace GearTrack.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User>(options), IAppDbContext
    {
        DbSet<User> Users => throw new NotImplementedException();
    }
}
