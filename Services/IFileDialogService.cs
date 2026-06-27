namespace ArenaSaveEditor.Services;

/// <summary>
/// Abstrai a janela nativa de seleção de arquivo. Existe para que o ViewModel
/// nunca toque em APIs de UI diretamente (ARCHITECTURE.md §3.2/§3.3) — a View
/// continua sem code-behind além do <c>InitializeComponent()</c>.
/// </summary>
public interface IFileDialogService
{
    /// <summary>Mostra o diálogo "Abrir"; retorna o caminho escolhido ou <c>null</c> se cancelado.</summary>
    string? ShowOpenSaveFileDialog();
}
