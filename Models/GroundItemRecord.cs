using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ArenaSaveEditor.Models;

/// <summary>
/// Maps the 28-byte record of a ground item, per TES_ARENA_SAVE_EDITOR.md §4.1.
/// The array starts at <see cref="SaveFileLayout.GroundItemArrayOffset"/> inside
/// <c>SAVEENGN.NN</c>.
/// </summary>
/// <remarks>
/// Bytes not yet mapped by reverse engineering (pos1, pos5-8, pos10-11, pos13-14,
/// pos21-23, pos26-27) are preserved in <see cref="_raw"/> and never overwritten by
/// <see cref="ToBytes"/> — only fields with known meaning are changed, so unknown
/// data from the original save is never lost.
/// </remarks>
public sealed partial class GroundItemRecord : ObservableObject
{
    /// <summary>Fixed record size, in bytes (TES_ARENA_SAVE_EDITOR.md §4).</summary>
    public const int RecordSizeBytes = 28;

    // Offsets *within* the 28-byte record (not in the file) — TES_ARENA_SAVE_EDITOR.md §4.1.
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

    /// <summary>Exact copy of the original 28 bytes — base for preserving unknown fields.</summary>
    private readonly byte[] _raw = new byte[RecordSizeBytes];

    /// <summary>
    /// Absolute offset of this record within <c>SAVEENGN.NN</c>. Used by the save
    /// service to write back at the exact same position (in-place write,
    /// ARCHITECTURE.md #3).
    /// </summary>
    public int FileOffset { get; private init; }

    /// <summary>pos0 — always 0x01 in known samples; marks the slot as occupied.</summary>
    public bool IsOccupied => _raw[OffsetOccupiedFlag] == 0x01;

    /// <summary>pos2 — category. 0x06 = weapon; 0x46 = armor (documented inconsistency, don't rely on it alone).</summary>
    [ObservableProperty]
    private byte _category;

    /// <summary>pos3 — type group (Dagger=02, Long Sword/Claymore=04, Helm=03, alt armor=07).</summary>
    [ObservableProperty]
    private byte _typeGroup;

    /// <summary>pos4 — 0x00 = specific item dropped; != 0 = loot stack that re-rolls its contents.</summary>
    [ObservableProperty]
    private byte _lootType;

    /// <summary>pos9 — weapon type (or armor piece, when <see cref="IsWeapon"/> is false).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaterialFlag))]
    private WeaponType _weaponType;

    /// <summary>pos12 — 0x01 = weapon, 0x00 = armor. Affects how material is encoded (see <see cref="MaterialFlag"/>).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaterialFlag))]
    private bool _isWeapon;

    /// <summary>pos15-16 (LE16) — current condition/durability.</summary>
    [ObservableProperty]
    private ushort _conditionCurrent;

    /// <summary>pos17-18 (LE16) — maximum condition/durability.</summary>
    [ObservableProperty]
    private ushort _conditionMax;

    /// <summary>pos19-20 (LE16) — item value in gold.</summary>
    [ObservableProperty]
    private ushort _value;

    /// <summary>pos25 — material index. Iron has no name prefix.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaterialFlag))]
    private MaterialType _material;

    /// <summary>
    /// pos24, computed from <see cref="Material"/> and <see cref="IsWeapon"/>.
    /// "Material golden rule" (§4.1): to show a material prefix, pos24 must be
    /// 0xFF *and* pos25 must hold the material index; changing pos25 alone does
    /// not work. Iron is exempt — no prefix, so pos24 stays 0x00.
    /// </summary>
    public byte MaterialFlag => Material is MaterialType.Iron or MaterialType.IronWeaponSentinel
        ? (byte)0x00
        : (byte)0xFF;

    /// <summary>
    /// Reads a 28-byte record from a buffer (e.g. the <c>SAVEENGN.NN</c> file
    /// loaded into memory).
    /// </summary>
    /// <param name="source">Buffer containing at least 28 bytes starting at the record.</param>
    /// <param name="fileOffset">Absolute offset of this record within the save file.</param>
    public static GroundItemRecord Read(ReadOnlySpan<byte> source, int fileOffset)
    {
        if (source.Length < RecordSizeBytes)
        {
            throw new ArgumentException(
                $"Ground item record needs {RecordSizeBytes} bytes, got {source.Length}.",
                nameof(source));
        }

        var record = new GroundItemRecord { FileOffset = fileOffset };
        source[..RecordSizeBytes].CopyTo(record._raw);

        record.Category = record._raw[OffsetCategory];
        record.TypeGroup = record._raw[OffsetTypeGroup];
        record.LootType = record._raw[OffsetLootType];
        record.WeaponType = (WeaponType)record._raw[OffsetWeaponType];
        record.IsWeapon = record._raw[OffsetWeaponArmorFlag] == 0x01;

        // ConditionMax must be assigned before ConditionCurrent: the
        // OnConditionCurrentChanged hook clamps the current value to the already-known
        // max (ARCHITECTURE.md #2), and in the reverse order the clamp would use a max of 0.
        record.ConditionMax = ReadUInt16LittleEndian(record._raw, OffsetConditionMax);
        record.ConditionCurrent = ReadUInt16LittleEndian(record._raw, OffsetConditionCurrent);

        record.Value = ReadUInt16LittleEndian(record._raw, OffsetValue);
        record.Material = (MaterialType)record._raw[OffsetMaterialIndex];

        return record;
    }

    /// <summary>
    /// Reads a record from the current position of a <see cref="BinaryReader"/>,
    /// advancing exactly 28 bytes in the stream.
    /// </summary>
    public static GroundItemRecord Read(BinaryReader reader, int fileOffset)
    {
        var buffer = reader.ReadBytes(RecordSizeBytes);
        return Read(buffer, fileOffset);
    }

    /// <summary>
    /// Serializes the record back into 28 bytes, ready for an in-place write at
    /// <see cref="FileOffset"/>. Starts from a copy of the original bytes to
    /// preserve fields not yet mapped by reverse engineering.
    /// </summary>
    public byte[] ToBytes()
    {
        // ARCHITECTURE.md #2: current condition can never exceed max condition.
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

        // Iron weapons use the 0xFF sentinel at pos25 instead of 0x00 (§4.1) — weapons
        // only; Iron armor keeps pos25 = 0x00.
        buffer[OffsetMaterialIndex] = Material == MaterialType.Iron && IsWeapon
            ? (byte)MaterialType.IronWeaponSentinel
            : (byte)Material;

        return buffer;
    }

    /// <summary>
    /// Enforces the "current condition never exceeds max" business rule
    /// (ARCHITECTURE.md #2) at the source, as soon as the user types a new value.
    /// </summary>
    partial void OnConditionCurrentChanged(ushort value)
    {
        if (value > ConditionMax)
        {
            ConditionCurrent = ConditionMax;
        }
    }

    /// <summary>If max condition drops below current, current follows (same rule as ARCHITECTURE.md #2).</summary>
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
