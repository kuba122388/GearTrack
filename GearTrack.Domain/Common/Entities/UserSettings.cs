using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using System;

namespace GearTrack.Domain.Common;

public class UserSettings : BaseEntity
{
    // Klucz obcy do IdentityUser (domyślnie string)
    public string UserId { get; private set; }

    // Przykładowe właściwości ustawień
    public string Theme { get; private set; }
    public string Language { get; private set; }
    public string TimeZone { get; private set; }
    public bool ReceiveEmailNotifications { get; private set; }

    // Prywatny konstruktor dla Entity Framework Core
    private UserSettings() { }

    private UserSettings(Guid id, string userId, string theme, string language, string timeZone, bool notifications)
    {
        Id = id;
        UserId = userId;
        Theme = theme;
        Language = language;
        TimeZone = timeZone;
        ReceiveEmailNotifications = notifications;
    }

    // Fabryka z domyślnymi wartościami
    public static Result<UserSettings> CreateDefault(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure<UserSettings>("Id użytkownika jest wymagane do utworzenia ustawień.");

        return Result.Success(new UserSettings(
            id: Guid.NewGuid(),
            userId: userId,
            theme: "System",      // np. System, Light, Dark
            language: "pl-PL",    // Domyślny język
            timeZone: "UTC",
            notifications: true
        ));
    }

    // Metoda domenowa do aktualizacji (walidacja wewnątrz)
    public Result UpdatePreferences(string theme, string language, string timeZone, bool notifications)
    {
        if (string.IsNullOrWhiteSpace(theme))
            return Result.Failure("Motyw nie może być pusty.");

        if (string.IsNullOrWhiteSpace(language))
            return Result.Failure("Język nie może być pusty.");

        Theme = theme;
        Language = language;
        TimeZone = timeZone;
        ReceiveEmailNotifications = notifications;

        return Result.Success();
    }
}