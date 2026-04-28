using CSharpFunctionalExtensions;
using System.Text.RegularExpressions;

namespace GearTrack.Domain.Common.ValueObjects;

public class TrackingCode : ValueObject
{
    public string Value { get; }

    private TrackingCode() { }
    private TrackingCode(string value)
    {
        Value = value;
    }

    public static Result<TrackingCode> Create(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Result.Failure<TrackingCode>("Tracking code cannot be empty.");

        // Zamieniamy na wielkie litery, żeby uniknąć problemów "gt-001" vs "GT-001"
        code = code.Trim().ToUpperInvariant();

        // Przykładowa walidacja: Tylko litery, cyfry i myślniki, max 20 znaków
        if (!Regex.IsMatch(code, @"^[A-Z0-9\-]{3,20}$"))
            return Result.Failure<TrackingCode>("Invalid tracking code format. Use only uppercase letters, numbers, and hyphens (3-20 characters).");

        return Result.Success(new TrackingCode(code));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    // Pozwala na łatwe rzutowanie do stringa
    public static implicit operator string(TrackingCode code) => code.Value;
}