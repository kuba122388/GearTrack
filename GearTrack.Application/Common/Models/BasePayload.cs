using GearTrack.Domain.Entities.Common;

namespace GearTrack.Application.Common.Models
{
    public abstract record BasePayload(bool IsSuccess, Error? Error = null);
}
