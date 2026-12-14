using TranslationSummary;
using TranslationSummary.Enums;
using Xunit;

namespace ModsStardewValley.Tests.TranslationSummary;

public sealed class ModScannerDiscoveryTests
{
    [Fact]
    public void GetModFolders_DiscoversModsWithoutTranslationDirectories()
    {
        using var directory = new TemporaryDirectory();
        CreateMod(directory.Path, "NoTranslations", "No Translations");
        CreateMod(directory.Path, "WithEmptyI18n", "With Empty i18n");
        Directory.CreateDirectory(Path.Combine(directory.Path, "WithEmptyI18n", "i18n"));

        ModFolder[] folders = ModScanner.GetModFolders(
            directory.Path,
            new Dictionary<string, string>());

        Assert.Equal(2, folders.Length);
        Assert.Empty(Assert.Single(folders, item => item.ModName == "No Translations").TranslationDirs);
        Assert.Single(Assert.Single(folders, item => item.ModName == "With Empty i18n").TranslationDirs);
    }

    [Fact]
    public void GetModFolders_DiscoversEmptyAndNestedTranslationDirectories()
    {
        using var directory = new TemporaryDirectory();
        CreateMod(directory.Path, "ExampleMod", "Example Mod");
        Directory.CreateDirectory(Path.Combine(directory.Path, "ExampleMod", "i18n"));
        Directory.CreateDirectory(Path.Combine(directory.Path, "ExampleMod", "ContentPack", "i18n"));

        ModFolder folder = Assert.Single(ModScanner.GetModFolders(
            directory.Path,
            new Dictionary<string, string>()));

        Assert.Equal(
            new[] { "i18n", Path.Combine("ContentPack", "i18n") },
            folder.TranslationDirs.Select(item =>
                Path.GetRelativePath(folder.ModDir.FullName, item.FullName)));
    }

    [Fact]
    public void GetModFolders_AssignsNestedTranslationDirectoriesToNearestManifest()
    {
        using var directory = new TemporaryDirectory();
        CreateMod(directory.Path, "ParentMod", "Parent Mod");
        Directory.CreateDirectory(Path.Combine(directory.Path, "ParentMod", "i18n"));
        CreateMod(directory.Path, "ParentMod/ChildMod", "Child Mod");
        Directory.CreateDirectory(Path.Combine(directory.Path, "ParentMod", "ChildMod", "i18n"));

        ModFolder[] folders = ModScanner.GetModFolders(
            directory.Path,
            new Dictionary<string, string>());

        ModFolder parent = Assert.Single(folders, item => item.ModName == "Parent Mod");
        ModFolder child = Assert.Single(folders, item => item.ModName == "Child Mod");

        Assert.Equal(new[] { "i18n" }, parent.TranslationDirs.Select(item =>
            Path.GetRelativePath(parent.ModDir.FullName, item.FullName)));
        Assert.Equal(new[] { "i18n" }, child.TranslationDirs.Select(item =>
            Path.GetRelativePath(child.ModDir.FullName, item.FullName)));
    }

    [Fact]
    public void GetModFolders_DoesNotDiscoverModsOrTranslationsInsideIgnoredDirectories()
    {
        using var directory = new TemporaryDirectory();
        CreateMod(directory.Path, "ValidMod", "Valid Mod");
        Directory.CreateDirectory(Path.Combine(directory.Path, "ValidMod", "i18n"));
        CreateMod(directory.Path, "ValidMod/_archived/ArchivedMod", "Archived Mod");
        CreateMod(directory.Path, "ValidMod/TestDataLayersMod", "Test Data Mod");
        CreateMod(directory.Path, "ValidMod/bin/Debug/BuildOutput", "Build Output");

        ModFolder folder = Assert.Single(ModScanner.GetModFolders(
            directory.Path,
            new Dictionary<string, string>()));

        Assert.Equal("Valid Mod", folder.ModName);
        Assert.Single(folder.TranslationDirs);
    }

    [Fact]
    public void PopulateTranslationStatus_DiscoversLocalesNotPresentInLanguageMetadata()
    {
        using var directory = new TemporaryDirectory();
        CreateMod(directory.Path, "ExampleMod", "Example Mod");
        string i18nPath = Path.Combine(directory.Path, "ExampleMod", "i18n");
        Directory.CreateDirectory(i18nPath);
        File.WriteAllText(Path.Combine(i18nPath, "default.json"), "{\"title\":\"Title\"}");
        File.WriteAllText(Path.Combine(i18nPath, "xx-YY.json"), "{\"title\":\"Translated\"}");

        ModFolder folder = Assert.Single(ModScanner.GetModFolders(
            directory.Path,
            new Dictionary<string, string>()));

        ModScanner.PopulateTranslationStatus(
            new[] { folder },
            new Dictionary<string, ModLanguage>());

        Assert.Equal(TranslationStatusEnum.Complete, folder.GetStatusForLocale("xx-YY")["i18n"]);
    }

    [Fact]
    public void GetModFolders_RejectsWhitespaceRootDirectory()
    {
        Assert.Throws<ArgumentException>(() =>
            ModScanner.GetModFolders(" ", new Dictionary<string, string>()));
    }

    private static void CreateMod(string root, string relativePath, string name)
    {
        string modPath = Path.Combine(root, relativePath);
        Directory.CreateDirectory(modPath);
        File.WriteAllText(
            Path.Combine(modPath, "manifest.json"),
            System.Text.Json.JsonSerializer.Serialize(new Manifest("Example." + name, name)));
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
