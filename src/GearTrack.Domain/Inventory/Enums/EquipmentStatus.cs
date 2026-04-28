using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Domain.Inventory.Enums;

public enum EquipmentStatus
{
    Available,
    Loaned,
    InMaintenance,
    Lost,
    Damaged,
    Retired
}
