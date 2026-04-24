using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Application.Common.Interfaces.Common;

public interface IStorageService
{
    Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType);
}