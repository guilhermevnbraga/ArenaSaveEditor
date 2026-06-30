namespace ArenaSaveEditor.Services;

/// <summary>
/// Abstracts reading/writing the save file on disk, isolating the ViewModel from
/// direct I/O (eases testing and keeps the "View/ViewModel don't touch binary
/// details" rule from ARCHITECTURE.md).
/// </summary>
public interface ISaveFileService
{
    /// <summary>Reads the raw contents of the given <c>SAVEENGN.NN</c>.</summary>
    byte[] ReadAllBytes(string path);

    /// <summary>
    /// Overwrites the original file with <paramref name="data"/>, first creating a
    /// timestamped backup (ARCHITECTURE.md #1) and validating that the file size
    /// stays identical (ARCHITECTURE.md #3).
    /// </summary>
    void WriteAllBytesWithBackup(string path, byte[] data);
}
