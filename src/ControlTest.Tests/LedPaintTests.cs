// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LedPaintTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test what the <see cref="Led" /> class paints.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ControlTest.Tests;

/// <summary>
/// A class to test what the <see cref="Led"/> class paints. The tests do not compare exact gradient colors, they
/// check what the control promises: that something is painted at all, which channel dominates, where the body sits
/// and which shape it has.
/// </summary>
[TestClass]
public class LedPaintTests
{
    /// <summary>
    /// The height of every control the tests paint, and the width of the square ones.
    /// </summary>
    private const int Size = 60;

    /// <summary>
    /// The width of the controls that carry a caption next to the LED.
    /// </summary>
    private const int WideSize = 200;

    /// <summary>
    /// The point the gradient of a square control has its center color at, a quarter of the size in both
    /// directions.
    /// </summary>
    private static readonly Point GradientCenter = new(Size / 4, Size / 4);

    /// <summary>
    /// The left hand square of a wide control, which holds either the LED or the caption.
    /// </summary>
    private static readonly Rectangle LeftSide = new(0, 0, 50, Size);

    /// <summary>
    /// The right hand square of a wide control, which holds either the LED or nothing.
    /// </summary>
    private static readonly Rectangle RightSide = new(WideSize - 50, 0, 50, Size);

    /// <summary>
    /// Checks whether a control that nobody touched paints its body. The gradient colors are picked in the private
    /// Redraw method, which used to run in the property setters only, so a control that was never written to
    /// painted with an empty color and left the background where its body belongs.
    /// </summary>
    [TestMethod]
    public void ANewLedPaintsItsBodyWithoutBeingWrittenTo()
    {
        using var bitmap = LedRenderer.Render(Size, Size, _ => { });

        var bodyColor = bitmap.GetPixel(GradientCenter.X, GradientCenter.Y);

        Assert.AreNotEqual(LedRenderer.Background.ToArgb(), bodyColor.ToArgb());
        Assert.IsTrue(LedRenderer.IsRedBody(bodyColor), $"The body was painted as {bodyColor}.");
    }

    /// <summary>
    /// Checks whether the on state is painted brighter than the off state.
    /// </summary>
    [TestMethod]
    public void TheOnStateIsBrighterThanTheOffState()
    {
        using var onBitmap = LedRenderer.Render(Size, Size, led => led.State = EState.StateOn);
        using var offBitmap = LedRenderer.Render(Size, Size, led => led.State = EState.StateOff);

        var onBrightness = LedRenderer.GetBrightness(onBitmap.GetPixel(GradientCenter.X, GradientCenter.Y));
        var offBrightness = LedRenderer.GetBrightness(offBitmap.GetPixel(GradientCenter.X, GradientCenter.Y));

        Assert.IsTrue(onBrightness > offBrightness, $"On was {onBrightness}, off was {offBrightness}.");
    }

    /// <summary>
    /// Checks whether the LED color decides which color channel dominates the painted body.
    /// </summary>
    [TestMethod]
    public void TheLedColorDecidesTheDominantChannel()
    {
        var red = this.GetBodyColor(EColor.Red);
        Assert.IsTrue(red.R > red.G && red.R > red.B, $"Red was painted as {red}.");

        var green = this.GetBodyColor(EColor.Green);
        Assert.IsTrue(green.G > green.R && green.G > green.B, $"Green was painted as {green}.");

        var blue = this.GetBodyColor(EColor.Blue);
        Assert.IsTrue(blue.B > blue.R && blue.B > blue.G, $"Blue was painted as {blue}.");

        var yellow = this.GetBodyColor(EColor.Yellow);
        Assert.IsTrue(yellow.R > yellow.B && yellow.G > yellow.B, $"Yellow was painted as {yellow}.");
    }

    /// <summary>
    /// Checks whether the unknown state paints the white question mark and the two known states do not.
    /// </summary>
    [TestMethod]
    public void TheQuestionMarkBelongsToTheUnknownStateOnly()
    {
        var wholeBitmap = new Rectangle(0, 0, Size, Size);

        using var unknownBitmap = LedRenderer.Render(Size, Size, led => led.State = EState.StateUnknown);
        using var onBitmap = LedRenderer.Render(Size, Size, led => led.State = EState.StateOn);
        using var offBitmap = LedRenderer.Render(Size, Size, led => led.State = EState.StateOff);

        Assert.IsTrue(LedRenderer.CountPixels(unknownBitmap, wholeBitmap, LedRenderer.IsWhite) > 0);
        Assert.AreEqual(0, LedRenderer.CountPixels(onBitmap, wholeBitmap, LedRenderer.IsWhite));
        Assert.AreEqual(0, LedRenderer.CountPixels(offBitmap, wholeBitmap, LedRenderer.IsWhite));
    }

