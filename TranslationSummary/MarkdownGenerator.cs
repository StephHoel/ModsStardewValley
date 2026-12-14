using System.Data;
using System.Text;
using TranslationSummary.Enums;

namespace TranslationSummary;

public class MarkdownGenerator
{
    public static string GenerateManagedSection(
        ModFolder[] modFolders,
        TranslationValidationResult validation)
    {
        ArgumentNullException.ThrowIfNull(modFolders);
        ArgumentNullException.ThrowIfNull(validation);

        var builder = new StringBuilder();
        var warnings = WarningCollector.Collect(modFolders).ToArray();

        if (warnings.Length > 0)
            builder.Append(GenerateWarnings(warnings));

        builder.Append(GenerateDiagnostics(
            validation.Diagnostics.Where(item => item.Severity == TranslationDiagnosticSeverity.Error)));
        builder.Append(GenerateSummary(modFolders));

        return builder.ToString().Trim('\r', '\n');
    }

    public static string GenerateSummary(ModFolder[] modFolders)
    {
        ArgumentNullException.ThrowIfNull(modFolders);

        ModFolder[] mods = modFolders
            .OrderBy(item => item.ModName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.ModName, StringComparer.Ordinal)
            .ThenBy(item => item.RelativePath, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.RelativePath, StringComparer.Ordinal)
            .ToArray();

        var languages = Constants.Languages;
        var locales = GetKnownLocales(mods)
            .Select(locale =>
            {
                var metadata = languages.TryGetValue(locale, out var language) ? language : null;
                return (Locale: locale, Metadata: metadata);
            })
            .OrderBy(item => item.Metadata?.Name ?? item.Locale, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.Locale, StringComparer.Ordinal)
            .ToArray();

        var builder = new StringBuilder();

        builder.AppendLine("## Translating the mods");
        builder.AppendLine();
        builder.AppendLine("The mods can be translated into any language supported by the game, and SMAPI will automatically use the right translations.");
        builder.AppendLine();
        builder.AppendLine("Contributions are welcome! See [Modding:Translations](https://stardewvalleywiki.com/Modding:Translations) on the wiki for help contributing translations.");
        builder.AppendLine();
        builder.AppendLine("(❑ = untranslated, ↻ = partly translated, ✓ = fully translated, ⚠ = invalid, — = no translation support)");
        builder.AppendLine();

        DataTable table = new();
        table.Columns.Add("&nbsp;");

        if (locales.Length == 0)
        {
            table.Columns.Add("Translation support");

            foreach (ModFolder mod in mods)
                table.Rows.Add(mod.ModName, RenderModSupportCell(mod));
        }
        else
        {
            TableStyleEnum style = locales.Length > mods.Length
                ? TableStyleEnum.RowPerLocale
                : TableStyleEnum.RowPerMod;

            if (style == TableStyleEnum.RowPerLocale)
            {
                foreach (var mod in mods)
                    table.Columns.Add(mod.ModName);

                foreach (var locale in locales)
                {
                    string[] row = new string[mods.Length + 1];
                    row[0] = RenderLocaleCell(locale.Locale, locale.Metadata);

                    for (int index = 0; index < mods.Length; index++)
                        row[index + 1] = RenderStatusCell(mods[index], locale.Locale);

                    table.Rows.Add(row);
                }
            }
            else
            {
                foreach (var locale in locales)
                    table.Columns.Add(RenderLocaleCell(locale.Locale, locale.Metadata));

                foreach (var mod in mods)
                {
                    string[] row = new string[locales.Length + 1];
                    row[0] = mod.ModName;

                    for (int index = 0; index < locales.Length; index++)
                        row[index + 1] = RenderStatusCell(mod, locales[index].Locale);

                    table.Rows.Add(row);
                }
            }
        }

        builder.AppendLine(ToMarkdownTable(table));

        foreach (var link in locales.Select(item => item.Metadata).Where(item => item?.Url is not null))
            builder.AppendLine($"[{link!.Name}]: {link.Url}");

        return builder.ToString();
    }

    public static string GenerateDiagnostics(IEnumerable<TranslationDiagnostic> diagnostics)
    {
        var items = diagnostics.ToArray();
        if (items.Length == 0)
            return string.Empty;

        var builder = new StringBuilder();
        builder.AppendLine("\n## Translation validation\n");

        foreach (var diagnostic in items)
            builder.AppendLine($"- {diagnostic}");

        builder.AppendLine();
        return builder.ToString();
    }

