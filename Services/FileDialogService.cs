using Microsoft.Win32;

namespace ArenaSaveEditor.Services;

/// <summary>Implementação real de <see cref="IFileDialogService"/> sobre o <see cref="OpenFileDialog"/> do WPF.</summary>
public sealed class FileDialogService : IFileDialogService
{
    public string? ShowOpenSaveFileDialog()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Selecionar SAVEENGN.NN",
            Filter = "Save do Arena (SAVEENGN.*)|SAVEENGN.*|Todos os arquivos (*.*)|*.*",
            CheckFileExists = true,
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
