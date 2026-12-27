using Xunit;

namespace MS43Logger.Mobile.Tests;

/// <summary>The arrowhead that points to an engine position outside the part of the live map in view.</summary>
public class EdgePointerTests
{
    // The grid on a 360 dp wide phone at 3 px per dp: headings 64 × 32 dp, the arrow 12 dp in from the edges.
    private const float Left = 192, Top = 96, Right = 1056, Inset = 36;

    private static (float X, float Y)? At(float x, float y, float bottom) => EdgePointer.At(x, y, Left, Top, Right, bottom, Inset);

    [Fact]
    public void APositionInView_HasNoArrow() => Assert.Null(At(600, 500, bottom: 900));

    [Theory]
    [InlineData(600, 2000, 600, 864)]
    [InlineData(600, -300, 600, 132)]
    [InlineData(5000, 500, 1020, 500)]
    [InlineData(0, 0, 228, 132)]
    public void APositionOutOfView_PointsFromTheNearestEdge(float x, float y, float edgeX, float edgeY) =>
        Assert.Equal((edgeX, edgeY), At(x, y, bottom: 900));

    /// <summary>
    /// Typing a value opens the phone's keyboard, which can leave the grid 40 dp high or less. Placing the arrow threw
    /// there, while the grid was being drawn, and Android closed the app.
    /// </summary>
    [Theory]
    [InlineData(120)]
    [InlineData(96)]
    [InlineData(0)]
    public void AGridTooLowForTheArrow_HasNone(float bottom)
    {
        Assert.Null(At(600, 2000, bottom));
        Assert.Null(At(600, 100, bottom));
    }

    [Fact]
    public void AGridTooNarrowForTheArrow_HasNone() => Assert.Null(EdgePointer.At(600, 500, Left, Top, 250, 900, Inset));
}