    public static string GenerateWarnings(IEnumerable<(string ModName, string RelativePath, HashSet<string> Warnings)> warnings)
    {
        var builder = new StringBuilder();
        builder.AppendLine("\n## Warnings\n");

        foreach (var (modName, relativePath, warningItems) in warnings
                     .OrderBy(item => item.RelativePath, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(item => item.RelativePath, StringComparer.Ordinal))
        {
            builder.AppendLine($"**Mod:** {modName} ({relativePath})");

            foreach (string warning in warningItems
                         .OrderBy(item => item, StringComparer.OrdinalIgnoreCase)
                         .ThenBy(item => item, StringComparer.Ordinal))
            {
                builder.AppendLine($"- {warning}");
            }

            builder.AppendLine();
        }

        return builder.ToString();
    }

    private static string RenderLocaleCell(string locale, ModLanguage? metadata)
    {
        return metadata?.Url is not null
            ? $"[{metadata.Name}]"
            : metadata?.Name ?? locale;
    }

    private static string RenderStatusCell(ModFolder modFolder, string locale)
    {
        if (!modFolder.HasTranslationSupport)
            return "—";

        return string.Join("<br />", modFolder.GetStatusForLocale(locale).Select(item =>
        {
            string relativePath = item.Key;
            TranslationStatusEnum status = item.Value;
            TranslationDirectoryStatusEnum directoryStatus =
                modFolder.TranslationDirectoryStatuses.TryGetValue(relativePath, out var knownStatus)
                    ? knownStatus
                    : TranslationDirectoryStatusEnum.HasTranslations;

            string symbol = directoryStatus is TranslationDirectoryStatusEnum.MissingReference
                or TranslationDirectoryStatusEnum.InvalidReference
                ? "⚠"
                : status switch
                {
                    TranslationStatusEnum.Missing => "❑",
                    TranslationStatusEnum.Complete => "✓",
                    TranslationStatusEnum.Invalid => "⚠",
                    _ => "↻"
                };

            string url = Path.Combine(modFolder.RelativePath, relativePath);
            if (status != TranslationStatusEnum.Missing
                && directoryStatus is not TranslationDirectoryStatusEnum.MissingReference
                and not TranslationDirectoryStatusEnum.InvalidReference)
            {
                url = Path.Combine(url, $"{locale}.json");
            }

            url = url.Replace("\\", "/").Replace(" ", "%20").Replace("[", "%5B").Replace("]", "%5D");
            return $"[{symbol}]({url})";
        }));
    }

    private static string RenderModSupportCell(ModFolder modFolder)
    {
        if (!modFolder.HasTranslationSupport)
            return "No translation support";

        if (modFolder.TranslationDirectoryStatuses.Values.Any(status =>
                status is TranslationDirectoryStatusEnum.MissingReference
                    or TranslationDirectoryStatusEnum.InvalidReference))
        {
            return "⚠ Invalid reference";
        }

        if (modFolder.TranslationDirectoryStatuses.Values.All(status =>
                status == TranslationDirectoryStatusEnum.NoTranslations))
        {
            return "No translations";
        }

        return "Translations available";
    }

    private static HashSet<string> GetKnownLocales(IEnumerable<ModFolder> folders)
    {
        return new HashSet<string>(
            folders.SelectMany(folder =>
                folder.TranslationStatus.Values.SelectMany(statuses => statuses.Keys)),
            StringComparer.OrdinalIgnoreCase);
    }

    private static string ToMarkdownTable(DataTable source)
    {
        var columns = source.Columns.Cast<DataColumn>().ToArray();
        var rows = source.Rows.Cast<DataRow>().ToArray();
        int[] columnWidths = new int[columns.Length];

        for (int index = 0; index < columns.Length; index++)
            columnWidths[index] = columns[index].ColumnName.Length;

        foreach (DataRow row in rows)
        {
            for (int index = 0; index < columns.Length; index++)
            {
                columnWidths[index] = Math.Max(
                    columnWidths[index],
                    row.Field<object>(index)?.ToString()?.Length ?? 0);
            }
        }

        var builder = new StringBuilder();
        string[] headerCells = new string[columns.Length];
        string[] separatorCells = new string[columns.Length];

        for (int index = 0; index < columns.Length; index++)
        {
            headerCells[index] = columns[index].ColumnName.PadRight(columnWidths[index]);
            separatorCells[index] = ":".PadRight(columnWidths[index], '-');
        }

        builder.AppendLine(string.Join(" | ", headerCells).TrimEnd());
        builder.AppendLine(string.Join(" | ", separatorCells));

        foreach (DataRow row in rows)
        {
            string[] rowCells = new string[columns.Length];

            for (int index = 0; index < columns.Length; index++)
                rowCells[index] = $"{row[index]}".PadRight(columnWidths[index]);

            builder.AppendLine(string.Join(" | ", rowCells).TrimEnd());
        }

        return builder.ToString();
    }
}
