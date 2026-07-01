namespace ArenaSaveEditor.Services;

/// <summary>
/// Abstracts the native file selection window so the ViewModel never touches UI
/// APIs directly (ARCHITECTURE.md §3.2/§3.3) — the View stays free of code-behind
/// beyond <c>InitializeComponent()</c>.
/// </summary>
public interface IFileDialogService
{
    /// <summary>Shows the "Open SAVEENGN.NN" dialog; returns the chosen path, or <c>null</c> if cancelled.</summary>
    string? ShowOpenSaveFileDialog();

    /// <summary>Shows the "Open AUTOMAP.NN" dialog; returns the chosen path, or <c>null</c> if cancelled.</summary>
    string? ShowOpenMapFileDialog();
}
