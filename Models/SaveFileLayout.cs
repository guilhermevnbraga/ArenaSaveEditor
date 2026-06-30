namespace ArenaSaveEditor.Models;

/// <summary>
/// Layout constants for <c>SAVEENGN.NN</c>, per TES_ARENA_SAVE_EDITOR.md
/// (Appendix A — Reference offsets). Centralized here so no "magic" offset is
/// scattered across the code.
/// </summary>
public static class SaveFileLayout
{
    /// <summary>Absolute offset of the first record in the ground item array (§4).</summary>
    public const int GroundItemArrayOffset = 0x2F3F;

    /// <summary>Fixed size of each item record, in bytes (§4).</summary>
    public const int GroundItemRecordStride = GroundItemRecord.RecordSizeBytes;

    /// <summary>
    /// Approximate size of the original file. The "Size Integrity" business rule
    /// (ARCHITECTURE.md #3) requires the saved file to have exactly the same size
    /// as the original — this is informational only; the real validation compares
    /// against the loaded file's size, not against this constant.
    /// </summary>
    public const int ApproxFileSizeBytes = 17_983;
}
