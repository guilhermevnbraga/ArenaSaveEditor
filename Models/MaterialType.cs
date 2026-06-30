namespace ArenaSaveEditor.Models;

/// <summary>
/// Material of a weapon/armor, mapped from <c>pos25</c> of the 28-byte item record
/// (TES_ARENA_SAVE_EDITOR.md §4.2). Confirmed in-game only for <see cref="Silver"/>
/// and <see cref="Mithril"/>; the rest are inferred from the known Elder Scrolls
/// series pattern and still need validation.
/// </summary>
public enum MaterialType : byte
{
    /// <summary>No name prefix. Used when the item is armor (pos25 = 0x00).</summary>
    Iron = 0x00,

    Steel = 0x01,

    /// <summary>Confirmed in-game.</summary>
    Silver = 0x02,

    Elven = 0x03,

    Dwarven = 0x04,

    /// <summary>Confirmed in-game (target of experiment §5 — "Mithril Long Sword").</summary>
    Mithril = 0x05,

    Adamantium = 0x06,

    Ebony = 0x07,

    /// <summary>
    /// Alias of <see cref="Iron"/>: Iron weapons use pos25 = 0xFF instead of 0x00
    /// (see "material golden rule" in §4.1). Treat as Iron for display purposes;
    /// it exists as a separate enum value only because the raw byte differs.
    /// </summary>
    IronWeaponSentinel = 0xFF,
}
