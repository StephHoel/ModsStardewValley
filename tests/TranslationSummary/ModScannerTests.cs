using TranslationSummary;
using TranslationSummary.Enums;
using Xunit;

namespace ModsStardewValley.Tests.TranslationSummary;

public sealed class ModScannerTests
{
    [Fact]
    public void GetModFolders_UsesManifestNamesRenamesAndSortsResults()
    {
        using var directory = new TemporaryDirectory();
        CreateMod(directory.Path, "Zulu", "{\"UniqueId\":\"Example.Zulu\",\"Name\":\"Zulu Mod\"}");
        CreateMod(directory.Path, "Central", "{\"UniqueId\":\"Pathoschild.CentralStation.Content\",\"Name\":\"Internal Name\"}");
        CreateMod(directory.Path, "Alpha", "{\"UniqueId\":\"Example.Alpha\",\"Name\":\"Alpha Mod\"}");
        CreateMod(directory.Path, "NoId", "{\"UniqueId\":null,\"Name\":\"No ID Mod\"}");

        var result = ModScanner.GetModFolders(
            directory.Path,
            new Dictionary<string, string>
            {
                ["Pathoschild.CentralStation.Content"] = "Central Station"
            });

        Assert.Equal(new[] { "Alpha Mod", "Central Station", "No ID Mod", "Zulu Mod" }, result.Select(folder => folder.ModName));
    }

    [Fact]
    public void GetModFolders_IgnoresArchivedAndFoldersWithoutManifest()
    {
        using var directory = new TemporaryDirectory();
        CreateMod(directory.Path, "_archived/OldMod", "{\"UniqueId\":\"Old\",\"Name\":\"Old Mod\"}");
        CreateMod(directory.Path, "_archived", "{\"UniqueId\":\"ArchivedRoot\",\"Name\":\"Archived Root\"}");
        CreateMod(directory.Path, "bin/Debug/BuildOutput", "{\"UniqueId\":\"BuildOutput\",\"Name\":\"Build Output\"}");
        CreateMod(directory.Path, "ValidMod", "{\"UniqueId\":\"Valid\",\"Name\":\"Valid Mod\"}");
        var noManifest = Directory.CreateDirectory(Path.Combine(directory.Path, "NoManifest", "i18n"));
        File.WriteAllText(Path.Combine(noManifest.FullName, "default.json"), "{}");

        var result = ModScanner.GetModFolders(directory.Path, new Dictionary<string, string>());

        var folder = Assert.Single(result);
        Assert.Equal("Valid Mod", folder.ModName);
        Assert.Equal("ValidMod", folder.RelativePath);
    }

    [Fact]
    public void PopulateTranslationStatus_ClassifiesCompleteIncompleteTodoAndMissingLocales()
    {
        using var directory = new TemporaryDirectory();
        var translationDirectory = Directory.CreateDirectory(Path.Combine(directory.Path, "i18n"));
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "default.json"),
            "{\"title\":\"Title\",\"description\":\"Description\"}");
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "pt.json"),
            "{\"title\":\"Título\",\"description\":\"Descrição\"}");
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "de.json"),
            "{\"title\":\"Titel\"}");
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "fr.json"),
            "{\"title\":\"Titre\",\"description\":\"// TODO translate\"}");
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "es.json"),
            "{ invalid json");
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "notes.txt"), "not a translation");

        var folder = new ModFolder(new DirectoryInfo(directory.Path), "SampleMod", "Sample Mod");
        folder.TranslationDirs.Add(translationDirectory);
        var languages = new Dictionary<string, ModLanguage>(StringComparer.OrdinalIgnoreCase)
        {
            ["pt"] = new("Portuguese"),
            ["de"] = new("German"),
            ["fr"] = new("French"),
            ["es"] = new("Spanish"),
            ["it"] = new("Italian")
        };

        ModScanner.PopulateTranslationStatus(new[] { folder }, languages);

        Assert.Equal(TranslationStatusEnum.Complete, folder.GetStatusForLocale("pt")["i18n"]);
        Assert.Equal(TranslationStatusEnum.Incomplete, folder.GetStatusForLocale("de")["i18n"]);
        Assert.Equal(TranslationStatusEnum.Incomplete, folder.GetStatusForLocale("fr")["i18n"]);
        Assert.Equal(TranslationStatusEnum.Incomplete, folder.GetStatusForLocale("es")["i18n"]);
        Assert.Equal(TranslationStatusEnum.Missing, folder.GetStatusForLocale("it")["i18n"]);
    }

    [Fact]
    public void PopulateTranslationStatus_ComparesKeysWithoutCaseSensitivity()
    {
        using var directory = new TemporaryDirectory();
        var translationDirectory = Directory.CreateDirectory(Path.Combine(directory.Path, "i18n"));
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "default.json"),
            "{\"Title\":\"Title\",\"Description\":\"Description\"}");
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "pt.json"),
            "{\"title\":\"Título\",\"DESCRIPTION\":\"Descrição\"}");

        var folder = new ModFolder(new DirectoryInfo(directory.Path), "SampleMod", "Sample Mod");
        folder.TranslationDirs.Add(translationDirectory);

        ModScanner.PopulateTranslationStatus(
            new[] { folder },
            new Dictionary<string, ModLanguage> { ["pt"] = new("Portuguese") });

        Assert.Equal(TranslationStatusEnum.Complete, folder.GetStatusForLocale("pt")["i18n"]);
    }

    [Fact]
    public void PopulateTranslationStatus_CanBeRepeatedWithoutDuplicatingEntriesOrWarnings()
    {
        using var directory = new TemporaryDirectory();
        var translationDirectory = Directory.CreateDirectory(Path.Combine(directory.Path, "i18n"));
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "default.json"), "{\"title\":\"Title\"}");
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "pt.json"), "{ invalid json");

        var folder = new ModFolder(new DirectoryInfo(directory.Path), "SampleMod", "Sample Mod");
        folder.TranslationDirs.Add(translationDirectory);
        var languages = new Dictionary<string, ModLanguage>();

        ModScanner.PopulateTranslationStatus(new[] { folder }, languages);
        string[] firstWarnings = folder.Warnings.ToArray();
        ModScanner.PopulateTranslationStatus(new[] { folder }, languages);

        Assert.Single(folder.TranslationStatus);
        Assert.Equal(TranslationStatusEnum.Incomplete, folder.GetStatusForLocale("pt")["i18n"]);
        Assert.Equal(firstWarnings, folder.Warnings);
        Assert.Single(folder.Warnings);
    }

    private static void CreateMod(string root, string relativePath, string manifest)
    {
        var modDirectory = Directory.CreateDirectory(Path.Combine(root, relativePath));
        var translationDirectory = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "i18n"));
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "default.json"), "{}");
        File.WriteAllText(Path.Combine(modDirectory.FullName, "manifest.json"), manifest);
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, recursive: true);
        }
    }
}
