using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Domain.Common.Entities;

public class SystemFile : BaseEntity
{
    public string FileName { get; private set; } // np. "instrukcja_obslugi.pdf"
    public string ContentType { get; private set; } // np. "application/pdf"
    public long FileSizeBytes { get; private set; }
    public string StoragePath { get; private set; } // KLUCZOWE: Gdzie fizycznie leży plik? np. "tenant-a/equipment/123/instrukcja.pdf"
    private SystemFile() { } 

    public SystemFile(string fileName, string contentType, long fileSizeBytes, string storagePath)
    {
        FileName = fileName;
        ContentType = contentType;
        FileSizeBytes = fileSizeBytes;
        StoragePath = storagePath;
    }
}