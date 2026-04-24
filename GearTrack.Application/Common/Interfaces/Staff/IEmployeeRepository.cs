using GearTrack.Domain.Staff; // Używamy Twojej encji Employee
using System;
using System.Threading.Tasks;

namespace GearTrack.Application.Common.Interfaces;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Employee employee, CancellationToken cancellationToken = default);
    Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default);
    // Tutaj możesz dodać np. szukanie po emailu dla powiadomień
    Task<Employee?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}