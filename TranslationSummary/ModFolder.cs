using TranslationSummary.Enums;

namespace TranslationSummary;

public record ModFolder(DirectoryInfo ModDir, string RelativePath, string ModName)
{
    public List<DirectoryInfo> TranslationDirs { get; } = new();
    public Dictionary<string, Dictionary<string, TranslationStatusEnum>> TranslationStatus { get; } = new();
    public Dictionary<string, TranslationDirectoryStatusEnum> TranslationDirectoryStatuses { get; } = new();
    public HashSet<string> Warnings { get; } = new();

    public bool HasTranslationSupport =>
        TranslationDirs.Count > 0 || TranslationStatus.Count > 0 || TranslationDirectoryStatuses.Count > 0;

    public IDictionary<string, TranslationStatusEnum> GetStatusForLocale(string locale)
    {
        Dictionary<string, TranslationStatusEnum> result = new();

        foreach ((string relativePath, IDictionary<string, TranslationStatusEnum> statuses) in TranslationStatus
                     .OrderBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(item => item.Key, StringComparer.Ordinal))
        {
            result[relativePath] = statuses.TryGetValue(locale, out TranslationStatusEnum status)
                ? status
                : TranslationStatusEnum.Missing;
        }

        return result;
    }
}

public record ModLanguage(string Name, bool Required = true, string? Url = null);

public record Manifest(string? UniqueId, string Name);