    /// <summary>
    /// Checks whether the shape decides what happens in the corners of the control. A circle leaves them alone, a
    /// rectangle fills them.
    /// </summary>
    [TestMethod]
    public void TheShapeDecidesWhetherTheCornersArePainted()
    {
        using var circleBitmap = LedRenderer.Render(Size, Size, led => led.Shape = EShape.Circle);
        using var rectangleBitmap = LedRenderer.Render(Size, Size, led => led.Shape = EShape.Rectangle);

        Assert.AreEqual(LedRenderer.Background.ToArgb(), circleBitmap.GetPixel(1, 1).ToArgb());
        Assert.AreNotEqual(LedRenderer.Background.ToArgb(), rectangleBitmap.GetPixel(1, 1).ToArgb());
    }

    /// <summary>
    /// Checks whether the caption position moves the body to the opposite side, because the value names where the
    /// caption goes and not where the LED goes.
    /// </summary>
    [TestMethod]
    public void TheCaptionPositionMovesTheBodyToTheOppositeSide()
    {
        using var captionLeftBitmap = this.RenderWithCaption(ECaptionPosition.Left);
        using var captionRightBitmap = this.RenderWithCaption(ECaptionPosition.Right);

        Assert.AreEqual(0, LedRenderer.CountPixels(captionLeftBitmap, LeftSide, LedRenderer.IsRedBody));
        Assert.IsTrue(LedRenderer.CountPixels(captionLeftBitmap, RightSide, LedRenderer.IsRedBody) > 100);

        Assert.IsTrue(LedRenderer.CountPixels(captionRightBitmap, LeftSide, LedRenderer.IsRedBody) > 100);
        Assert.AreEqual(0, LedRenderer.CountPixels(captionRightBitmap, RightSide, LedRenderer.IsRedBody));
    }

    /// <summary>
    /// Checks whether the caption itself is painted, on the side its position names.
    /// </summary>
    [TestMethod]
    public void TheCaptionIsPaintedOnTheSideItsPositionNames()
    {
        // With the caption on the left the text starts at the left edge, with the caption on the right it starts
        // right behind the LED body, which is as wide as the control is high.
        var textAreaOnTheLeft = new Rectangle(0, 0, 50, Size);
        var textAreaOnTheRight = new Rectangle(Size + 5, 0, 50, Size);

        using var captionLeftBitmap = this.RenderWithCaption(ECaptionPosition.Left);
        using var captionRightBitmap = this.RenderWithCaption(ECaptionPosition.Right);

        Assert.IsTrue(LedRenderer.CountPixels(captionLeftBitmap, textAreaOnTheLeft, IsCaptionText) > 0);
        Assert.IsTrue(LedRenderer.CountPixels(captionRightBitmap, textAreaOnTheRight, IsCaptionText) > 0);
    }

    /// <summary>
    /// Checks whether a control without a caption stretches its body over the whole control instead of keeping it
    /// square. The caption switch is the only place that shrinks the body to the height of the control.
    /// </summary>
    [TestMethod]
    public void AnEmptyCaptionStretchesTheBodyOverTheWholeControl()
    {
        using var bitmap = LedRenderer.Render(WideSize, Size, _ => { });

        Assert.IsTrue(LedRenderer.CountPixels(bitmap, LeftSide, LedRenderer.IsRedBody) > 100);
        Assert.IsTrue(LedRenderer.CountPixels(bitmap, RightSide, LedRenderer.IsRedBody) > 100);
    }

    /// <summary>
    /// Checks whether the given color is a pixel of the black caption text.
    /// </summary>
    /// <param name="color">The color to check.</param>
    /// <returns>A value indicating whether the color belongs to the caption text.</returns>
    private static bool IsCaptionText(Color color)
    {
        return color.R < 30 && color.G < 30 && color.B < 30;
    }

    /// <summary>
    /// Paints a wide LED that carries a caption at the given position.
    /// </summary>
    /// <param name="captionPosition">The position of the caption.</param>
    /// <returns>The bitmap the control painted into.</returns>
    private Bitmap RenderWithCaption(ECaptionPosition captionPosition)
    {
        return LedRenderer.Render(WideSize, Size, led =>
        {
            led.Caption = "Connected";
            led.CaptionPosition = captionPosition;
        });
    }

    /// <summary>
    /// Paints a switched on LED of the given color and returns the color of its body.
    /// </summary>
    /// <param name="ledColor">The color to paint the LED in.</param>
    /// <returns>The color the body was painted with.</returns>
    private Color GetBodyColor(EColor ledColor)
    {
        using var bitmap = LedRenderer.Render(Size, Size, led =>
        {
            led.LedColor = ledColor;
            led.State = EState.StateOn;
        });

        return bitmap.GetPixel(GradientCenter.X, GradientCenter.Y);
    }
}
