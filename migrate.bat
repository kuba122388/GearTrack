@echo off
set PROJECT=src\GearTrack.Infrastructure
set STARTUP=src\GearTrack.Api

if "%1"=="drop" (
    dotnet ef database drop --force --project %PROJECT% --startup-project %STARTUP%
    rmdir /s /q %PROJECT%\Migrations
    echo Baza i migracje usuniete!
) else if "%1"=="migrate" (
    dotnet ef migrations add %2 --project %PROJECT% --startup-project %STARTUP%
    dotnet ef database update --project %PROJECT% --startup-project %STARTUP%
    echo Migracja %2 dodana i zaaplikowana!
) else (
    echo Uzycie:
    echo   migrate.bat drop                     - usuwa baze i migracje
    echo   migrate.bat migrate NazwaMigracji    - dodaje i aplikuje migracje
)