using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArenaSaveEditor.Models;
using ArenaSaveEditor.Services;

namespace ArenaSaveEditor.ViewModels;

/// <summary>
/// Root ViewModel for Phase 1: loads a <c>SAVEENGN.NN</c>, exposes the ground item
/// array (0x2F3F+) as an observable collection, and writes the file back with the
/// protections required by ARCHITECTURE.md.
/// </summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly ISaveFileService _saveFileService;
    private readonly IFileDialogService _fileDialogService;

    /// <summary>Ground items read from the current save. Editing an item here marks <see cref="HasPendingChanges"/>.</summary>
    public ObservableCollection<GroundItemRecord> GroundItems { get; } = new();

    [ObservableProperty]
    private string? _filePath;

    [ObservableProperty]
    private bool _isFileLoaded;

    [ObservableProperty]
    private bool _hasPendingChanges;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedItem))]
    private GroundItemRecord? _selectedItem;

    /// <summary>Used by the View to show/hide the edit panel (the "Ground Items" grid).</summary>
    public bool HasSelectedItem => SelectedItem is not null;

    /// <summary>Production constructor: uses the real file and dialog services.</summary>
    public MainViewModel() : this(new SaveFileService(), new FileDialogService())
    {
    }

    /// <summary>Constructor for tests/DI: allows injecting fake services.</summary>
    public MainViewModel(ISaveFileService saveFileService, IFileDialogService fileDialogService)
    {
        _saveFileService = saveFileService;
        _fileDialogService = fileDialogService;
    }

    /// <summary>
    /// Opens the native file selection dialog and, if the user confirms, loads the
    /// chosen save.
    /// </summary>
    [RelayCommand]
    private void OpenFile()
    {
        var path = _fileDialogService.ShowOpenSaveFileDialog();
        if (path is not null)
        {
            LoadFile(path);
        }
    }

    /// <summary>
    /// Loads the given <c>SAVEENGN.NN</c> and populates <see cref="GroundItems"/>
    /// starting at <see cref="SaveFileLayout.GroundItemArrayOffset"/>. The array ends
    /// at the first record with pos0 != 0x01 (empty slot), per §4.
    /// </summary>
    private void LoadFile(string path)
    {
        var bytes = _saveFileService.ReadAllBytes(path);

        foreach (var item in GroundItems)
        {
            item.PropertyChanged -= OnGroundItemPropertyChanged;
        }
        GroundItems.Clear();

        var offset = SaveFileLayout.GroundItemArrayOffset;
        while (offset + SaveFileLayout.GroundItemRecordStride <= bytes.Length)
        {
            var recordSpan = bytes.AsSpan(offset, SaveFileLayout.GroundItemRecordStride);
            if (recordSpan[0] != 0x01) // pos0: occupied flag — end of array
            {
                break;
            }

            var record = GroundItemRecord.Read(recordSpan, offset);
            record.PropertyChanged += OnGroundItemPropertyChanged;
            GroundItems.Add(record);

            offset += SaveFileLayout.GroundItemRecordStride;
        }

        FilePath = path;
        IsFileLoaded = true;
        HasPendingChanges = false;
    }

    /// <summary>
    /// Writes the ground item array back to the current <see cref="FilePath"/>.
    /// Re-reads the file from disk (instead of reusing the loaded buffer) so that
    /// only the 28 bytes of each edited record are touched — the rest of the save
    /// (volatile block, regions not yet mapped) stays intact.
    /// </summary>
    [RelayCommand(CanExecute = nameof(IsFileLoaded))]
    private void SaveFile()
    {
        if (FilePath is null)
        {
            return;
        }

        var bytes = _saveFileService.ReadAllBytes(FilePath);

        foreach (var item in GroundItems)
        {
            item.ToBytes().CopyTo(bytes, item.FileOffset);
        }

        _saveFileService.WriteAllBytesWithBackup(FilePath, bytes);
        HasPendingChanges = false;
    }

    private void OnGroundItemPropertyChanged(object? sender, PropertyChangedEventArgs e) =>
        HasPendingChanges = true;
}
