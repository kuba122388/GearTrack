using CSharpFunctionalExtensions;
using GearTrack.Domain.Common;
using System;

namespace GearTrack.Domain.Inventory;

// PRZEGLĄD TECHNICZNY - Zwykła Encja (Dziedziczy z BaseEntity, NIE z AggregateRoot)
public class TechnicalInspection : BaseEntity
{
    public DateTime InspectionDate { get; private set; }
    public DateTime ValidUntil { get; private set; }
    public string InspectorName { get; private set; }
    public bool Passed { get; private set; }
    public string? Notes { get; private set; }

    internal TechnicalInspection(DateTime inspectionDate, DateTime validUntil, string inspectorName, bool passed, string? notes = null)
    {
        Id = Guid.NewGuid();
        InspectionDate = inspectionDate;
        ValidUntil = validUntil;
        InspectorName = inspectorName;
        Passed = passed;
        Notes = notes;
    }
}