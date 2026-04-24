using GearTrack.Domain.Common;

namespace GearTrack.Application.Common.Models
{
    public abstract record BasePayload(bool IsSuccess, Error? Error = null);
}
