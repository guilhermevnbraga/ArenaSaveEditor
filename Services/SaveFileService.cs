using System.IO;

namespace ArenaSaveEditor.Services;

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

        if (data.Length != originalLength)
        {
            throw new InvalidOperationException(
                $"File size would change from {originalLength} to {data.Length} bytes. " +
                "Arena save files must keep exactly the same byte count as the original.");
        }

        var backupPath = $"{path}.{DateTime.Now:yyyyMMdd_HHmmss}.bak";
        File.Copy(path, backupPath, overwrite: false);

        File.WriteAllBytes(path, data);
    }
}
