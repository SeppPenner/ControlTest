// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LedRenderer.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to paint a <see cref="Led" /> into a bitmap and to look at the result.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ControlTest.Tests;

/// <summary>
/// A class to paint a <see cref="Led"/> into a bitmap and to look at the result. The control paints itself in
/// <see cref="Control.OnPaint"/> only, so a bitmap is all that is needed to check what it draws. No window handle
/// is created anywhere in the tests.
/// </summary>
public static class LedRenderer
{
    /// <summary>
    /// The color the bitmap is filled with before the control paints. It is a color the control never uses, so
    /// every pixel that still has it afterwards is a pixel the control left alone.
    /// </summary>
    public static readonly Color Background = Color.Magenta;

    /// <summary>
    /// Paints a <see cref="Led"/> of the given size into a new bitmap.
    /// </summary>
    /// <param name="width">The width of the control and of the bitmap.</param>
    /// <param name="height">The height of the control and of the bitmap.</param>
    /// <param name="configure">An action to set the properties of the control before it paints.</param>
    /// <returns>The bitmap the control painted into.</returns>
    public static Bitmap Render(int width, int height, Action<Led> configure)
    {
        using var led = new PaintableLed
        {
            Size = new Size(width, height)
        };

        configure(led);

        var bitmap = new Bitmap(width, height);

        using (var graphics = Graphics.FromImage(bitmap))
        {
            // Without this the caption is drawn with whatever the machine has configured. ClearType puts colored
            // fringes around every glyph, which look like LED colors to a test that counts pixels.
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            graphics.Clear(Background);
            led.PaintInto(graphics, new Rectangle(0, 0, width, height));
        }

        return bitmap;
    }

    /// <summary>
    /// Counts the pixels of a region that match the given predicate.
    /// </summary>
    /// <param name="bitmap">The bitmap to look at.</param>
    /// <param name="region">The region of the bitmap to count in.</param>
    /// <param name="predicate">The predicate a pixel has to match to be counted.</param>
    /// <returns>The number of matching pixels.</returns>
    public static int CountPixels(Bitmap bitmap, Rectangle region, Func<Color, bool> predicate)
    {
        var count = 0;

        for (var x = region.Left; x < region.Right; x++)
        {
            for (var y = region.Top; y < region.Bottom; y++)
            {
                if (predicate(bitmap.GetPixel(x, y)))
                {
                    count++;
                }
            }
        }

        return count;
    }

    /// <summary>
    /// Checks whether the given color is a pixel of a red LED body. Both the highlight and the surrounding color of
    /// a red LED have a clearly dominant red channel, the background and the black caption text do not.
    /// </summary>
    /// <param name="color">The color to check.</param>
    /// <returns>A value indicating whether the color belongs to the body of a red LED.</returns>
    public static bool IsRedBody(Color color)
    {
        return color.R > 60 && color.R > color.G + 10 && color.R > color.B + 10;
    }

    /// <summary>
    /// Checks whether the given color is white. Only the question mark of the unknown state is painted white, no
    /// gradient color of the control comes close to it in all three channels.
    /// </summary>
    /// <param name="color">The color to check.</param>
    /// <returns>A value indicating whether the color is white.</returns>
    public static bool IsWhite(Color color)
    {
        return color.R > 250 && color.G > 250 && color.B > 250;
    }

    /// <summary>
    /// Gets the sum of the three color channels, used to compare how bright two pixels are.
    /// </summary>
    /// <param name="color">The color to measure.</param>
    /// <returns>The sum of the red, the green and the blue channel.</returns>
    public static int GetBrightness(Color color)
    {
        return color.R + color.G + color.B;
    }

    /// <summary>
    /// A <see cref="Led"/> that lets the tests call its protected paint method.
    /// </summary>
    private sealed class PaintableLed : Led
    {
        /// <summary>
        /// Paints the control into the given graphics.
        /// </summary>
        /// <param name="graphics">The graphics to paint into.</param>
        /// <param name="clipRectangle">The rectangle to paint in.</param>
        public void PaintInto(Graphics graphics, Rectangle clipRectangle)
        {
            this.OnPaint(new PaintEventArgs(graphics, clipRectangle));
        }
    }
}
