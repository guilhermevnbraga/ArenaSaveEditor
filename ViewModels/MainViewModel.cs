using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArenaSaveEditor.Models;
using ArenaSaveEditor.Services;

namespace ArenaSaveEditor.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    private readonly ISaveFileService _saveFileService;
    private readonly IFileDialogService _fileDialogService;
    private readonly IDungeonMapService _dungeonMapService;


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

    public bool HasSelectedItem => SelectedItem is not null;


    private byte[]? _mapBytes;

    [ObservableProperty]
    private string? _mapFilePath;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RevealCurrentFloorMapCommand))]
    [NotifyCanExecuteChangedFor(nameof(SaveMapFileCommand))]
    private bool _isMapFileLoaded;

    [ObservableProperty]
    private bool _hasMapPendingChanges;

    [ObservableProperty]
    private string? _mapStatusMessage;


    public MainViewModel() : this(new SaveFileService(), new FileDialogService(), new DungeonMapService())
    {
    }

    public MainViewModel(ISaveFileService saveFileService, IFileDialogService fileDialogService, IDungeonMapService dungeonMapService)
    {
        _saveFileService = saveFileService;
        _fileDialogService = fileDialogService;
        _dungeonMapService = dungeonMapService;
    }

    [RelayCommand]
    private void OpenFile()
    {
        var path = _fileDialogService.ShowOpenSaveFileDialog();
        if (path is not null)
        {
            LoadFile(path);
        }
    }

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


    [RelayCommand]
    private void OpenMapFile()
    {
        var path = _fileDialogService.ShowOpenMapFileDialog();
        if (path is not null)
            LoadMapFile(path);
    }

    private void LoadMapFile(string path)
    {
        _mapBytes = _saveFileService.ReadAllBytes(path);
        MapFilePath = path;
        IsMapFileLoaded = true;
        HasMapPendingChanges = false;
        MapStatusMessage = null;
    }

    [RelayCommand(CanExecute = nameof(IsMapFileLoaded))]
    private void RevealCurrentFloorMap()
    {
        if (_mapBytes is null)
            return;

        byte[] revealed;
        try
        {
            revealed = _dungeonMapService.RevealCurrentFloorMap(_mapBytes);
        }
        catch (InvalidOperationException ex)
        {
            MapStatusMessage = $"Error: {ex.Message}";
            return;
        }

        int changed = 0;
        for (int i = 0; i < revealed.Length; i++)
            if (revealed[i] != _mapBytes[i]) changed++;

        if (changed == 0)
        {
            MapStatusMessage = "No active dungeon levels were found in this AUTOMAP file (all levelHash values are zero).";
            return;
        }

        _mapBytes = revealed;
        HasMapPendingChanges = true;
        MapStatusMessage = $"All visited dungeon levels fully revealed ({changed} fog-of-war bytes cleared). Click \"Save Map File\" to write to disk.";
    }

    [RelayCommand(CanExecute = nameof(IsMapFileLoaded))]
    private void SaveMapFile()
    {
        if (MapFilePath is null || _mapBytes is null)
            return;

        _saveFileService.WriteAllBytesWithBackup(MapFilePath, _mapBytes);
        HasMapPendingChanges = false;
        MapStatusMessage = "Map file saved successfully (timestamped backup created).";
    }
}
