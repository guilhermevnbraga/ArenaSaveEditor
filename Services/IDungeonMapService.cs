namespace ArenaSaveEditor.Services;

/// <summary>Reveals every dungeon block in an <c>AUTOMAP.NN</c> byte buffer.</summary>
public interface IDungeonMapService
{
    /// <summary>
    /// Returns a copy of <paramref name="automapData"/> with every fog-of-war bitmap byte
    /// set to 0xFF for all cache records that have a non-zero levelHash.
    /// Throws <see cref="InvalidOperationException"/> if <paramref name="automapData"/> is
    /// not a valid AUTOMAP.NN file.
    /// </summary>
    byte[] RevealCurrentFloorMap(byte[] automapData);
}
