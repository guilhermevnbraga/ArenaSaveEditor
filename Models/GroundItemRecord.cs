using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ArenaSaveEditor.Models;

/// <summary>
/// Mapeia o registro de 28 bytes de um item no chão, conforme
/// TES_ARENA_SAVE_EDITOR.md §4.1. O array começa em
/// <see cref="SaveFileLayout.GroundItemArrayOffset"/> dentro do <c>SAVEENGN.NN</c>.
/// </summary>
/// <remarks>
/// Os bytes ainda não mapeados pela engenharia reversa (pos1, pos5-8, pos10-11,
/// pos13-14, pos21-23, pos26-27) são preservados em <see cref="_raw"/> e nunca
/// sobrescritos por <see cref="ToBytes"/> — só os campos com significado conhecido
/// são alterados, então dados desconhecidos do save original nunca se perdem.
/// </remarks>
public sealed partial class GroundItemRecord : ObservableObject
{
    /// <summary>Tamanho fixo do registro, em bytes (TES_ARENA_SAVE_EDITOR.md §4).</summary>
    public const int RecordSizeBytes = 28;

    // Offsets *dentro* do registro de 28 bytes (não no arquivo) — TES_ARENA_SAVE_EDITOR.md §4.1.
    private const int OffsetOccupiedFlag = 0;
    private const int OffsetCategory = 2;
    private const int OffsetTypeGroup = 3;
    private const int OffsetLootType = 4;
    private const int OffsetWeaponType = 9;
    private const int OffsetWeaponArmorFlag = 12;
    private const int OffsetConditionCurrent = 15;
    private const int OffsetConditionMax = 17;
    private const int OffsetValue = 19;
    private const int OffsetMaterialFlag = 24;
    private const int OffsetMaterialIndex = 25;

    /// <summary>Cópia fiel dos 28 bytes originais — base para preservar campos desconhecidos.</summary>
    private readonly byte[] _raw = new byte[RecordSizeBytes];

    /// <summary>
    /// Offset absoluto deste registro dentro do <c>SAVEENGN.NN</c>. Usado pelo
    /// serviço de save para escrever de volta exatamente na mesma posição (escrita
    /// in-place, ARCHITECTURE.md #3).
    /// </summary>
    public int FileOffset { get; private init; }

    /// <summary>pos0 — sempre 0x01 nas amostras conhecidas; marca o slot como ocupado.</summary>
    public bool IsOccupied => _raw[OffsetOccupiedFlag] == 0x01;

    /// <summary>pos2 — categoria. 0x06 = arma; 0x46 = armadura (inconsistência documentada, não confiar isoladamente).</summary>
    [ObservableProperty]
    private byte _category;

    /// <summary>pos3 — grupo do tipo (Dagger=02, Long Sword/Claymore=04, Helm=03, armadura alt=07).</summary>
    [ObservableProperty]
    private byte _typeGroup;

    /// <summary>pos4 — 0x00 = item específico largado; != 0 = pilha de loot que re-sorteia o conteúdo.</summary>
    [ObservableProperty]
    private byte _lootType;

    /// <summary>pos9 — tipo de arma (ou peça de armadura, quando <see cref="IsWeapon"/> é falso).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaterialFlag))]
    private WeaponType _weaponType;

    /// <summary>pos12 — 0x01 = arma, 0x00 = armadura. Afeta como o material é codificado (ver <see cref="MaterialFlag"/>).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaterialFlag))]
    private bool _isWeapon;

    /// <summary>pos15-16 (LE16) — condição/durabilidade atual.</summary>
    [ObservableProperty]
    private ushort _conditionCurrent;

    /// <summary>pos17-18 (LE16) — condição/durabilidade máxima.</summary>
    [ObservableProperty]
    private ushort _conditionMax;

    /// <summary>pos19-20 (LE16) — valor em ouro do item.</summary>
    [ObservableProperty]
    private ushort _value;

    /// <summary>pos25 — índice do material. Iron não tem prefixo de nome.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaterialFlag))]
    private MaterialType _material;

    /// <summary>
    /// pos24, calculado a partir de <see cref="Material"/> e <see cref="IsWeapon"/>.
    /// "Regra de ouro do material" (§4.1): para exibir prefixo de material, pos24
    /// precisa ser 0xFF *e* pos25 = índice do material; mudar só pos25 não funciona.
    /// Iron não usa essa regra — não tem prefixo, então pos24 fica 0x00.
    /// </summary>
    public byte MaterialFlag => Material is MaterialType.Iron or MaterialType.IronWeaponSentinel
        ? (byte)0x00
        : (byte)0xFF;

