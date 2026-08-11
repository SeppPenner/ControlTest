// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LedActionListTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="LedActionList" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace ControlTest.Tests;

/// <summary>
/// A class to test the <see cref="LedActionList"/> class, the smart tag panel of the control in the Visual Studio
/// designer.
/// </summary>
[TestClass]
public class LedActionListTests
{
    /// <summary>
    /// Checks whether every offered property item names a property that exists on the action list. An item that
    /// names a property nobody has is dead, the designer cannot show it and cannot write it.
    /// </summary>
    [TestMethod]
    public void EveryActionItemNamesAnExistingProperty()
    {
        using var led = new Led();
        var actionList = new LedActionList(led);

        foreach (var actionItem in actionList.GetSortedActionItems().OfType<DesignerActionPropertyItem>())
        {
            Assert.IsNotNull(
                typeof(LedActionList).GetProperty(actionItem.MemberName),
                $"The action list offers {actionItem.MemberName}, but has no such property.");
        }
    }

    /// <summary>
    /// Checks whether the action list offers the heading and one item per property of the control.
    /// </summary>
    [TestMethod]
    public void TheActionListOffersTheHeadingAndEveryProperty()
    {
        using var led = new Led();
        var actionList = new LedActionList(led);

        var actionItems = actionList.GetSortedActionItems();
        var propertyNames = actionItems.OfType<DesignerActionPropertyItem>().Select(item => item.MemberName).ToList();

        Assert.AreEqual(1, actionItems.OfType<DesignerActionHeaderItem>().Count());
        CollectionAssert.AreEquivalent(
            new List<string> { "Caption", "CaptionPosition", "Font", "LedColor", "State", "Shape", "BooleanState" },
            propertyNames);
    }

    /// <summary>
    /// Checks whether writing through the action list reaches the control.
    /// </summary>
    [TestMethod]
    public void TheActionListWritesThroughToTheControl()
    {
        using var font = new Font("Tahoma", 8f);
        using var led = new Led();
        var actionList = new LedActionList(led)
        {
            Caption = "Connected",
            CaptionPosition = ECaptionPosition.Right,
            Font = font,
            LedColor = EColor.Green,
            Shape = EShape.Rectangle,
            State = EState.StateOn
        };

        Assert.AreEqual("Connected", led.Caption);
        Assert.AreEqual(ECaptionPosition.Right, led.CaptionPosition);
        Assert.AreSame(font, led.Font);
        Assert.AreEqual(EColor.Green, led.LedColor);
        Assert.AreEqual(EShape.Rectangle, led.Shape);
        Assert.AreEqual(EState.StateOn, led.State);
        Assert.IsTrue(actionList.BooleanState);
    }

    /// <summary>
    /// Checks whether the action list reads from the control it was built for.
    /// </summary>
    [TestMethod]
    public void TheActionListReadsFromTheControl()
    {
        using var led = new Led
        {
            Caption = "Disconnected",
            LedColor = EColor.Yellow,
            State = EState.StateOff
        };

        var actionList = new LedActionList(led);

        Assert.AreEqual("Disconnected", actionList.Caption);
        Assert.AreEqual(EColor.Yellow, actionList.LedColor);
        Assert.AreEqual(EState.StateOff, actionList.State);
        Assert.IsFalse(actionList.BooleanState);
    }
}
