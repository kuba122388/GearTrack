using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.ValueObjects;
using System;

namespace GearTrack.Domain.JobSites;

public class JobSite : AggregateRoot
{
    public string Name { get; private set; }
    public Address SiteAddress { get; private set; }
    public bool IsActive { get; private set; }

    private JobSite() { }

    private JobSite(Guid id, string name, Address address)
    {
        Id = id;
        Name = name;
        SiteAddress = address;
        IsActive = true;
    }

    public static Result<JobSite> Create(string name, Address address)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<JobSite>("Job site name is required.");

        return Result.Success(new JobSite(Guid.NewGuid(), name, address));
    }

    public void Archive() => IsActive = false;
}