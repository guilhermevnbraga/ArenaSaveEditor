using ArenaSaveEditor.Models;

namespace ArenaSaveEditor.Services;

/// <summary>
/// Reveals every dungeon block in an <c>AUTOMAP.NN</c> buffer by writing 0xFF to all
/// fog-of-war bitmap bytes for each cache record with a non-zero levelHash.
/// (Each byte encodes 4 blocks at 2 bits each; 0b11 = fully visible.)
/// </summary>
public sealed class DungeonMapService : IDungeonMapService
{
    public byte[] RevealCurrentFloorMap(byte[] automapData)
    {
        if (automapData.Length != AutomapLayout.TotalFileSize)
            throw new InvalidOperationException(
                $"Expected an AUTOMAP.NN file ({AutomapLayout.TotalFileSize} bytes), " +
                $"but the selected file is {automapData.Length} bytes. " +
                "Open the AUTOMAP.NN file that matches your save slot, not SAVEGAME.NN.");

        var result = (byte[])automapData.Clone();

        for (int i = 0; i < AutomapLayout.CacheCount; i++)
        {
            int cacheStart = i * AutomapLayout.CacheSize;

            uint levelHash = BitConverter.ToUInt32(automapData, cacheStart);
            if (levelHash == 0)
                continue;

            int bitmapStart = cacheStart + AutomapLayout.BitmapOffset;
            for (int j = 0; j < AutomapLayout.BitmapSize; j++)
                result[bitmapStart + j] = 0xFF;
        }

        return result;
    }
}
