using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StephHoel.ConfigureMachineSpeed.Config;
using Utils;

namespace StephHoel.ConfigureMachineSpeed;

public class ModEntry : Mod
{
    internal static ModEntry? Instance;
    internal ModConfig ActiveConfig { get; private set; } = new();
    private static readonly object PatchSync = new();
    private static bool patchesApplied;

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
                    try { harmony.UnpatchAll(ModManifest.UniqueID); }
                    catch (Exception rollbackException)
                    {
                        Monitor.Log($"Failed to roll back partially applied Harmony patches for {ModManifest.UniqueID}: {rollbackException}", LogLevel.Error);
                    }
                    Monitor.Log($"Failed to apply Harmony patches for {ModManifest.UniqueID}. The mod will continue loading without its patches: {ex}", LogLevel.Error);
                }
            }
        }

        bool localeRegistrationPending = false;
        helper.Events.Content.LocaleChanged += (_, _) =>
        {
            if (localeRegistrationPending) return;
            localeRegistrationPending = true;
            helper.Events.GameLoop.UpdateTicked += RegisterConfigMenuAfterLocaleChanged;
        };

        void RegisterConfigMenuAfterLocaleChanged(object? sender, UpdateTickedEventArgs e)
        {
            helper.Events.GameLoop.UpdateTicked -= RegisterConfigMenuAfterLocaleChanged;
            localeRegistrationPending = false;
            GenericModConfigMenu.Register(ModManifest, helper, Monitor, () => ActiveConfig, SetActiveConfig);
        }

        helper.Events.GameLoop.GameLaunched += (_, _) =>
        {
            ActiveConfig = helper.ReadConfig<ModConfig>();
            ActiveConfig.NormalizeMachineConfig(Monitor);
            Machines.LogMachineBaseTimes(Monitor);
            helper.WriteConfig(ActiveConfig);
            GenericModConfigMenu.Register(ModManifest, helper, Monitor, () => ActiveConfig, SetActiveConfig);
        };

        helper.Events.GameLoop.DayStarted += (_, _) =>
            GetActiveConfig().ConfigureAllMachines(Monitor);

        helper.Events.GameLoop.TimeChanged += (_, _) =>
            GetActiveConfig().ConfigureAllMachines(Monitor);
    }

    internal ModConfig GetActiveConfig() => ActiveConfig;

    internal void SetActiveConfig(ModConfig config) => ActiveConfig = config;
}
