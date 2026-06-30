namespace ArenaSaveEditor.Models;

/// <summary>
/// Specific weapon type, mapped from <c>pos9</c> of the 28-byte item record
/// (TES_ARENA_SAVE_EDITOR.md §4.3). Mapping is still partial — the reverse
/// engineering document lists only these three values as confirmed in-game; the
/// rest (Broadsword, Saber, maces, axes, bows, etc.) remain a priority experiment
/// (§9, item 1).
/// </summary>
public enum WeaponType : byte
{
    /// <summary>Confirmed in-game.</summary>
    Dagger = 0x01,

    /// <summary>Confirmed in-game.</summary>
    LongSword = 0x05,

    /// <summary>Confirmed in-game (LongSword with pos9 5→6 becomes Claymore).</summary>
    Claymore = 0x06,

    /// <summary>
    /// Value not yet mapped by reverse engineering. Armor items also reuse
    /// <c>pos9</c> to identify the piece — don't confuse with weapon.
    /// </summary>
    Unknown = 0x00,
}
