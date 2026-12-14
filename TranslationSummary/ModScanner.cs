using Newtonsoft.Json;

namespace TranslationSummary;

public class ModScanner
{
    public static ModFolder[] GetModFolders(string solutionFolder, Dictionary<string, string> renameMods)
    {
        if (string.IsNullOrWhiteSpace(solutionFolder))
            throw new ArgumentException("A solution directory is required.", nameof(solutionFolder));

        ArgumentNullException.ThrowIfNull(renameMods);

        string rootDirectory = Path.GetFullPath(solutionFolder);
        var directories = EnumerateDirectories(rootDirectory).ToArray();
        var foldersByDirectory = new Dictionary<string, ModFolder>(StringComparer.OrdinalIgnoreCase);

        foreach (var directory in directories)
        {
            FileInfo? manifestFile = directory.EnumerateFiles()
                .FirstOrDefault(file => string.Equals(file.Name, "manifest.json", StringComparison.OrdinalIgnoreCase));

            if (manifestFile is null)
                continue;

            Manifest manifest = JsonConvert.DeserializeObject<Manifest>(
                File.ReadAllText(manifestFile.FullName))
                ?? throw new JsonSerializationException($"Invalid manifest: {manifestFile.FullName}");

            string modName = manifest.UniqueId is not null
                ? renameMods.GetValueOrDefault(manifest.UniqueId) ?? manifest.Name
                : manifest.Name;

            foldersByDirectory[directory.FullName] = new ModFolder(
                directory,
                Path.GetRelativePath(rootDirectory, directory.FullName),
                modName);
        }

        foreach (var directory in directories.Where(item =>
                     string.Equals(item.Name, "i18n", StringComparison.OrdinalIgnoreCase)))
        {
            ModFolder? owner = FindOwningMod(directory, foldersByDirectory);
            if (owner is not null)
                owner.TranslationDirs.Add(directory);
        }

        foreach (var folder in foldersByDirectory.Values)
        {
            DirectoryInfo[] sortedDirectories = folder.TranslationDirs
                .Select(directory => new
                {
                    Directory = directory,
                    RelativePath = Path.GetRelativePath(folder.ModDir.FullName, directory.FullName)
                })
                .OrderBy(item => item.RelativePath.Count(character =>
                    character == Path.DirectorySeparatorChar || character == Path.AltDirectorySeparatorChar))
                .ThenBy(item => item.RelativePath, StringComparer.OrdinalIgnoreCase)
                .ThenBy(item => item.RelativePath, StringComparer.Ordinal)
                .Select(item => item.Directory)
                .ToArray();

            folder.TranslationDirs.Clear();
            folder.TranslationDirs.AddRange(sortedDirectories);
        }

        return foldersByDirectory.Values
            .OrderBy(item => item.ModName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(item => item.ModName, StringComparer.Ordinal)
            .ThenBy(item => item.RelativePath, StringComparer.Ordinal)
            .ToArray();
    }

    private static IEnumerable<DirectoryInfo> EnumerateDirectories(string rootDirectory)
    {
        var pending = new Stack<DirectoryInfo>();
        pending.Push(new DirectoryInfo(rootDirectory));

        while (pending.Count > 0)
        {
            DirectoryInfo current = pending.Pop();
            string relativePath = Path.GetRelativePath(rootDirectory, current.FullName);

            if (relativePath != "." && ShouldIgnore(relativePath))
                continue;

            yield return current;

            if ((current.Attributes & FileAttributes.ReparsePoint) != 0)
                continue;

            foreach (DirectoryInfo child in current.EnumerateDirectories()
                         .OrderByDescending(item => item.FullName, StringComparer.OrdinalIgnoreCase)
                         .ThenByDescending(item => item.FullName, StringComparer.Ordinal))
            {
                pending.Push(child);
            }
        }
    }

    private static ModFolder? FindOwningMod(
        DirectoryInfo translationDirectory,
        IReadOnlyDictionary<string, ModFolder> foldersByDirectory)
    {
        DirectoryInfo? current = translationDirectory;

        while (current is not null)
        {
            if (foldersByDirectory.TryGetValue(current.FullName, out ModFolder? folder))
                return folder;

            current = current.Parent;
        }

        return null;
    }

    // Kept as a compatibility entry point. Validation now owns status calculation.
    public static void PopulateTranslationStatus(
        ModFolder[] modFolders,
        Dictionary<string, ModLanguage> languages)
    {
        ArgumentNullException.ThrowIfNull(languages);
        TranslationValidator.Validate(modFolders);
    }

    private static bool ShouldIgnore(string relativePath)
    {
        string normalizedPath = relativePath.Replace('\\', '/').Trim('/');

        if (Constants.IgnoreRelativePaths.Any(ignorePath =>
            {
                string normalizedIgnorePath = ignorePath.Replace('\\', '/').Trim('/');
                return normalizedPath.Equals(normalizedIgnorePath, StringComparison.OrdinalIgnoreCase)
                    || normalizedPath.StartsWith(normalizedIgnorePath + "/", StringComparison.OrdinalIgnoreCase)
                    || normalizedPath.Contains("/" + normalizedIgnorePath + "/", StringComparison.OrdinalIgnoreCase)
                    || normalizedPath.EndsWith("/" + normalizedIgnorePath, StringComparison.OrdinalIgnoreCase);
            }))
        {
            return true;
        }

        return Constants.IgnorePathSubstrings.Any(ignoreSubstring =>
            normalizedPath.Contains(
                ignoreSubstring.Replace('\\', '/').Trim('/'),
                StringComparison.OrdinalIgnoreCase));
    }
}
