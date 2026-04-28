using GearTrack.Domain.Common.Entities;

namespace GearTrack.Domain.Inventory;

public class TechnicalInspection : BaseEntity
{
    public DateTime InspectionDate { get; private set; }
    public DateTime ValidUntil { get; private set; }
    public string InspectorName { get; private set; }
    public bool Passed { get; private set; }
    public string? Notes { get; private set; }
    public string? FailedReason { get; private set; }
   

    private TechnicalInspection() { }
    internal TechnicalInspection(DateTime inspectionDate, DateTime validUntil, string inspectorName, bool passed, string? notes = null,string? failedReason = null)
    {
        Id = Guid.NewGuid();
        InspectionDate = inspectionDate;
        ValidUntil = validUntil;
        InspectorName = inspectorName;
        Passed = passed;
        Notes = notes;
        FailedReason = failedReason;
    }
}