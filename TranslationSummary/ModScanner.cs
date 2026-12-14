using System.Text.RegularExpressions;
using Newtonsoft.Json;
using TranslationSummary.Enums;

namespace TranslationSummary;

public class ModScanner
{
    private static readonly Regex TodoPattern = new(
        @"//[ \t]*TODO\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static ModFolder[] GetModFolders(string solutionFolder, Dictionary<string, string> renameMods)
    {
        var i18nDirs = new DirectoryInfo(solutionFolder).GetFiles("default.json", SearchOption.AllDirectories)
            .Select(file => file.Directory!)
            .Where(directory => directory.Name == "i18n")
            .OrderByDescending(directory => directory.FullName, StringComparer.OrdinalIgnoreCase)
            .ThenByDescending(directory => directory.FullName, StringComparer.Ordinal)
            .ToArray();

        var folders = new List<ModFolder>();
        ModFolder? folder = null;

        foreach (var directory in i18nDirs)
        {
            var modDirectory = directory.Parent!;
            string relativePath = Path.GetRelativePath(solutionFolder, modDirectory.FullName);

            if (folder is null || !relativePath.StartsWith(
                    folder.RelativePath + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase))
            {
                if (folder is not null)
                    folders.Add(folder);

                FileInfo? manifestFile = modDirectory.GetFiles("manifest.json")
                    .OrderBy(file => file.Name, StringComparer.Ordinal)
                    .FirstOrDefault();

                if (manifestFile is null)
                {
                    folder = null;
                    continue;
                }

                Manifest manifest = JsonConvert.DeserializeObject<Manifest>(
                    File.ReadAllText(manifestFile.FullName))
                    ?? throw new JsonSerializationException($"Invalid manifest: {manifestFile.FullName}");

                string modName = manifest.UniqueId is not null
                    ? renameMods.GetValueOrDefault(manifest.UniqueId) ?? manifest.Name
                    : manifest.Name;

                folder = new ModFolder(modDirectory, relativePath, modName);
            }

            folder.TranslationDirs.Add(directory);
        }

        if (folder is not null)
            folders.Add(folder);

        return folders
            .Where(item => !ShouldIgnore(item.RelativePath))
            .OrderBy(item => item.ModName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.ModName, StringComparer.Ordinal)
            .ThenBy(item => item.RelativePath, StringComparer.Ordinal)
            .ToArray();
    }

    public static void PopulateTranslationStatus(ModFolder[] modFolders, Dictionary<string, ModLanguage> languages)
    {
        foreach (var folder in modFolders)
        {
            folder.TranslationStatus.Clear();
            folder.Warnings.Clear();
            PopulateTranslationStatusEnum(folder);
        }

        var knownLocales = GetKnownLocales(modFolders, languages);
        foreach (var folder in modFolders)
        {
            foreach (var entry in folder.TranslationStatus.Values)
            {
                foreach (var locale in knownLocales)
                    entry.TryAdd(locale, TranslationStatusEnum.Missing);
            }
        }
    }

    private static void PopulateTranslationStatusEnum(ModFolder modFolder)
    {
        foreach (DirectoryInfo directory in modFolder.TranslationDirs
                     .OrderBy(item => item.FullName, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(item => item.FullName, StringComparer.Ordinal))
        {
            string directoryRelativePath = Path.GetRelativePath(modFolder.ModDir.FullName, directory.FullName);
            var statuses = modFolder.TranslationStatus[directoryRelativePath] = new();
            var defaultKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            FileInfo? defaultFile = directory.GetFiles("default.json").FirstOrDefault();
            bool defaultIsValid = defaultFile is not null;

            if (defaultFile is null)
            {
                modFolder.Warnings.Add($"[{directoryRelativePath}/default.json] Default translation file is missing.");
            }
            else
            {
                try
                {
                    var defaultTranslations = JsonConvert.DeserializeObject<Dictionary<string, string>>(
                        File.ReadAllText(defaultFile.FullName))
                        ?? throw new JsonSerializationException("The JSON root must be an object.");

                    foreach (var key in defaultTranslations.Keys)
                        defaultKeys.Add(key);
                }
                catch (JsonReaderException exception)
                {
                    defaultIsValid = false;
                    modFolder.Warnings.Add(FormatJsonWarning(directoryRelativePath, "default.json", exception));
                }
                catch (JsonException exception)
                {
                    defaultIsValid = false;
                    modFolder.Warnings.Add($"[{directoryRelativePath}/default.json] Invalid JSON: {exception.Message}");
                }
            }

            foreach (FileInfo file in directory.GetFiles()
                         .Where(item => string.Equals(item.Extension, ".json", StringComparison.OrdinalIgnoreCase))
                         .OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
                         .ThenBy(item => item.Name, StringComparer.Ordinal))
            {
                if (string.Equals(file.Name, "default.json", StringComparison.OrdinalIgnoreCase))
                    continue;

                string locale = Path.GetFileNameWithoutExtension(file.Name);
                try
                {
                    string fileContent = File.ReadAllText(file.FullName);
                    var translations = JsonConvert.DeserializeObject<Dictionary<string, string>>(fileContent)
                        ?? throw new JsonSerializationException("The JSON root must be an object.");
                    var keys = new HashSet<string>(translations.Keys, StringComparer.OrdinalIgnoreCase);
                    bool hasMissingKeys = defaultKeys.Any(key => !keys.Contains(key));
                    bool hasExtraKeys = keys.Any(key => !defaultKeys.Contains(key));
                    bool hasTodo = TodoPattern.IsMatch(fileContent);

                    statuses[locale] = !defaultIsValid || hasMissingKeys || hasExtraKeys || hasTodo
                        ? TranslationStatusEnum.Incomplete
                        : TranslationStatusEnum.Complete;
                }
                catch (JsonReaderException exception)
                {
                    statuses[locale] = TranslationStatusEnum.Incomplete;
                    modFolder.Warnings.Add(FormatJsonWarning(directoryRelativePath, file.Name, exception));
                }
                catch (JsonException exception)
                {
                    statuses[locale] = TranslationStatusEnum.Incomplete;
                    modFolder.Warnings.Add($"[{directoryRelativePath}/{file.Name}] Invalid JSON: {exception.Message}");
                }
            }
        }
    }

    private static string FormatJsonWarning(string directory, string fileName, JsonReaderException exception)
    {
        return $"[{directory}/{fileName}({exception.LineNumber},{exception.LinePosition})] Invalid JSON: {exception.Message}";
    }

    private static HashSet<string> GetKnownLocales(
        ModFolder[] folders,
        Dictionary<string, ModLanguage> languages)
    {
        var knownLocales = new HashSet<string>(
            languages.Where(item => item.Value.Required).Select(item => item.Key),
            StringComparer.OrdinalIgnoreCase);

        foreach (var locale in folders.SelectMany(folder =>
                     folder.TranslationStatus.Values.SelectMany(statuses => statuses.Keys)))
        {
            knownLocales.Add(locale);
        }

        return knownLocales;
    }

    private static bool ShouldIgnore(string relativePath)
    {
        if (Constants.IgnoreRelativePaths.Any(ignorePath =>
                relativePath == ignorePath
                || relativePath.StartsWith(ignorePath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        return Constants.IgnorePathSubstrings.Any(ignoreSubstring =>
            relativePath.Contains(ignoreSubstring, StringComparison.OrdinalIgnoreCase));
    }
}