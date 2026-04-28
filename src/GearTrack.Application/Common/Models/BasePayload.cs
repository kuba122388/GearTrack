using GearTrack.Domain.Common.Entities;

namespace GearTrack.Application.Common.Models
{
    public abstract record BasePayload(bool IsSuccess, Error? Error = null);
}
