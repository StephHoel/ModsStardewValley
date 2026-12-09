using StardewModdingAPI;

namespace StephHoel.ConfigureMachineSpeed.Config;

public class GenericModConfigMenu
{
    public static void Register(
        IManifest manifest,
        IModHelper helper,
        IMonitor monitor
    )
    {
        // get Generic Mod Config Menu's API (if it's installed)
        var configMenu = helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
        if (configMenu is null)
        {
            // monitor.Log("[GenericModConfigMenu] GenericModConfigMenu not found", LogLevel.Trace);
            return;
        }

        monitor.Log("[GenericModConfigMenu] Registering options with GenericModConfigMenu", LogLevel.Trace);

        var config = RuntimeDiagnostics.ReadConfig<ModConfig>(helper, monitor, "GMCM.Register");

        configMenu.Unregister(manifest);

        // register mod
        configMenu.Register(
            mod: manifest,
            reset: () =>
            {
                config = new ModConfig();
                RuntimeDiagnostics.LogConfigState(config, monitor, "GMCM.Reset", "operation=reset-to-defaults");
            },
            save: () => SaveMod(helper, monitor, config)
        );

        configMenu.AddSectionTitle(
            mod: manifest,
            text: I18n.ConfigTitleGeneralOptions
        );

        // Machines
        foreach (var machine in config.Machines.OrderByMachineName(monitor).Where(m => !m.Id.IsMachineExcluded()).ToList())
        {
            configMenu.AddSectionTitle(
                mod: manifest,
                text: () => machine.Name ?? Machines.GetTranslation(machine.Id)
            );

            configMenu.AddNumberOption(
                mod: manifest,
                name: I18n.ConfigTimeName,
                getValue: () => machine.Time,
                setValue: val =>
                {
                    int previousTime = machine.Time;
                    long started = RuntimeDiagnostics.Start(RuntimeDiagnostics.IsEnabled(monitor));
                    machine.Time = val;
                    double elapsed = RuntimeDiagnostics.ElapsedMilliseconds(started, RuntimeDiagnostics.IsEnabled(monitor));
                    RuntimeDiagnostics.LogConfigState(
                        config,
                        monitor,
                        $"GMCM.SetTime:{machine.Id}",
                        $"machineId={machine.Id} oldTime={previousTime} newTime={val} elapsedMs={elapsed:F3}");
                },
                min: 10,
                max: 200
            );
        }
    }

    private static void SaveMod(IModHelper helper, IMonitor monitor, ModConfig config)
    {
        RuntimeDiagnostics.LogConfigState(config, monitor, "GMCM.Save.BeforeNormalize");
        long normalizeStarted = RuntimeDiagnostics.Start(RuntimeDiagnostics.IsEnabled(monitor));
        config.NormalizeMachineConfig();
        double normalizeElapsed = RuntimeDiagnostics.ElapsedMilliseconds(
            normalizeStarted,
            RuntimeDiagnostics.IsEnabled(monitor));
        RuntimeDiagnostics.LogConfigState(
            config,
            monitor,
            "GMCM.Save.AfterNormalize",
            $"normalizeElapsedMs={normalizeElapsed:F3}");

        RuntimeDiagnostics.WriteConfig(helper, monitor, config, "GMCM.Save");
    }
}
