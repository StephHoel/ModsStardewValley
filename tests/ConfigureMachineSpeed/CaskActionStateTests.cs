using StephHoel.ConfigureMachineSpeed.Patches;
using Xunit;

namespace ModsStardewValley.Tests.ConfigureMachineSpeed;

public class CaskActionStateTests
{
    [Fact]
    public void ShouldResetMachine_WhenTwoCaskCallsAreInterleaved_UsesEachCallSnapshot()
    {
        var firstCall = CaskActionState.Capture(isCask: true, wasReady: true, hadHeldObject: true);
        var secondCall = CaskActionState.Capture(isCask: true, wasReady: false, hadHeldObject: false);

        Assert.True(firstCall.ShouldResetMachine(isReady: false, hasHeldObject: false));
        Assert.False(secondCall.ShouldResetMachine(isReady: false, hasHeldObject: false));
    }

    [Fact]
    public void ShouldResetMachine_WhenOnlyOneOfTwoCasksWasCollected_DoesNotLeakState()
    {
        var collectedCask = CaskActionState.Capture(isCask: true, wasReady: true, hadHeldObject: true);
        var untouchedCask = CaskActionState.Capture(isCask: true, wasReady: true, hadHeldObject: true);

        Assert.True(collectedCask.ShouldResetMachine(isReady: false, hasHeldObject: false));
        Assert.False(untouchedCask.ShouldResetMachine(isReady: true, hasHeldObject: true));
    }

    [Fact]
    public void ShouldResetMachine_WhenInstanceIsNotACask_ReturnsFalse()
    {
        var state = CaskActionState.Capture(isCask: false, wasReady: true, hadHeldObject: true);

        Assert.False(state.ShouldResetMachine(isReady: false, hasHeldObject: false));
    }

    [Theory]
    [InlineData(false, false, false, false)]
    [InlineData(false, false, false, true)]
    [InlineData(false, false, true, false)]
    [InlineData(false, false, true, true)]
    [InlineData(false, true, false, false)]
    [InlineData(false, true, false, true)]
    [InlineData(false, true, true, false)]
    [InlineData(false, true, true, true)]
    [InlineData(true, false, false, false)]
    [InlineData(true, false, false, true)]
    [InlineData(true, false, true, false)]
    [InlineData(true, false, true, true)]
    [InlineData(true, true, false, false)]
    [InlineData(true, true, false, true)]
    [InlineData(true, true, true, false)]
    [InlineData(true, true, true, true)]
    public void ShouldResetMachine_RequiresTheCompleteCollectionTransition(
        bool wasReady,
        bool hadHeldObject,
        bool isReady,
        bool hasHeldObject)
    {
        var state = CaskActionState.Capture(
            isCask: true,
            wasReady,
            hadHeldObject);

        var expected = wasReady && hadHeldObject && !isReady && !hasHeldObject;

        Assert.Equal(expected, state.ShouldResetMachine(isReady, hasHeldObject));
    }
}
