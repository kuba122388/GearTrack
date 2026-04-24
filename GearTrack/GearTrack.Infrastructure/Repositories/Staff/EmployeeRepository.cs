//using GearTrack.Application.Common.Interfaces;
//using GearTrack.Domain.Staff;
//using GearTrack.Infrastructure.Data;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Threading;
//using System.Threading.Tasks;

//namespace GearTrack.Infrastructure.Persistence.Repositories;

//public class EmployeeRepository : IEmployeeRepository
//{
//    private readonly AppDbContext _context;

//    public EmployeeRepository(AppDbContext context)
//    {
//        _context = context;
//    }

//    public async Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
//    {
//        // Używamy standardowego FindAsync lub FirstOrDefaultAsync
//        return await _context.Employees
//            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
//    }

//    public async Task<Employee?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
//    {
//        // Szukamy po adresie email (pamiętaj o dodaniu pola Email do encji Employee w domenie!)
//        return await _context.Employees
//            .FirstOrDefaultAsync(e => e.Email == email, cancellationToken);
//    }

//    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
//    {
//        await _context.Employees.AddAsync(employee, cancellationToken);
//        // Uwaga: W DDD SaveChanges często wywołujemy w Unit of Work lub Handlerze, 
//        // ale na potrzeby prostoty można dodać je tutaj lub w osobnej metodzie.
//    }

//    public Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
//    {
//        _context.Employees.Update(employee);
//        return Task.CompletedTask;
//    }
//}