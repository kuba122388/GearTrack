using GearTrack.Domain.Inventory.Entities;
using GearTrack.Domain.Common.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GearTrack.Infrastructure.Data.Configurations.Inventory;

public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {

        builder.Property(e => e.AssetCode)
            .HasConversion(
                trackingCode => trackingCode.Value, // Zapis do bazy: wyciągamy stringa
                dbValue => TrackingCode.Create(dbValue).Value // Odczyt z bazy: tworzymy obiekt
            )
            .IsRequired()
            .HasMaxLength(20); // Zgodnie z Twoją walidacją z Regexa!


        builder.HasMany(e => e.Inspections)
              .WithOne() // Inspekcja nie musi znać swojego sprzętu (brak nawigacji zwrotnej)
              .HasForeignKey("EquipmentId") // Kolumna w tabeli TechnicalInspections
              .OnDelete(DeleteBehavior.Cascade); // Usunięcie sprzętu czyści historię inspekcji

        // Mapujemy do prywatnego pola _inspections
        builder.Navigation(e => e.Inspections).HasField("_inspections");

        // Zdjęcia do JSON-a
        builder.HasMany(e => e.Images)
                       .WithOne() // Zgodnie z DDD sprzęt ma wiele zdjęć, a zdjęcie nie ma referencji zwrotnej do sprzętu
                       .HasForeignKey("EquipmentId") // EF Core sam utworzy w bazie klucz obcy
                       .OnDelete(DeleteBehavior.Cascade); // Zdjęcia znikną z bazy, gdy usuniesz sprzęt

        // Wskazujemy nawigację do prywatnego pola
        builder.Navigation(e => e.Images).HasField("_images");

        // Pozostała konfiguracja...
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.SerialNumber).IsRequired().HasMaxLength(100);
    }
}