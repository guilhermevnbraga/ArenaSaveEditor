namespace ArenaSaveEditor.Models;

/// <summary>
/// Constantes de layout do <c>SAVEENGN.NN</c>, conforme TES_ARENA_SAVE_EDITOR.md
/// (Apêndice A — Offsets de referência). Centralizadas aqui para que nenhum offset
/// "mágico" apareça espalhado pelo código.
/// </summary>
public static class SaveFileLayout
{
    /// <summary>Offset absoluto do primeiro registro do array de itens no chão (§4).</summary>
    public const int GroundItemArrayOffset = 0x2F3F;

    /// <summary>Tamanho fixo de cada registro de item, em bytes (§4).</summary>
    public const int GroundItemRecordStride = GroundItemRecord.RecordSizeBytes;

    /// <summary>
    /// Tamanho aproximado do arquivo original. A regra de negócio "Integridade do
    /// Tamanho" (ARCHITECTURE.md #3) exige que o arquivo salvo tenha exatamente o
    /// mesmo tamanho do original — isto é apenas informativo, a validação real
    /// compara contra o tamanho do arquivo carregado, não contra esta constante.
    /// </summary>
    public const int ApproxFileSizeBytes = 17_983;
}
