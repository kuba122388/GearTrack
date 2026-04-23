using GearTrack.Application.Common.Interfaces;
using GearTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace GearTrack.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User>(options), IAppDbContext
    {
        DbSet<User> Users => throw new NotImplementedException();
    }
}
