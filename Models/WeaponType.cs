namespace ArenaSaveEditor.Models;

/// <summary>
/// Tipo específico de arma, mapeado a partir de <c>pos9</c> do registro de item de
/// 28 bytes (TES_ARENA_SAVE_EDITOR.md §4.3). Mapeamento ainda parcial — o documento
/// de engenharia reversa lista apenas estes três valores como confirmados em jogo;
/// os demais (Broadsword, Saber, maças, machados, arcos, etc.) seguem como
/// experimento prioritário (§9, item 1).
/// </summary>
public enum WeaponType : byte
{
    /// <summary>✅ Confirmado em jogo.</summary>
    Dagger = 0x01,

    /// <summary>✅ Confirmado em jogo.</summary>
    LongSword = 0x05,

    /// <summary>✅ Confirmado em jogo (LongSword com pos9 5→6 vira Claymore).</summary>
    Claymore = 0x06,

    /// <summary>
    /// Valor ainda não mapeado pela engenharia reversa. Itens de armadura também
    /// reaproveitam <c>pos9</c> para identificar a peça — não confundir com arma.
    /// </summary>
    Unknown = 0x00,
}
