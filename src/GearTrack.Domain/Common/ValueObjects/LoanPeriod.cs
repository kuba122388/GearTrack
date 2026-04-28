using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Domain.Common.ValueObjects;

public class LoanPeriod : ValueObject
{
    public DateTime StartDate { get; }
    public DateTime ExpectedReturnDate { get; }

    private LoanPeriod() { }
    private LoanPeriod(DateTime startDate, DateTime expectedReturnDate)
    {
        StartDate = startDate;
        ExpectedReturnDate = expectedReturnDate;
    }

    public static Result<LoanPeriod> Create(DateTime startDate, DateTime expectedReturnDate)
    {
        if (startDate >= expectedReturnDate)
            return Result.Failure<LoanPeriod>("Return date must be later than start date.");

        return Result.Success(new LoanPeriod(startDate, expectedReturnDate));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return StartDate;
        yield return ExpectedReturnDate;
    }
}