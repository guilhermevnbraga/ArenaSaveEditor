namespace ArenaSaveEditor.Services;

/// <summary>
/// Abstrai a leitura/escrita do arquivo de save em disco, isolando o ViewModel de
/// I/O direto (facilita testes e mantém a regra "View/ViewModel não lidam com
/// detalhes binários" do ARCHITECTURE.md).
/// </summary>
public interface ISaveFileService
{
    /// <summary>Lê o conteúdo bruto do <c>SAVEENGN.NN</c> indicado.</summary>
    byte[] ReadAllBytes(string path);

    /// <summary>
    /// Sobrescreve o arquivo original com <paramref name="data"/>, criando antes
    /// um backup com timestamp (ARCHITECTURE.md #1) e validando que o tamanho do
    /// arquivo permanece idêntico (ARCHITECTURE.md #3).
    /// </summary>
    void WriteAllBytesWithBackup(string path, byte[] data);
}
