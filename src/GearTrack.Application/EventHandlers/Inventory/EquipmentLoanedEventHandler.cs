//using MediatR;
//using System.Threading;
//using System.Threading.Tasks;
//using GearTrack.Domain.EquipmentManagement.Events;
//using GearTrack.Application.Common.Models;

//namespace GearTrack.Application.EventHandlers.Inventory;

//// Nasłuchujemy na zdarzenie: "Sprzęt Został Wypożyczony"
//public class EquipmentLoanedEventHandler : INotificationHandler<EquipmentLoanedEvent>
//{
//    // Tu wstrzykiwałbyś kontekst bazy danych (np. Entity Framework)
//    // private readonly ApplicationDbContext _dbContext;

//    public async Task Handle(EquipmentLoanedEvent notification, CancellationToken cancellationToken)
//    {
//        // 1. Opcjonalnie: pobieramy imię pracownika na podstawie notification.AssignedToUserId
//        var employeeName = "Jan Kowalski"; // Załóżmy, że pobraliśmy to z bazy

//        // 2. Tworzymy ładny wpis do historii
//        var historyLog = new EquipmentHistoryRecord
//        {
//            EquipmentId = notification.EquipmentId,
//            OccurredOn = notification.OccurredOn,
//            EventType = "Wypożyczenie",
//            Description = $"Sprzęt został przypisany do pracownika: {employeeName}.",
//            TriggeredByUserId = null // Tu można podać ID zalogowanego admina
//        };

//        // 3. Zapisujemy wpis do bazy (do tabeli EquipmentHistoryRecords)
//        // _dbContext.EquipmentHistoryRecords.Add(historyLog);
//        // await _dbContext.SaveChangesAsync(cancellationToken);
//    }
//}

//// Inny handler dla serwisu:
//public class EquipmentSentToMaintenanceEventHandler : INotificationHandler<EquipmentSentToMaintenanceEvent>
//{
//    public async Task Handle(EquipmentSentToMaintenanceEvent notification, CancellationToken cancellationToken)
//    {
//        var historyLog = new EquipmentHistoryRecord
//        {
//            EquipmentId = notification.EquipmentId,
//            OccurredOn = notification.OccurredOn,
//            EventType = "Serwis",
//            Description = $"Sprzęt trafił do naprawy. Powód: {notification.Reason}"
//        };

//        // Zapis do bazy...
//    }
//}