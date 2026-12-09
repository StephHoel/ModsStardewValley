using StardewModdingAPI;

namespace StephHoel.ConfigureMachineSpeed.Config;

public class GenericModConfigMenu
{
    public static void Register(
        IManifest manifest,
        IModHelper helper,
        IMonitor monitor,
        Func<ModConfig> getConfig,
        Action<ModConfig, string> setConfig)
    {
        var configMenu = helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
        if (configMenu is null)
        {
            monitor.Log("[GMCM] API not found; keeping the in-memory configuration active.", LogLevel.Trace);
            return;
        }

        long registerStarted = RuntimeDiagnostics.Start(RuntimeDiagnostics.IsEnabled(monitor));
        var config = getConfig();
        RuntimeDiagnostics.LogConfigCacheEvent(monitor, "GMCM.Register.Begin", config, "operation=unregister-and-register");
        configMenu.Unregister(manifest);

        configMenu.Register(
            mod: manifest,
            reset: () =>
            {
                var previous = config;
                config = new ModConfig();
                RuntimeDiagnostics.LogConfigState(config, monitor, "GMCM.Reset.BeforeSave", "operation=reset-to-defaults");
                setConfig(config, "GMCM.Reset");
                RuntimeDiagnostics.LogConfigCacheEvent(
                    monitor, "GMCM.Reset.Completed", config,
                    $"previousInstance={RuntimeDiagnostics.GetInstanceId(previous)}");
            },
            save: () => SaveMod(helper, monitor, config, setConfig)
        );

        configMenu.AddSectionTitle(mod: manifest, text: I18n.ConfigTitleGeneralOptions);

        foreach (var machine in config.Machines.OrderByMachineName(monitor).Where(m => !m.Id.IsMachineExcluded()).ToList())
        {
            configMenu.AddSectionTitle(
                mod: manifest,
                text: () => machine.Name ?? Machines.GetTranslation(machine.Id));

            configMenu.AddNumberOption(
                mod: manifest,
                name: I18n.ConfigTimeName,
                getValue: () => machine.Time,
                setValue: val =>
                {
                    int previousTime = machine.Time;
                    long started = RuntimeDiagnostics.Start(RuntimeDiagnostics.IsEnabled(monitor));
                    machine.Time = val;
                    RuntimeDiagnostics.LogConfigState(
                        config,
                        monitor,
                        $"GMCM.SetTime:{machine.Id}",
                        $"machineId={machine.Id} oldTime={previousTime} newTime={val} elapsedMs={RuntimeDiagnostics.ElapsedMilliseconds(started, RuntimeDiagnostics.IsEnabled(monitor)):F3}");
                },
                min: 10,
                max: 200);
        }

        RuntimeDiagnostics.LogConfigCacheEvent(
            monitor, "GMCM.Register.Completed", config,
            $"registeredMachines={config.Machines.Length} elapsedMs={RuntimeDiagnostics.ElapsedMilliseconds(registerStarted, RuntimeDiagnostics.IsEnabled(monitor)):F3}");
    }

    private static void SaveMod(
        IModHelper helper,
        IMonitor monitor,
        ModConfig config,
        Action<ModConfig, string> setConfig)
    {
        RuntimeDiagnostics.LogConfigState(config, monitor, "GMCM.Save.BeforeNormalize");
        long normalizeStarted = RuntimeDiagnostics.Start(RuntimeDiagnostics.IsEnabled(monitor));
        config.NormalizeMachineConfig(monitor);
        double normalizeElapsed = RuntimeDiagnostics.ElapsedMilliseconds(normalizeStarted, RuntimeDiagnostics.IsEnabled(monitor));
        RuntimeDiagnostics.LogConfigState(
            config, monitor, "GMCM.Save.AfterNormalize",
            $"normalizeElapsedMs={normalizeElapsed:F3}");

        setConfig(config, "GMCM.Save");
        RuntimeDiagnostics.WriteConfig(helper, monitor, config, "GMCM.Save");
        RuntimeDiagnostics.LogConfigCacheEvent(monitor, "GMCM.Save.Completed", config, "persisted=true");
    }
}
