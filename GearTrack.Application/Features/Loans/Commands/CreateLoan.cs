using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
namespace GearTrack.Application.Features.Loans.Commands;

public static class CreateLoan
{
    public record Command(
        Guid EquipmentId,
        string BorrowerId,
        DateTime StartDate,
        DateTime ExpectedReturnDate) : IRequest<Guid>;
    


    public class CreateLoanValidator : AbstractValidator<Command>
    {
        public CreateLoanValidator()
        {
            RuleFor(x => x.EquipmentId).NotEmpty().WithMessage("Equipment must be selected.");
            RuleFor(x => x.BorrowerId).NotEmpty().WithMessage("Borrower is required.");
            RuleFor(x => x.StartDate).LessThan(x => x.ExpectedReturnDate)
                .WithMessage("Return date must be later than start date.");
        }
    }
}
