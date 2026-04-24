using GearTrack.Application.Common.Interfaces.Common;
using GearTrack.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public UnitOfWork(AppDbContext context) => _context = context;

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);
}