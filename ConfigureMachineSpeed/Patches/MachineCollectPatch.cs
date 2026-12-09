using HarmonyLib;
using StardewValley.Objects;
using StephHoel.ConfigureMachineSpeed.Config;
using Object = StardewValley.Object;

namespace StephHoel.ConfigureMachineSpeed.Patches;

[HarmonyPatch(typeof(Object), nameof(Object.checkForAction))]
public static class MachineCollectPatch
{
    public static void Prefix(Object __instance, out CaskActionState __state)
    {
        __state = __instance is Cask cask
            ? CaskActionState.Capture(
                isCask: true,
                wasReady: cask.readyForHarvest.Value,
                hadHeldObject: cask.heldObject.Value is not null)
            : default;
    }

    public static void Postfix(Object __instance, bool __result, CaskActionState __state)
    {
        if (__instance is Cask cask
            && __state.ShouldResetMachine(
                isReady: cask.readyForHarvest.Value,
                hasHeldObject: cask.heldObject.Value is not null))
        {
            cask.ResetMachine();
        }

        if (!__result)
            return;

        // Worm Bins and bait makers start a new cycle when their output is collected.
        if (__instance.QualifiedItemId.IsOutputCollectedMachine())
        {
            __instance.ConfigureOneMachine(
                RuntimeDiagnostics.ReadConfig<ModConfig>(
                    ModEntry.Instance!.Helper, ModEntry.Instance.Monitor, "MachineCollectPatch.OutputCollected"),
                ModEntry.Instance.Monitor,
                forceConfiguredTimeWhenTimerMissing: true);
            return;
        }

        if (__instance.MinutesUntilReady <= 1)
            return;

        if (__instance.QualifiedItemId.IsCrystalarium())
            __instance.ConfigureOneMachine(
                RuntimeDiagnostics.ReadConfig<ModConfig>(
                    ModEntry.Instance!.Helper, ModEntry.Instance.Monitor, "MachineCollectPatch.Crystalarium"),
                ModEntry.Instance.Monitor);
    }
}
