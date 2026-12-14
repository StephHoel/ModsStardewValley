using System.Data;
using System.Text;
using TranslationSummary.Enums;

namespace TranslationSummary;

public class MarkdownGenerator
{
    public static string GenerateSummary(ModFolder[] modFolders)
    {
        var languages = Constants.Languages;

        var style = TableStyleEnum.Auto;

        var locales = GetKnownLocales(modFolders, languages)
            .Select(locale =>
            {
                var metadata = languages.TryGetValue(locale, out var language) ? language : null;
                return (Locale: locale, Metadata: metadata);
            })
            .OrderBy(item => item.Metadata?.Name ?? item.Locale, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.Locale, StringComparer.Ordinal)
            .ToArray();

        var str = new StringBuilder();

        str.AppendLine("## Translating the mods");
        str.AppendLine();

        str.AppendLine("The mods can be translated into any language supported by the game, and SMAPI will automatically use the right translations.");
        str.AppendLine();

        str.AppendLine("Contributions are welcome! See [Modding:Translations](https://stardewvalleywiki.com/Modding:Translations) on the wiki for help contributing translations.");
        str.AppendLine();

        str.AppendLine("(❑ = untranslated, ↻ = partly translated, ✓ = fully translated)");
        str.AppendLine();

        if (style == TableStyleEnum.Auto)
            style = locales.Length > modFolders.Length ? TableStyleEnum.RowPerLocale : TableStyleEnum.RowPerMod;

        DataTable table = new();

        table.Columns.Add("&nbsp;");

        if (style == TableStyleEnum.RowPerLocale)
        {
            foreach (var mod in modFolders)
                table.Columns.Add(mod.ModName);

            foreach (var (locale, row) in from locale in locales let row = new string[modFolders.Length + 1] select (locale, row))
            {
                row[0] = RenderLocaleCell(locale.Locale, locale.Metadata);
                int i = 1;

                foreach (var mod in modFolders)
                    row[i++] = RenderStatusCell(mod, locale.Locale);

                table.Rows.Add(row);
            }
        }
        else
        {
            foreach (var (Locale, Metadata) in locales)
                table.Columns.Add(RenderLocaleCell(Locale, Metadata));

            foreach (var mod in modFolders)
            {
                string[] row = new string[locales.Length + 1];

                int i = 0;

                row[i++] = mod.ModName;

                foreach (var (Locale, Metadata) in locales)
                    row[i++] = RenderStatusCell(mod, Locale);

                table.Rows.Add(row);
            }
        }

        str.AppendLine(ToMarkdownTable(table));

        var links = locales.Select(p => p.Metadata).Where(p => p?.Url != null).ToArray();

        foreach (var link in links)
            str.AppendLine($"[{link.Name}]: {link.Url}");

        return str.ToString();
    }

    public static string GenerateDiagnostics(IEnumerable<TranslationDiagnostic> diagnostics)
    {
        var items = diagnostics.ToArray();
        if (items.Length == 0)
            return string.Empty;

        var builder = new StringBuilder();
        builder.AppendLine("\n## Translation validation\n");

        foreach (var diagnostic in items)
        {
            builder.AppendLine($"- {diagnostic}");
        }

        builder.AppendLine();
        return builder.ToString();
    }

    public static string GenerateWarnings(IEnumerable<(string ModName, string RelativePath, HashSet<string> Warnings)> warnings)
    {
        var sb = new StringBuilder();

        sb.AppendLine("\n## Warnings\n");

        foreach (var (ModName, RelativePath, Warnings) in warnings
                     .OrderBy(item => item.RelativePath, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(item => item.RelativePath, StringComparer.Ordinal))
        {
            sb.AppendLine($"**Mod:** {ModName} ({RelativePath})");

            foreach (var warn in Warnings
                         .OrderBy(item => item, StringComparer.OrdinalIgnoreCase)
                         .ThenBy(item => item, StringComparer.Ordinal))
            {
                sb.AppendLine($"- {warn}");
            }

            sb.AppendLine();
        }

        return sb.ToString();
    }

    private static string RenderLocaleCell(string locale, ModLanguage? data)
    {
        return data?.Url != null ? $"[{data.Name}]" : (data?.Name ?? locale);
    }

    private static string RenderStatusCell(ModFolder modFolder, string locale)
    {
        return string.Join("<br />",
            modFolder.GetStatusForLocale(locale).Select(p =>
            {
                string relativePath = p.Key;
                TranslationStatusEnum status = p.Value;
                string symbol = status switch
                {
                    TranslationStatusEnum.Missing => "❑",
                    TranslationStatusEnum.Complete => "✓",
                    _ => "↻"
                };

                string url = Path.Combine(modFolder.RelativePath, relativePath);
                if (status != TranslationStatusEnum.Missing)
                    url = Path.Combine(url, $"{locale}.json");

                url = url.Replace("\\", "/").Replace(" ", "%20").Replace("[", "%5B").Replace("]", "%5D");
                return $"[{symbol}]({url})";
            }));
    }

    private static HashSet<string> GetKnownLocales(ModFolder[] folders, Dictionary<string, ModLanguage> languages)
    {
        HashSet<string> knownLocales = new(languages.Where(p => p.Value.Required).Select(p => p.Key));

        var keys = folders.SelectMany(f => f.TranslationStatus.Values.SelectMany(v => v.Keys));

        foreach (var locale in keys)
            knownLocales.Add(locale);

        return knownLocales;
    }

    private static string ToMarkdownTable(DataTable source)
    {
        var columns = source.Columns.Cast<DataColumn>().ToArray();

        var rows = source.Rows.Cast<DataRow>().ToArray();

        int[] colWidths = new int[columns.Length];

        for (int i = 0; i < columns.Length; i++)
            colWidths[i] = columns[i].ColumnName.Length;

        foreach (DataRow row in rows)
        {
            for (int i = 0; i < columns.Length; i++)
                colWidths[i] = Math.Max(colWidths[i], row.Field<object>(i)?.ToString()!.Length ?? 0);
        }

        var str = new StringBuilder();

        var headerCells = new string[columns.Length];
        var separatorCells = new string[columns.Length];

        for (int i = 0; i < columns.Length; i++)
        {
            headerCells[i] = columns[i].ColumnName.PadRight(colWidths[i]);
            separatorCells[i] = ":".PadRight(colWidths[i], '-');
        }

        str.AppendLine(string.Join(" | ", headerCells).TrimEnd());
        str.AppendLine(string.Join(" | ", separatorCells));

        foreach (var row in rows)
        {
            var rowCells = new string[columns.Length];

            for (int i = 0; i < columns.Length; i++)
                rowCells[i] = $"{row[i]}".PadRight(colWidths[i]);

            str.AppendLine(string.Join(" | ", rowCells).TrimEnd());
        }

        return str.ToString();
    }
}