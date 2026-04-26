using GearTrack.Application.Common.Interfaces;
using GearTrack.Domain.Staff;
using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Infrastructure.Repositories.Parties;

internal class EmployeeRepository : IEmployeeRepository
{
    public Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Employee?> GetByEmailAsync(String email, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
