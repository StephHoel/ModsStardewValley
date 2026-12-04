using TranslationSummary;
using TranslationSummary.Enums;
using Xunit;

namespace ModsStardewValley.Tests.TranslationSummary;

public sealed class ModScannerTests
{
    [Fact]
    public void PopulateTranslationStatus_ClassifiesIncompleteAndMissingLocales()
    {
        using var directory = new TemporaryDirectory();
        var translationDirectory = Directory.CreateDirectory(Path.Combine(directory.Path, "i18n"));
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "default.json"), "{\"title\":\"Title\",\"description\":\"Description\"}");
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "pt.json"), "{\"title\":\"Título\"}");
        File.WriteAllText(Path.Combine(translationDirectory.FullName, "de.json"), "{\"title\":\"Titel\",\"description\":\"// TODO translate\"}");

        var folder = new ModFolder(new DirectoryInfo(directory.Path), "SampleMod", "Sample Mod");
        folder.TranslationDirs.Add(translationDirectory);
        var languages = new Dictionary<string, ModLanguage>(StringComparer.OrdinalIgnoreCase)
        {
            ["pt"] = new("Portuguese"),
            ["de"] = new("German"),
            ["fr"] = new("French")
        };

        ModScanner.PopulateTranslationStatus(new[] { folder }, languages);

        Assert.Equal(TranslationStatusEnum.Incomplete, folder.GetStatusForLocale("pt")["i18n"]);
        Assert.Equal(TranslationStatusEnum.Incomplete, folder.GetStatusForLocale("de")["i18n"]);
        Assert.Equal(TranslationStatusEnum.Missing, folder.GetStatusForLocale("fr")["i18n"]);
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
