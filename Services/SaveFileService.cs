using System.IO;

namespace ArenaSaveEditor.Services;

/// <summary>
/// Implementação concreta de <see cref="ISaveFileService"/> sobre o sistema de
/// arquivos. Concentra as duas regras de segurança não-negociáveis do
/// ARCHITECTURE.md (§4): backup automático e integridade de tamanho.
/// </summary>
public sealed class SaveFileService : ISaveFileService
{
    public byte[] ReadAllBytes(string path) => File.ReadAllBytes(path);

    public void WriteAllBytesWithBackup(string path, byte[] data)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Arquivo de save não encontrado.", path);
        }

        var originalLength = new FileInfo(path).Length;

        // ARCHITECTURE.md #3: a operação de salvamento é sempre in-place — o
        // arquivo nunca pode crescer ou encolher. Falha alto e cedo, antes de
        // tocar no disco, em vez de gravar um save corrompido.
        if (data.Length != originalLength)
        {
            throw new InvalidOperationException(
                $"Tamanho do arquivo mudaria de {originalLength} para {data.Length} bytes. " +
                "O SAVEENGN.NN deve manter exatamente o mesmo tamanho do original (ARCHITECTURE.md #3).");
        }

        // ARCHITECTURE.md #1: backup obrigatório, com timestamp, antes de qualquer
        // escrita destrutiva. overwrite:false garante que nunca pisamos num backup
        // anterior por engano.
        var backupPath = $"{path}.{DateTime.Now:yyyyMMdd_HHmmss}.bak";
        File.Copy(path, backupPath, overwrite: false);

        File.WriteAllBytes(path, data);
    }
}
