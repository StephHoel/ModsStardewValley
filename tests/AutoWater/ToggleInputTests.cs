using StephHoel.AutoWater;
using Xunit;

namespace ModsStardewValley.Tests.AutoWater;

public class ToggleInputTests
{
    [Theory]
    [InlineData(false, true, true, false, false, false, false)]
    [InlineData(true, false, true, false, false, false, false)]
    [InlineData(true, true, false, false, false, false, false)]
    [InlineData(true, true, true, true, false, false, false)]
    [InlineData(true, true, true, false, true, false, false)]
    [InlineData(true, true, true, false, false, true, false)]
    [InlineData(true, true, true, false, false, false, true)]
    public void TryToggle_WhenInputIsBlocked_DoesNotChangeState(
        bool isConfiguredButton,
        bool isWorldReady,
        bool isMainPlayer,
        bool isEventActive,
        bool hasActiveMenu,
        bool isChatActive,
        bool hasTextInput)
    {
        const bool currentState = false;

        var toggled = ToggleInput.TryToggle(
            isConfiguredButton,
            isWorldReady,
            isMainPlayer,
            isEventActive,
            hasActiveMenu,
            isChatActive,
            hasTextInput,
            currentState,
            out var newState);

        Assert.False(toggled);
        Assert.Equal(currentState, newState);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void TryToggle_WhenInputIsAllowed_InvertsState(bool currentState, bool expectedState)
    {
        var toggled = ToggleInput.TryToggle(
            isConfiguredButton: true,
            isWorldReady: true,
            isMainPlayer: true,
            isEventActive: false,
            hasActiveMenu: false,
            isChatActive: false,
            hasTextInput: false,
            currentState,
            out var newState);

        Assert.True(toggled);
        Assert.Equal(expectedState, newState);
    }
}
