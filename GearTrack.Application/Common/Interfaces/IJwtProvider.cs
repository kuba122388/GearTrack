using GearTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockSync.Application.Common.Interfaces
{
    public interface IJwtProvider
    {
        string GenerateToken(User user);
    }
}
