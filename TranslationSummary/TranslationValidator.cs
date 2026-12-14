using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TranslationSummary.Enums;

namespace TranslationSummary;

public enum TranslationDiagnosticSeverity
{
    Warning,
    Error
}

public sealed record TranslationDiagnostic(
    TranslationDiagnosticSeverity Severity,
    string Code,
    string FilePath,
    string? Locale,
    string? Key,
    string Message,
    int? Line = null,
    int? Column = null)
{
    public override string ToString()
    {
        string location = Line.HasValue
            ? $"({Line.Value},{Column ?? 1})"
            : string.Empty;
        string key = Key is null ? string.Empty : $" Key '{Key}'.";
        return $"{Severity}: {FilePath}{location}: [{Code}]{key} {Message}";
    }
}

public sealed class TranslationValidationResult
{
    public TranslationValidationResult(IEnumerable<TranslationDiagnostic> diagnostics)
    {
        Diagnostics = diagnostics
            .OrderByDescending(item => item.Severity)
            .ThenBy(item => item.FilePath, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.FilePath, StringComparer.Ordinal)
            .ThenBy(item => item.Locale, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.Code, StringComparer.Ordinal)
            .ToArray();
    }

    public IReadOnlyList<TranslationDiagnostic> Diagnostics { get; }

    public bool HasErrors => Diagnostics.Any(item => item.Severity == TranslationDiagnosticSeverity.Error);
}

