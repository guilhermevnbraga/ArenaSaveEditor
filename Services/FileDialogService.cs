using Microsoft.Win32;

namespace ArenaSaveEditor.Services;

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

    public string? ShowOpenMapFileDialog()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select AUTOMAP.NN",
            Filter = "Arena Automap (AUTOMAP.*)|AUTOMAP.*|All Files (*.*)|*.*",
            CheckFileExists = true,
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
