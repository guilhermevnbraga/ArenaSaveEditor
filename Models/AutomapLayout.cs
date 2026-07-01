namespace ArenaSaveEditor.Models;

/// <summary>
/// Layout constants for <c>AUTOMAP.NN</c> fog-of-war cache files.
///
/// The file stores 16 FogOfWarCache records (8196 bytes each):
///   uint32 levelHash (4 bytes) | Note[64] × 64 bytes (4096 bytes) | bitmap[4096] (4096 bytes).
///
/// Bitmap: 2 bits per dungeon block — 0 = hidden, 3 = fully visible (0b11).
/// Setting all bitmap bytes to 0xFF marks every block as fully revealed.
/// Total file size: 16 × 8196 = 131 136 bytes.
/// </summary>
public static class AutomapLayout
{
    public const int CacheCount = 16;
    public const int LevelHashSize = 4;

    public const int NoteCount = 64;
    public const int NoteSize = 64;
    public const int NotesBlockSize = NoteCount * NoteSize;

    public const int BitmapSize = 4096;

    /// <summary>Size of one FogOfWarCache record in bytes (8196).</summary>
    public const int CacheSize = LevelHashSize + NotesBlockSize + BitmapSize;

    /// <summary>Byte offset of the fog-of-war bitmap within a cache record (4100).</summary>
    public const int BitmapOffset = LevelHashSize + NotesBlockSize;

    /// <summary>Expected total file size for a valid AUTOMAP.NN file (131 136 bytes).</summary>
    public const int TotalFileSize = CacheCount * CacheSize;
}
