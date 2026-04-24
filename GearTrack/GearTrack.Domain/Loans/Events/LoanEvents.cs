using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Domain.Loans.Events;

using GearTrack.Domain.Common;
using MediatR;

public record LoanOverdueEvent(
    Guid LoanId,
    Guid EquipmentId,
    Guid BorrowerId,
    DateTime ExpectedReturnDate,
    Guid TenantId
) : BaseDomainEvent(TenantId);