    /// <summary>
    /// Lê um registro de 28 bytes a partir de um buffer (ex.: o arquivo
    /// <c>SAVEENGN.NN</c> carregado em memória).
    /// </summary>
    /// <param name="source">Buffer contendo ao menos 28 bytes a partir do início do registro.</param>
    /// <param name="fileOffset">Offset absoluto deste registro dentro do arquivo de save.</param>
    public static GroundItemRecord Read(ReadOnlySpan<byte> source, int fileOffset)
    {
        if (source.Length < RecordSizeBytes)
        {
            throw new ArgumentException(
                $"Registro de item no chão precisa de {RecordSizeBytes} bytes, recebeu {source.Length}.",
                nameof(source));
        }

        var record = new GroundItemRecord { FileOffset = fileOffset };
        source[..RecordSizeBytes].CopyTo(record._raw);

        record.Category = record._raw[OffsetCategory];
        record.TypeGroup = record._raw[OffsetTypeGroup];
        record.LootType = record._raw[OffsetLootType];
        record.WeaponType = (WeaponType)record._raw[OffsetWeaponType];
        record.IsWeapon = record._raw[OffsetWeaponArmorFlag] == 0x01;

        // ConditionMax precisa ser atribuída antes de ConditionCurrent: o hook
        // OnConditionCurrentChanged limita o valor atual ao máximo já conhecido
        // (ARCHITECTURE.md #2), e na ordem inversa o clamp usaria um máximo de 0.
        record.ConditionMax = ReadUInt16LittleEndian(record._raw, OffsetConditionMax);
        record.ConditionCurrent = ReadUInt16LittleEndian(record._raw, OffsetConditionCurrent);

        record.Value = ReadUInt16LittleEndian(record._raw, OffsetValue);
        record.Material = (MaterialType)record._raw[OffsetMaterialIndex];

        return record;
    }

    /// <summary>
    /// Lê um registro a partir da posição atual de um <see cref="BinaryReader"/>,
    /// avançando exatamente 28 bytes no stream.
    /// </summary>
    public static GroundItemRecord Read(BinaryReader reader, int fileOffset)
    {
        var buffer = reader.ReadBytes(RecordSizeBytes);
        return Read(buffer, fileOffset);
    }

    /// <summary>
    /// Serializa o registro de volta para 28 bytes, prontos para escrita in-place
    /// em <see cref="FileOffset"/>. Parte de uma cópia dos bytes originais para
    /// preservar campos ainda não mapeados pela engenharia reversa.
    /// </summary>
    public byte[] ToBytes()
    {
        // ARCHITECTURE.md #2: condição atual nunca pode exceder a condição máxima.
        var clampedCurrent = Math.Min(ConditionCurrent, ConditionMax);

        var buffer = (byte[])_raw.Clone();

        buffer[OffsetCategory] = Category;
        buffer[OffsetTypeGroup] = TypeGroup;
        buffer[OffsetLootType] = LootType;
        buffer[OffsetWeaponType] = (byte)WeaponType;
        buffer[OffsetWeaponArmorFlag] = IsWeapon ? (byte)0x01 : (byte)0x00;
        WriteUInt16LittleEndian(buffer, OffsetConditionCurrent, clampedCurrent);
        WriteUInt16LittleEndian(buffer, OffsetConditionMax, ConditionMax);
        WriteUInt16LittleEndian(buffer, OffsetValue, Value);
        buffer[OffsetMaterialFlag] = MaterialFlag;

        // Iron de arma usa o sentinela 0xFF em pos25 em vez de 0x00 (§4.1) — só armas;
        // armadura Iron mantém pos25 = 0x00.
        buffer[OffsetMaterialIndex] = Material == MaterialType.Iron && IsWeapon
            ? (byte)MaterialType.IronWeaponSentinel
            : (byte)Material;

        return buffer;
    }

    /// <summary>
    /// Garante a regra de negócio "condição atual nunca excede a máxima"
    /// (ARCHITECTURE.md #2) já na origem, assim que o usuário digita um novo valor.
    /// </summary>
    partial void OnConditionCurrentChanged(ushort value)
    {
        if (value > ConditionMax)
        {
            ConditionCurrent = ConditionMax;
        }
    }

    /// <summary>Se a condição máxima cair abaixo da atual, a atual acompanha (mesma regra do ARCHITECTURE.md #2).</summary>
    partial void OnConditionMaxChanged(ushort value)
    {
        if (ConditionCurrent > value)
        {
            ConditionCurrent = value;
        }
    }

    private static ushort ReadUInt16LittleEndian(byte[] buffer, int offset) =>
        (ushort)(buffer[offset] | (buffer[offset + 1] << 8));

    private static void WriteUInt16LittleEndian(byte[] buffer, int offset, ushort value)
    {
        buffer[offset] = (byte)(value & 0xFF);
        buffer[offset + 1] = (byte)(value >> 8);
    }
}