public static class TranslationValidator
{
    private static readonly Regex TokenPattern = new(
        @"\{\{[^{}]+\}\}|\{[0-9]+\}|%(?:[0-9]+\$)?[-+#0 ]*(?:[0-9]+|\*)?(?:\.(?:[0-9]+|\*))?[diouxXeEfFgGaAcspn%]",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex TodoPattern = new(
        @"//[ \t]*TODO\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly HashSet<string> InvalidDiagnosticCodes = new(StringComparer.Ordinal)
    {
        "INVALID_JSON",
        "JSON_ROOT_NOT_OBJECT",
        "DUPLICATE_KEY"
    };

    public static TranslationValidationResult Validate(ModFolder[] modFolders)
    {
        ArgumentNullException.ThrowIfNull(modFolders);

        InitializeStatus(modFolders);

        var diagnostics = new List<TranslationDiagnostic>();

        foreach (var modFolder in modFolders
                     .OrderBy(folder => folder.RelativePath, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(folder => folder.RelativePath, StringComparer.Ordinal))
        {
            foreach (var directory in modFolder.TranslationDirs
                         .OrderBy(item => item.FullName, StringComparer.OrdinalIgnoreCase)
                         .ThenBy(item => item.FullName, StringComparer.Ordinal))
            {
                ValidateDirectory(modFolder, directory, diagnostics);
            }
        }

        return new TranslationValidationResult(diagnostics);
    }

    private static void InitializeStatus(IEnumerable<ModFolder> modFolders)
    {
        foreach (var modFolder in modFolders)
        {
            modFolder.TranslationStatus.Clear();
            modFolder.TranslationDirectoryStatuses.Clear();
            modFolder.Warnings.Clear();

            foreach (DirectoryInfo directory in modFolder.TranslationDirs)
            {
                string relativeDirectory = GetRelativeDirectory(modFolder, directory);
                var statuses = new Dictionary<string, TranslationStatusEnum>(StringComparer.OrdinalIgnoreCase);

                foreach (FileInfo file in GetJsonFiles(directory))
                {
                    if (IsDefaultFile(file))
                        continue;

                    statuses[Path.GetFileNameWithoutExtension(file.Name)] = TranslationStatusEnum.Incomplete;
                }

                modFolder.TranslationStatus[relativeDirectory] = statuses;
            }
        }
    }

    private static void ValidateDirectory(
        ModFolder modFolder,
        DirectoryInfo directory,
        ICollection<TranslationDiagnostic> diagnostics)
    {
        string relativeDirectory = GetRelativeDirectory(modFolder, directory);
        FileInfo? defaultFile = GetJsonFiles(directory).FirstOrDefault(IsDefaultFile);

        if (defaultFile is null)
        {
            modFolder.TranslationDirectoryStatuses[relativeDirectory] =
                TranslationDirectoryStatusEnum.MissingReference;

            diagnostics.Add(new TranslationDiagnostic(
                TranslationDiagnosticSeverity.Error,
                "REFERENCE_FILE_MISSING",
                GetRelativePath(modFolder, Path.Combine(directory.FullName, "default.json")),
                null,
                null,
                "The default translation file does not exist."));

            SetLocaleFilesStatus(modFolder, directory, TranslationStatusEnum.Invalid);
            return;
        }

        JObject? defaultJson = ReadObject(modFolder, defaultFile, null, diagnostics);
        if (defaultJson is null)
        {
            modFolder.TranslationDirectoryStatuses[relativeDirectory] =
                TranslationDirectoryStatusEnum.InvalidReference;
            SetLocaleFilesStatus(modFolder, directory, TranslationStatusEnum.Invalid);
            return;
        }

        int referenceDiagnosticStart = diagnostics.Count;
        var defaultProperties = GetProperties(
            modFolder,
            defaultFile,
            null,
            defaultJson,
            diagnostics);

        if (diagnostics.Skip(referenceDiagnosticStart).Any(item =>
                item.Severity == TranslationDiagnosticSeverity.Error))
        {
            modFolder.TranslationDirectoryStatuses[relativeDirectory] =
                TranslationDirectoryStatusEnum.InvalidReference;
            SetLocaleFilesStatus(modFolder, directory, TranslationStatusEnum.Invalid);
            return;
        }

        FileInfo[] localeFiles = GetJsonFiles(directory)
            .Where(file => !IsDefaultFile(file))
            .ToArray();

        modFolder.TranslationDirectoryStatuses[relativeDirectory] = localeFiles.Length == 0
            ? TranslationDirectoryStatusEnum.NoTranslations
            : TranslationDirectoryStatusEnum.HasTranslations;

        foreach (FileInfo file in localeFiles)
        {
            string locale = Path.GetFileNameWithoutExtension(file.Name);
            int diagnosticStart = diagnostics.Count;

            JObject? translationJson = ReadObject(modFolder, file, locale, diagnostics);
            if (translationJson is null)
            {
                SetStatus(modFolder, directory, locale, TranslationStatusEnum.Invalid);
                continue;
            }

            var translationProperties = GetProperties(
                modFolder,
                file,
                locale,
                translationJson,
                diagnostics);

            foreach (var key in defaultProperties.Keys
                         .Except(translationProperties.Keys, StringComparer.OrdinalIgnoreCase)
                         .OrderBy(item => item, StringComparer.OrdinalIgnoreCase)
                         .ThenBy(item => item, StringComparer.Ordinal))
            {
                diagnostics.Add(new TranslationDiagnostic(
                    TranslationDiagnosticSeverity.Error,
                    "MISSING_KEY",
                    GetRelativePath(modFolder, file.FullName),
                    locale,
                    key,
                    "The translation is missing a key from default.json."));
            }

            foreach (var key in translationProperties.Keys
                         .Except(defaultProperties.Keys, StringComparer.OrdinalIgnoreCase)
                         .OrderBy(item => item, StringComparer.OrdinalIgnoreCase)
                         .ThenBy(item => item, StringComparer.Ordinal))
            {
                diagnostics.Add(new TranslationDiagnostic(
                    TranslationDiagnosticSeverity.Error,
                    "EXTRA_KEY",
                    GetRelativePath(modFolder, file.FullName),
                    locale,
                    key,
                    "The key does not exist in default.json and may be obsolete."));
            }

            foreach (var key in defaultProperties.Keys
                         .Intersect(translationProperties.Keys, StringComparer.OrdinalIgnoreCase)
                         .OrderBy(item => item, StringComparer.OrdinalIgnoreCase)
                         .ThenBy(item => item, StringComparer.Ordinal))
            {
                ValidateTokens(
                    modFolder,
                    file,
                    locale,
                    key,
                    defaultProperties[key],
                    translationProperties[key],
                    diagnostics);
            }

            ValidateTodoMarkers(modFolder, file, locale, translationProperties, diagnostics);

            TranslationDiagnostic[] localeDiagnostics = diagnostics.Skip(diagnosticStart).ToArray();
            TranslationStatusEnum status = localeDiagnostics.Any(item =>
                InvalidDiagnosticCodes.Contains(item.Code))
                ? TranslationStatusEnum.Invalid
                : localeDiagnostics.Length > 0
                    ? TranslationStatusEnum.Incomplete
                    : TranslationStatusEnum.Complete;

            SetStatus(modFolder, directory, locale, status);
        }
    }

    private static void SetLocaleFilesStatus(
        ModFolder modFolder,
        DirectoryInfo directory,
        TranslationStatusEnum status)
    {
        foreach (FileInfo file in GetJsonFiles(directory).Where(file => !IsDefaultFile(file)))
        {
            SetStatus(
                modFolder,
                directory,
                Path.GetFileNameWithoutExtension(file.Name),
                status);
        }
    }

    private static void SetStatus(
        ModFolder modFolder,
        DirectoryInfo directory,
        string locale,
        TranslationStatusEnum status)
    {
        string relativeDirectory = GetRelativeDirectory(modFolder, directory);

        if (modFolder.TranslationStatus.TryGetValue(relativeDirectory, out var statuses))
            statuses[locale] = status;
    }

    private static JObject? ReadObject(
        ModFolder modFolder,
        FileInfo file,
        string? locale,
        ICollection<TranslationDiagnostic> diagnostics)
    {
        string content = File.ReadAllText(file.FullName);

        try
        {
            using var strictDocument = System.Text.Json.JsonDocument.Parse(content);
            using var textReader = new StringReader(content);
            using var jsonReader = new JsonTextReader(textReader)
            {
                DateParseHandling = DateParseHandling.None
            };
            JToken root = JToken.Load(jsonReader, new JsonLoadSettings
            {
                DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error,
                LineInfoHandling = LineInfoHandling.Load
            });

            if (root is JObject jsonObject)
                return jsonObject;

            var lineInfo = (IJsonLineInfo)root;
            diagnostics.Add(new TranslationDiagnostic(
                TranslationDiagnosticSeverity.Error,
                "JSON_ROOT_NOT_OBJECT",
                GetRelativePath(modFolder, file.FullName),
                locale,
                null,
                "The JSON root must be an object.",
                lineInfo.LineNumber,
                lineInfo.LinePosition));
            return null;
        }
        catch (System.Text.Json.JsonException exception)
        {
            int line = (int)Math.Min(int.MaxValue, Math.Max(1L, (exception.LineNumber ?? 0) + 1));
            int column = (int)Math.Min(int.MaxValue, Math.Max(1L, (exception.BytePositionInLine ?? 0) + 1));
            diagnostics.Add(new TranslationDiagnostic(
                TranslationDiagnosticSeverity.Error,
                "INVALID_JSON",
                GetRelativePath(modFolder, file.FullName),
                locale,
                null,
                exception.Message,
                line,
                column));
            return null;
        }
        catch (JsonReaderException exception)
        {
            diagnostics.Add(new TranslationDiagnostic(
                TranslationDiagnosticSeverity.Error,
                "INVALID_JSON",
                GetRelativePath(modFolder, file.FullName),
                locale,
                null,
                exception.Message,
                Math.Max(1, exception.LineNumber),
                Math.Max(1, exception.LinePosition)));
            return null;
        }
    }

    private static Dictionary<string, JToken> GetProperties(
        ModFolder modFolder,
        FileInfo file,
        string? locale,
        JObject jsonObject,
        ICollection<TranslationDiagnostic> diagnostics)
    {
        var properties = new Dictionary<string, JToken>(StringComparer.OrdinalIgnoreCase);

        foreach (var property in jsonObject.Properties())
        {
            if (properties.TryAdd(property.Name, property.Value))
                continue;

            var lineInfo = (IJsonLineInfo)property;
            diagnostics.Add(new TranslationDiagnostic(
                TranslationDiagnosticSeverity.Error,
                "DUPLICATE_KEY",
                GetRelativePath(modFolder, file.FullName),
                locale,
                property.Name,
                "The key is duplicated when compared without case sensitivity.",
                lineInfo.LineNumber,
                lineInfo.LinePosition));
        }

        return properties;
    }

    private static void ValidateTokens(
        ModFolder modFolder,
        FileInfo file,
        string locale,
        string key,
        JToken defaultValue,
        JToken translationValue,
        ICollection<TranslationDiagnostic> diagnostics)
    {
        string[] expectedTokens = GetTokens(defaultValue);
        string[] actualTokens = GetTokens(translationValue);

        if (expectedTokens.SequenceEqual(actualTokens, StringComparer.Ordinal))
            return;

        diagnostics.Add(new TranslationDiagnostic(
            TranslationDiagnosticSeverity.Error,
            "TOKEN_MISMATCH",
            GetRelativePath(modFolder, file.FullName),
            locale,
            key,
            $"Expected tokens [{string.Join(", ", expectedTokens)}], but found [{string.Join(", ", actualTokens)}]."));
    }

    private static string[] GetTokens(JToken value)
    {
        var tokens = new List<string>();

        foreach (string text in GetStringValues(value))
        {
            foreach (Match match in TokenPattern.Matches(text))
                tokens.Add(match.Value);
        }

        return tokens
            .OrderBy(token => token, StringComparer.Ordinal)
            .ToArray();
    }

    private static IEnumerable<string> GetStringValues(JToken token)
    {
        if (token.Type == JTokenType.String)
        {
            yield return token.ToString();
            yield break;
        }

        foreach (var child in token.Children())
        {
            foreach (var value in GetStringValues(child))
                yield return value;
        }
    }

    private static void ValidateTodoMarkers(
        ModFolder modFolder,
        FileInfo file,
        string locale,
        IReadOnlyDictionary<string, JToken> properties,
        ICollection<TranslationDiagnostic> diagnostics)
    {
        foreach (var property in properties.OrderBy(item => item.Key, StringComparer.OrdinalIgnoreCase))
        {
            if (!GetStringValues(property.Value).Any(value => TodoPattern.IsMatch(value)))
                continue;

            string relativePath = GetRelativePath(modFolder, file.FullName);
            modFolder.Warnings.Add($"[{relativePath}] [{locale}] Key '{property.Key}' contains a TODO marker.");
            diagnostics.Add(new TranslationDiagnostic(
                TranslationDiagnosticSeverity.Warning,
                "TODO_MARKER",
                relativePath,
                locale,
                property.Key,
                "The translation contains a TODO marker."));
        }
    }

    private static FileInfo[] GetJsonFiles(DirectoryInfo directory)
    {
        return directory.GetFiles()
            .Where(file => string.Equals(file.Extension, ".json", StringComparison.OrdinalIgnoreCase))
            .OrderBy(file => file.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(file => file.Name, StringComparer.Ordinal)
            .ToArray();
    }

    private static bool IsDefaultFile(FileInfo file)
    {
        return string.Equals(file.Name, "default.json", StringComparison.OrdinalIgnoreCase);
    }

    private static string GetRelativeDirectory(ModFolder modFolder, DirectoryInfo directory)
    {
        return Path.GetRelativePath(modFolder.ModDir.FullName, directory.FullName).Replace('\\', '/');
    }

    private static string GetRelativePath(ModFolder modFolder, string path)
    {
        return Path.GetRelativePath(modFolder.ModDir.FullName, path).Replace('\\', '/');
    }
}
