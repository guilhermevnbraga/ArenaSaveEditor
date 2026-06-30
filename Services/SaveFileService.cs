using System.IO;

namespace ArenaSaveEditor.Services;

/// <summary>
/// Concrete implementation of <see cref="ISaveFileService"/> over the file system.
/// Enforces the two non-negotiable safety rules from ARCHITECTURE.md (§4):
/// automatic backup and size integrity.
/// </summary>
public sealed class SaveFileService : ISaveFileService
{
    public byte[] ReadAllBytes(string path) => File.ReadAllBytes(path);

    public void WriteAllBytesWithBackup(string path, byte[] data)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Save file not found.", path);
        }

        var originalLength = new FileInfo(path).Length;

        // ARCHITECTURE.md #3: saving is always in-place — the file can never
        // grow or shrink. Fail fast, before touching disk, instead of writing
        // a corrupted save.
        if (data.Length != originalLength)
        {
            throw new InvalidOperationException(
                $"File size would change from {originalLength} to {data.Length} bytes. " +
                "SAVEENGN.NN must keep exactly the same size as the original (ARCHITECTURE.md #3).");
        }

        // ARCHITECTURE.md #1: mandatory timestamped backup before any destructive
        // write. overwrite:false guarantees we never clobber a prior backup by mistake.
        var backupPath = $"{path}.{DateTime.Now:yyyyMMdd_HHmmss}.bak";
        File.Copy(path, backupPath, overwrite: false);

        File.WriteAllBytes(path, data);
    }
}
