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
    public void GetModFolders_GroupsNestedTranslationDirectoriesInStableOrder()
    {
        using var directory = new TemporaryDirectory();
        CreateMod(directory.Path, "Parent", "{\"UniqueId\":\"Parent\",\"Name\":\"Parent Mod\"}");
        var nestedTranslation = Directory.CreateDirectory(Path.Combine(directory.Path, "Parent", "ContentPack", "i18n"));
        File.WriteAllText(Path.Combine(nestedTranslation.FullName, "default.json"), "{\"title\":\"Title\"}");

        var result = ModScanner.GetModFolders(directory.Path, new Dictionary<string, string>());

        var mod = Assert.Single(result);
        Assert.Equal(2, mod.TranslationDirs.Count);
        Assert.Equal(
            new[] { "i18n", Path.Combine("ContentPack", "i18n") },
            mod.TranslationDirs.Select(item => Path.GetRelativePath(mod.ModDir.FullName, item.FullName)));
    }

    [Fact]
    public void GetModFolders_DiscoversTranslationDirectoriesWithoutDefaultReference()
    {
        using var directory = new TemporaryDirectory();
        var modDirectory = Directory.CreateDirectory(Path.Combine(directory.Path, "MissingReference"));
        var translationDirectory = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "i18n"));
        File.WriteAllText(Path.Combine(modDirectory.FullName, "manifest.json"),
            "{\"UniqueId\":\"Example.Missing\",\"Name\":\"Missing Reference\"}");
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "pt.json"), "{\"title\":\"Título\"}");

        var folders = ModScanner.GetModFolders(directory.Path, new Dictionary<string, string>());
        var folder = Assert.Single(folders);
        ModScanner.PopulateTranslationStatus(folders, new Dictionary<string, ModLanguage>());

        Assert.Equal(TranslationStatusEnum.Incomplete, folder.GetStatusForLocale("pt")["i18n"]);
        Assert.Equal(
            "REFERENCE_FILE_MISSING",
            Assert.Single(TranslationValidator.Validate(folders).Diagnostics).Code);
    }

    [Fact]
    public void GetModFolders_ThrowsWhenManifestJsonDeserializesToNull()
    {
        using var directory = new TemporaryDirectory();
        CreateMod(directory.Path, "NullManifest", "null");

        Assert.Throws<Newtonsoft.Json.JsonSerializationException>(() =>
            ModScanner.GetModFolders(directory.Path, new Dictionary<string, string>()));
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
    public void PopulateTranslationStatus_HandlesMissingAndInvalidDefaultAndLocaleJson()
    {
        using var directory = new TemporaryDirectory();
        var modDirectory = Directory.CreateDirectory(Path.Combine(directory.Path, "SampleMod"));
        var missingDefault = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "Missing", "i18n"));
        File.WriteAllText(Path.Combine(missingDefault.FullName, "pt.json"), "{\"title\":\"Titre\"}");

        var invalidDefault = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "InvalidDefault", "i18n"));
        File.WriteAllText(Path.Combine(invalidDefault.FullName, "default.json"), "{ invalid json");
        File.WriteAllText(Path.Combine(invalidDefault.FullName, "pt.json"), "{\"title\":\"Titre\"}");

        var nonObjectDefault = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "NonObjectDefault", "i18n"));
        File.WriteAllText(Path.Combine(nonObjectDefault.FullName, "default.json"), "null");
        File.WriteAllText(Path.Combine(nonObjectDefault.FullName, "pt.json"), "{\"title\":\"Titre\"}");

        var invalidLocale = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "InvalidLocale", "i18n"));
        File.WriteAllText(Path.Combine(invalidLocale.FullName, "default.json"), "{\"title\":\"Title\"}");
        File.WriteAllText(Path.Combine(invalidLocale.FullName, "pt.json"), "{ invalid json");

        var nonObjectLocale = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "NonObjectLocale", "i18n"));
        File.WriteAllText(Path.Combine(nonObjectLocale.FullName, "default.json"), "{\"title\":\"Title\"}");
        File.WriteAllText(Path.Combine(nonObjectLocale.FullName, "de.json"), "null");

        var folder = new ModFolder(modDirectory, "SampleMod", "Sample Mod");
        folder.TranslationDirs.AddRange(new[]
        {
            missingDefault,
            invalidDefault,
            nonObjectDefault,
            invalidLocale,
            nonObjectLocale
        });

        ModScanner.PopulateTranslationStatus(new[] { folder }, new Dictionary<string, ModLanguage>());

        Assert.Equal(TranslationStatusEnum.Incomplete, folder.TranslationStatus["Missing/i18n"]["pt"]);
        Assert.Equal(TranslationStatusEnum.Incomplete, folder.TranslationStatus["InvalidDefault/i18n"]["pt"]);
        Assert.Equal(TranslationStatusEnum.Incomplete, folder.TranslationStatus["NonObjectDefault/i18n"]["pt"]);
        Assert.Equal(TranslationStatusEnum.Incomplete, folder.TranslationStatus["InvalidLocale/i18n"]["pt"]);
        Assert.Equal(TranslationStatusEnum.Incomplete, folder.TranslationStatus["NonObjectLocale/i18n"]["de"]);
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
        Assert.Empty(folder.Warnings);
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
