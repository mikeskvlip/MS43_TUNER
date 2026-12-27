namespace MS43Logger.Mobile;

/// <summary>Where the grid's arrowhead goes when the engine's position is outside the part of the map in view.</summary>
public static class EdgePointer
{
    /// <summary>
    /// The point nearest to (<paramref name="x"/>, <paramref name="y"/>) that keeps <paramref name="inset"/> from the
    /// edges of what is shown. Null when the position is in view, and when what is shown is too small for the arrow: a
    /// phone's keyboard can leave the grid a few dp high.
    /// </summary>
    public static (float X, float Y)? At(float x, float y, float left, float top, float right, float bottom, float inset)
    {
        float minX = left + inset, maxX = right - inset, minY = top + inset, maxY = bottom - inset;
        if (maxX < minX || maxY < minY) return null;
        float edgeX = Math.Clamp(x, minX, maxX), edgeY = Math.Clamp(y, minY, maxY);
        return edgeX == x && edgeY == y ? null : (edgeX, edgeY);
    }
}
