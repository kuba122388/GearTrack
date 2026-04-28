using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Domain.Loans.Enums;

public enum LoanItemStatus
{
    Active,
    Returned,
    Overdue,
    Lost 
}