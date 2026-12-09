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
            Monitor.Log("[ConfigCache] Re-registering GMCM after locale change using the active in-memory configuration.", LogLevel.Trace);
            GenericModConfigMenu.Register(ModManifest, helper, Monitor, () => ActiveConfig, SetActiveConfig);
        }

        helper.Events.GameLoop.GameLaunched += (_, _) =>
        {
            long started = RuntimeDiagnostics.Start(RuntimeDiagnostics.IsEnabled(Monitor));
            ActiveConfig = RuntimeDiagnostics.ReadConfig<ModConfig>(helper, Monitor, "GameLaunched");
            RuntimeDiagnostics.LogConfigState(ActiveConfig, Monitor, "GameLaunched.BeforeNormalize");
            ActiveConfig.NormalizeMachineConfig(Monitor);
            RuntimeDiagnostics.LogConfigState(ActiveConfig, Monitor, "GameLaunched.AfterNormalize");
            RuntimeDiagnostics.WriteConfig(helper, Monitor, ActiveConfig, "GameLaunched");
            RuntimeDiagnostics.LogConfigCacheEvent(Monitor, "Initialized", ActiveConfig, "source=SMAPI.ReadConfig");
            Monitor.Log($"[ConfigCache] Initialization completed elapsedMs={RuntimeDiagnostics.ElapsedMilliseconds(started, RuntimeDiagnostics.IsEnabled(Monitor)):F3}.", LogLevel.Trace);
            GenericModConfigMenu.Register(ModManifest, helper, Monitor, () => ActiveConfig, SetActiveConfig);
        };

        helper.Events.GameLoop.DayStarted += (_, _) =>
            GetActiveConfig("DayStarted").ConfigureAllMachines(Monitor);

        helper.Events.GameLoop.TimeChanged += (_, _) =>
            GetActiveConfig("TimeChanged").ConfigureAllMachines(Monitor);
    }

    internal ModConfig GetActiveConfig(string caller)
    {
        RuntimeDiagnostics.LogConfigAccess(Monitor, ActiveConfig, caller);
        return ActiveConfig;
    }

    internal void SetActiveConfig(ModConfig config, string caller)
    {
        var previous = ActiveConfig;
        ActiveConfig = config;
        RuntimeDiagnostics.LogConfigCacheEvent(
            Monitor,
            "ReferenceReplaced",
            ActiveConfig,
            $"caller={caller} previousInstance={RuntimeDiagnostics.GetInstanceId(previous)}");
    }
}
