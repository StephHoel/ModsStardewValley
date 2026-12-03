namespace StephHoel.ConfigureMachineSpeed.Patches;

/// <summary>
/// Immutable snapshot of the Cask state captured before a machine action.
/// Each Harmony invocation receives its own snapshot through <c>__state</c>.
/// </summary>
public readonly record struct CaskActionState(bool WasCask, bool WasReady, bool HadHeldObject)
{
    public static CaskActionState Capture(bool isCask, bool wasReady, bool hadHeldObject)
    {
        return isCask ? new CaskActionState(true, wasReady, hadHeldObject) : default;
    }

    public bool ShouldResetMachine(bool isReady, bool hasHeldObject)
    {
        return WasCask
            && WasReady
            && !isReady
            && HadHeldObject
            && !hasHeldObject;
    }
}
