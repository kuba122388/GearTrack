using GearTrack.Domain.Common.ValueObjects;
using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;

namespace GearTrack.Domain.Attendance;

public class WorkShift : AggregateRoot
{
    public Guid EmployeeId { get; private set; }
    public TimeRange WorkingHours { get; private set; }
    public string? Notes { get; private set; }

    // Status zmiany: np. Planowana, Zakończona, Nieobecność
    //public ShiftStatus Status { get; private set; }

    private WorkShift() { }

    private WorkShift(Guid id, Guid employeeId, TimeRange workingHours)
    {
        Id = id;
        EmployeeId = employeeId;
        WorkingHours = workingHours;
        //Status = ShiftStatus.Completed;
    }

    public static Result<WorkShift> Record(Guid employeeId, TimeRange hours, string? notes = null)
    {
        var shift = new WorkShift(Guid.NewGuid(), employeeId, hours)
        {
            Notes = notes
        };

        // Emitujemy zdarzenie, np. do modułu płacowego
        // shift.AddDomainEvent(new WorkShiftRecordedEvent(employeeId, hours.TotalHours));

        return Result.Success(shift);
    }
}