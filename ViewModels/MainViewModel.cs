using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArenaSaveEditor.Models;
using ArenaSaveEditor.Services;

namespace ArenaSaveEditor.ViewModels;

/// <summary>
/// ViewModel raiz da Fase 1: carrega um <c>SAVEENGN.NN</c>, expõe o array de itens
/// no chão (0x2F3F+) como uma coleção observável e regrava o arquivo com as
/// proteções exigidas pelo ARCHITECTURE.md.
/// </summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly ISaveFileService _saveFileService;
    private readonly IFileDialogService _fileDialogService;

    /// <summary>Itens no chão lidos do save atual. Editar um item aqui marca <see cref="HasPendingChanges"/>.</summary>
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

    /// <summary>Usado pela View para mostrar/ocultar o painel de edição (Grid de "Itens no Chão").</summary>
    public bool HasSelectedItem => SelectedItem is not null;

    /// <summary>Construtor de produção: usa os serviços reais de arquivo e de diálogo.</summary>
    public MainViewModel() : this(new SaveFileService(), new FileDialogService())
    {
    }

    /// <summary>Construtor para testes/DI: permite injetar serviços fake.</summary>
    public MainViewModel(ISaveFileService saveFileService, IFileDialogService fileDialogService)
    {
        _saveFileService = saveFileService;
        _fileDialogService = fileDialogService;
    }

    /// <summary>
    /// Abre o diálogo nativo de seleção de arquivo e, se o usuário confirmar,
    /// carrega o save escolhido.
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
    /// Carrega o <c>SAVEENGN.NN</c> indicado e popula <see cref="GroundItems"/> a
    /// partir de <see cref="SaveFileLayout.GroundItemArrayOffset"/>. O array termina
    /// no primeiro registro com pos0 != 0x01 (slot vazio), conforme §4.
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
            if (recordSpan[0] != 0x01) // pos0: flag de ocupado — fim do array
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
    /// Regrava o array de itens no chão no <see cref="FilePath"/> atual. Lê o
    /// arquivo do disco de novo (em vez de reusar o buffer carregado) para que
    /// somente os 28 bytes de cada registro editado sejam tocados — todo o resto
    /// do save (bloco volátil, regiões ainda não mapeadas) permanece intacto.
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
