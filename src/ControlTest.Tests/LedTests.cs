// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LedTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the properties of the <see cref="Led" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ControlTest.Tests;

/// <summary>
/// A class to test the properties of the <see cref="Led"/> class.
/// </summary>
[TestClass]
public class LedTests
{
    /// <summary>
    /// Checks whether a fresh control starts in the unknown state, the state that paints the question mark.
    /// </summary>
    [TestMethod]
    public void ANewLedStartsInTheUnknownState()
    {
        using var led = new Led();

        Assert.AreEqual(EState.StateUnknown, led.State);
        Assert.IsFalse(led.BooleanState);
    }

    /// <summary>
    /// Checks whether a fresh control uses the documented defaults.
    /// </summary>
    [TestMethod]
    public void ANewLedUsesTheDocumentedDefaults()
    {
        using var led = new Led();

        Assert.AreEqual(EColor.Red, led.LedColor);
        Assert.AreEqual(EShape.Circle, led.Shape);
        Assert.AreEqual(ECaptionPosition.Left, led.CaptionPosition);
        Assert.AreEqual(string.Empty, led.Caption);
        Assert.AreEqual("Arial", led.Font.Name);
        Assert.AreEqual(12f, led.Font.Size);
    }

    /// <summary>
    /// Checks whether writing the boolean state writes the state itself, the only property that is not backed by a
    /// field of its own.
    /// </summary>
    [TestMethod]
    public void TheBooleanStateWritesTheState()
    {
        using var led = new Led();

        led.BooleanState = true;
        Assert.AreEqual(EState.StateOn, led.State);

        led.BooleanState = false;
        Assert.AreEqual(EState.StateOff, led.State);
    }

    /// <summary>
    /// Checks whether the boolean state is true for the on state only, the unknown state is false as well.
    /// </summary>
    [TestMethod]
    public void TheBooleanStateIsTrueForTheOnStateOnly()
    {
        using var led = new Led();

        led.State = EState.StateOn;
        Assert.IsTrue(led.BooleanState);

        led.State = EState.StateOff;
        Assert.IsFalse(led.BooleanState);

        led.State = EState.StateUnknown;
        Assert.IsFalse(led.BooleanState);
    }

    /// <summary>
    /// Checks whether every property returns what was written into it.
    /// </summary>
    [TestMethod]
    public void ThePropertiesReturnWhatWasWritten()
    {
        using var font = new Font("Tahoma", 8f);
        using var led = new Led
        {
            Caption = "Connected",
            CaptionPosition = ECaptionPosition.Right,
            Font = font,
            LedColor = EColor.Blue,
            Shape = EShape.Rectangle,
            State = EState.StateOn
        };

        Assert.AreEqual("Connected", led.Caption);
        Assert.AreEqual(ECaptionPosition.Right, led.CaptionPosition);
        Assert.AreSame(font, led.Font);
        Assert.AreEqual(EColor.Blue, led.LedColor);
        Assert.AreEqual(EShape.Rectangle, led.Shape);
        Assert.AreEqual(EState.StateOn, led.State);
    }

    /// <summary>
    /// Checks whether the font property hides the one of the base class instead of overriding it. Anything that
    /// reads the font through a <see cref="Control"/> reference gets the base property, not the one of the control.
    /// </summary>
    [TestMethod]
    public void TheFontPropertyHidesTheBaseProperty()
    {
        using var font = new Font("Tahoma", 8f);
        using var led = new Led
        {
            Font = font
        };

        Control control = led;

        Assert.AreSame(font, led.Font);
        Assert.AreNotSame(font, control.Font);
    }

    /// <summary>
    /// Checks the numeric values of the states. They are neither in the order the members are written nor
    /// consecutive, so a cast from an integer hits the off state far more easily than the other two. The on state
    /// is negative, which is why it comes last here: <see cref="Enum.GetValues{TEnum}"/> sorts by the unsigned
    /// value.
    /// </summary>
    [TestMethod]
    public void TheStateValuesAreHandPicked()
    {
        var states = Enum.GetValues<EState>().ToList();
        var values = states.Select(state => Convert.ToInt32(state)).ToList();

        CollectionAssert.AreEqual(new List<EState> { EState.StateOff, EState.StateUnknown, EState.StateOn }, states);
        CollectionAssert.AreEqual(new List<int> { 0, 99, -1 }, values);
    }

    /// <summary>
    /// Checks whether the control still points at its own designer, which is what puts the action list into the
    /// smart tag panel of Visual Studio. The attributes are read without inheritance, because the base class
    /// carries designer attributes of its own.
    /// </summary>
    [TestMethod]
    public void TheControlDeclaresItsOwnDesigner()
    {
        var designerAttributes = typeof(Led)
            .GetCustomAttributes(typeof(DesignerAttribute), false)
            .Cast<DesignerAttribute>()
            .ToList();

        Assert.AreEqual(1, designerAttributes.Count);
        StringAssert.Contains(designerAttributes[0].DesignerTypeName, "ControlTest.LedDesigner");
    }
}
