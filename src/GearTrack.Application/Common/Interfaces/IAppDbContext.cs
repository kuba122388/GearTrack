using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Inventory.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
        public DbSet<User> Users { get; }
        public DbSet<Equipment> Equipment { get; }
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
