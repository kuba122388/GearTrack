using GearTrack.Application.Common.Interfaces;
using GearTrack.Domain.Loans.Events;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Application.EventHandlers.Loans;

//public class LoanOverdueEventHandler : INotificationHandler<LoanOverdueEvent>
//{
//    private readonly IEmailService _emailService;
//    private readonly IEmployeeRepository _employeeRepository; // Potrzebujemy adresu email pracownika

//    public LoanOverdueEventHandler(IEmailService emailService)
//    {
//        _emailService = emailService;
//        _employeeRepository = employeeRepository;
//    }

//    public async Task Handle(LoanOverdueEvent notification, CancellationToken cancellationToken)
//    {
//        var employee = await _employeeRepository.GetByIdAsync(notification.BorrowerId);

//        //if (employee != null)
//        //{
//        //    await _emailService.SendEmailAsync(
//        //        employee.Email,
//        //        "Overdue Equipment Return",
//        //        $"Dear {employee.FirstName}, the equipment you borrowed was due on {notification.ExpectedReturnDate}. Please return it ASAP."
//        //    );
//        //}
//    }
//}