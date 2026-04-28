using CSharpFunctionalExtensions;

namespace GearTrack.Domain.Common.ValueObjects;

public class TimeRange : ValueObject
{
    public DateTime Start { get; }
    public DateTime End { get; }

    private TimeRange() { }
    public double TotalHours => (End - Start).TotalHours;

    private TimeRange(DateTime start, DateTime end)
    {
        Start = start;
        End = end;
    }

    public static Result<TimeRange> Create(DateTime start, DateTime end)
    {
        if (end <= start)
            return Result.Failure<TimeRange>("End time must be after start time.");

        return Result.Success(new TimeRange(start, end));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }
}