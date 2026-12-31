namespace ArenaSaveEditor.Services;

public interface ISaveFileService
{
    byte[] ReadAllBytes(string path);

    void WriteAllBytesWithBackup(string path, byte[] data);
}
