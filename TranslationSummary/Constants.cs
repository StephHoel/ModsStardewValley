namespace TranslationSummary;

public class Constants
{
    public static readonly string[] IgnoreRelativePaths = new[] { "_archived", "_Archived", "TestDataLayersMod" };

    public static readonly string[] IgnorePathSubstrings = new[] {
        Path.Combine("bin", "Debug"),
        Path.Combine("bin", "Release")
    };

    public static readonly Dictionary<string, string> RenameMods = new()
    {
        ["Pathoschild.CentralStation.Content"] = "Central Station"
    };

    public static readonly Dictionary<string, ModLanguage> Languages = new(StringComparer.OrdinalIgnoreCase)
    {
        ["de"] = new ModLanguage("German"),
        ["es"] = new ModLanguage("Spanish"),
        ["fr"] = new ModLanguage("French"),
        ["hu"] = new ModLanguage("Hungarian"),
        ["it"] = new ModLanguage("Italian"),
        ["ja"] = new ModLanguage("Japanese"),
        ["ko"] = new ModLanguage("Korean"),
        ["pt"] = new ModLanguage("Portuguese"),
        ["ru"] = new ModLanguage("Russian"),
        ["tr"] = new ModLanguage("Turkish"),
        ["zh"] = new ModLanguage("Chinese"),
        ["pl"] = new ModLanguage("Polish", Required: false, Url: "https://www.nexusmods.com/stardewvalley/mods/3616"),
        ["th"] = new ModLanguage("Thai", Required: false, Url: "https://www.nexusmods.com/stardewvalley/mods/7052"),
        ["uk"] = new ModLanguage("Ukrainian", Required: false, Url: "https://www.nexusmods.com/stardewvalley/mods/8427"),
        ["vi"] = new ModLanguage("Vietnamese", Required: false, Url: "https://www.nexusmods.com/stardewvalley/mods/24371")
    };
}
