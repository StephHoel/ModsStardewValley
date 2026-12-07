using HarmonyLib;
using StardewModdingAPI;
using StephHoel.ConfigureMachineSpeed.Config;
using Utils;

namespace StephHoel.ConfigureMachineSpeed;

public class ModEntry : Mod
{
    internal static ModEntry? Instance;
    private static readonly object PatchSync = new();
    private static bool patchesApplied;
    private readonly GmcmRegistrationState gmcmRegistration = new();

    public override void Entry(IModHelper helper)
    {
        I18n.Init(helper.Translation);
        FileUtils.RemoveObsoleteFiles(helper, Monitor);

        Instance = this;

        lock (PatchSync)
        {
            if (!patchesApplied)
            {
                var harmony = new Harmony(ModManifest.UniqueID);

                try
                {
                    harmony.PatchAll();
                    patchesApplied = true;
                    Monitor.Log($"Harmony patches applied successfully for {ModManifest.UniqueID}.", LogLevel.Trace);
                }
                catch (Exception ex)
                {
                    try
                    {
                        harmony.UnpatchAll(ModManifest.UniqueID);
                    }
                    catch (Exception rollbackException)
                    {
                        Monitor.Log(
                            $"Failed to roll back partially applied Harmony patches for {ModManifest.UniqueID}: {rollbackException}",
                            LogLevel.Error);
                    }

                    Monitor.Log(
                        $"Failed to apply Harmony patches for {ModManifest.UniqueID}. The mod will continue loading without its patches: {ex}",
                        LogLevel.Error);
                }
            }
        }

        helper.Events.GameLoop.GameLaunched += (_, _) =>
        {
            var config = helper.ReadConfig<ModConfig>();
            config.NormalizeMachineConfig(Monitor);
            config.Machines = config.Machines.OrderByMachineName(Monitor);
            helper.WriteConfig(config);

            gmcmRegistration.TryRegister(() => GenericModConfigMenu.Register(ModManifest, helper, Monitor));
        };

        helper.Events.Display.RenderedActiveMenu += (_, _) =>
            gmcmRegistration.TryRegister(() => GenericModConfigMenu.Register(ModManifest, helper, Monitor));

        helper.Events.Content.LocaleChanged += (_, _) =>
            gmcmRegistration.Refresh(() => GenericModConfigMenu.Register(ModManifest, helper, Monitor));

        helper.Events.GameLoop.DayStarted += (_, _) =>
        {
            helper.ReadConfig<ModConfig>().ConfigureAllMachines(Monitor);
        };

        helper.Events.GameLoop.TimeChanged += (_, _)
            => helper.ReadConfig<ModConfig>().ConfigureAllMachines(Monitor);
    }
}
