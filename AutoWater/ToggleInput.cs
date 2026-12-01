namespace StephHoel.AutoWater;

internal static class ToggleInput
{
    public static bool TryToggle(
        bool isConfiguredButton,
        bool isWorldReady,
        bool isMainPlayer,
        bool isEventActive,
        bool hasActiveMenu,
        bool isChatActive,
        bool hasTextInput,
        bool currentState,
        out bool newState)
    {
        newState = currentState;

        if (!isConfiguredButton
            || !isWorldReady
            || !isMainPlayer
            || isEventActive
            || hasActiveMenu
            || isChatActive
            || hasTextInput)
        {
            return false;
        }

        newState = !currentState;
        return true;
    }
}
