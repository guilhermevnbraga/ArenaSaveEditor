using Microsoft.Win32;

namespace ArenaSaveEditor.Services;

/// <summary>Real implementation of <see cref="IFileDialogService"/> over WPF's <see cref="OpenFileDialog"/>.</summary>
public sealed class FileDialogService : IFileDialogService
{
    public string? ShowOpenSaveFileDialog()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select SAVEENGN.NN",
            Filter = "Arena Save (SAVEENGN.*)|SAVEENGN.*|All Files (*.*)|*.*",
            CheckFileExists = true,
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
