namespace ArenaSaveEditor.Models;

/// <summary>
/// Material de uma arma/armadura, mapeado a partir de <c>pos25</c> do registro de
/// item de 28 bytes (TES_ARENA_SAVE_EDITOR.md §4.2). Confiança confirmada em jogo
/// apenas para <see cref="Silver"/> e <see cref="Mithril"/>; os demais são inferidos
/// pelo padrão conhecido da série Elder Scrolls e ainda carecem de validação.
/// </summary>
public enum MaterialType : byte
{
    /// <summary>Sem prefixo de nome. Usado quando o item é de armadura (pos25 = 0x00).</summary>
    Iron = 0x00,

    Steel = 0x01,

    /// <summary>✅ Confirmado em jogo.</summary>
    Silver = 0x02,

    Elven = 0x03,

    Dwarven = 0x04,

    /// <summary>✅ Confirmado em jogo (objetivo do experimento §5 — "Mithril Long Sword").</summary>
    Mithril = 0x05,

    Adamantium = 0x06,

    Ebony = 0x07,

    /// <summary>
    /// Alias de <see cref="Iron"/>: armas Iron usam pos25 = 0xFF em vez de 0x00
    /// (ver "regra de ouro do material" em §4.1). Trate como Iron na apresentação;
    /// existe como valor de enum separado só porque o byte bruto difere.
    /// </summary>
    IronWeaponSentinel = 0xFF,
}
