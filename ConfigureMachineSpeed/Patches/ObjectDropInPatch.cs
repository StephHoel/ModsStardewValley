using HarmonyLib;
using StardewValley;
using StardewValley.Objects;
using StephHoel.ConfigureMachineSpeed.Config;

namespace StephHoel.ConfigureMachineSpeed.Patches;

[HarmonyPatch(typeof(StardewValley.Object), nameof(StardewValley.Object.performObjectDropInAction))]
public static class ObjectDropInPatch
{
    public static void Postfix(StardewValley.Object __instance, Item dropInItem, bool probe, Farmer who, bool __result)
    {
        if (__instance is Cask cask && !probe && cask.heldObject.Value is null)
        {
            cask.ResetMachine();
            return;
        }

        if (probe
            || !__result
            || !__instance.bigCraftable.Value
            || dropInItem == null
            || __instance.Location == null)
            return;

        bool timerMayNotBeInitialized = __instance.QualifiedItemId.IsTimerInitializedByDropIn();

        __instance.ConfigureOneMachine(
            RuntimeDiagnostics.ReadConfig<ModConfig>(
                ModEntry.Instance!.Helper, ModEntry.Instance.Monitor, "ObjectDropInPatch"),
            ModEntry.Instance.Monitor,
            forceConfiguredTimeWhenTimerMissing: timerMayNotBeInitialized);
    }
}
