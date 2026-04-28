using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using System;

namespace GearTrack.Domain.Certifications;

public class Certification : AggregateRoot
{
    public Guid EmployeeId { get; private set; }
    public string Name { get; private set; }
    public DateTime IssueDate { get; private set; }
    public DateTime? ExpiryDate { get; private set; }

    private Certification() { }

    private Certification(Guid id, Guid employeeId, string name, DateTime issueDate, DateTime? expiryDate)
    {
        Id = id;
        EmployeeId = employeeId;
        Name = name;
        IssueDate = issueDate;
        ExpiryDate = expiryDate;
    }

    public static Result<Certification> Grant(Guid employeeId, string name, DateTime issueDate, DateTime? expiryDate)
    {
        if (expiryDate.HasValue && expiryDate < issueDate)
            return Result.Failure<Certification>("Expiry date cannot be before issue date.");

        return Result.Success(new Certification(Guid.NewGuid(), employeeId, name, issueDate, expiryDate));
    }

    public bool IsValidOn(DateTime date)
        => date >= IssueDate && (!ExpiryDate.HasValue || date <= ExpiryDate.Value);
}