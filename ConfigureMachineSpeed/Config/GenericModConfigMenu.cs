using StardewModdingAPI;

namespace StephHoel.ConfigureMachineSpeed.Config;

public class GenericModConfigMenu
{
    public static void Register(
        IManifest manifest,
        IModHelper helper,
        IMonitor monitor,
        Func<ModConfig> getConfig,
        Action<ModConfig> setConfig)
    {
        var configMenu = helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
        if (configMenu is null)
        {
            monitor.Log("[GMCM] API not found; keeping the in-memory configuration active.", LogLevel.Trace);
            return;
        }

        var config = getConfig();
        configMenu.Unregister(manifest);

        configMenu.Register(
            mod: manifest,
            reset: () =>
            {
                config = new ModConfig();
                setConfig(config);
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
                setValue: val => machine.Time = val,
                min: 10,
                max: 200);
        }
    }

    private static void SaveMod(
        IModHelper helper,
        IMonitor monitor,
        ModConfig config,
        Action<ModConfig> setConfig)
    {
        config.NormalizeMachineConfig(monitor);
        setConfig(config);
        helper.WriteConfig(config);
    }
}
