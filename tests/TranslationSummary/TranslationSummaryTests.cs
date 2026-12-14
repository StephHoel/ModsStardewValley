using TranslationSummary;
using TranslationSummary.Enums;
using Xunit;

namespace ModsStardewValley.Tests.TranslationSummary;

public sealed class ModFolderTests
{
    [Fact]
    public void GetStatusForLocale_ReturnsStoredStatusAndMarksMissingLocales()
    {
        var folder = new ModFolder(new DirectoryInfo("AddMoney"), "AddMoney", "Add Money");
        folder.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["pt"] = TranslationStatusEnum.Complete,
            ["de"] = TranslationStatusEnum.Incomplete
        };

        var result = folder.GetStatusForLocale("pt");

        Assert.Equal(TranslationStatusEnum.Complete, result["i18n"]);
        Assert.Equal(TranslationStatusEnum.Missing, folder.GetStatusForLocale("fr")["i18n"]);
    }

    [Fact]
    public void GetStatusForLocale_DoesNotMutateStoredStatuses()
    {
        var folder = new ModFolder(new DirectoryInfo("AddMoney"), "AddMoney", "Add Money");
        folder.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["pt"] = TranslationStatusEnum.Complete
        };

        _ = folder.GetStatusForLocale("fr");

        Assert.Single(folder.TranslationStatus["i18n"]);
        Assert.DoesNotContain("fr", folder.TranslationStatus["i18n"].Keys);
    }

    [Fact]
    public void GetStatusForLocale_ReturnsEmptyDictionaryWhenNoTranslationDirectoriesExist()
    {
        var folder = new ModFolder(new DirectoryInfo("Empty"), "Empty", "Empty");

        Assert.Empty(folder.GetStatusForLocale("pt"));
    }
}

public sealed class WarningCollectorTests
{
    [Fact]
    public void Collect_ReturnsOnlyModsWithWarnings()
    {
        var clean = new ModFolder(new DirectoryInfo("CleanMod"), "CleanMod", "Clean Mod");
        var warned = new ModFolder(new DirectoryInfo("WarnedMod"), "WarnedMod", "Warned Mod");
        warned.Warnings.Add("Missing translation key: title");

        var result = WarningCollector.Collect(new[] { clean, warned }).ToArray();

        var warning = Assert.Single(result);
        Assert.Equal("Warned Mod", warning.ModName);
        Assert.Equal("WarnedMod", warning.RelativePath);
        Assert.Contains("Missing translation key: title", warning.Warnings);
    }

    [Fact]
    public void Collect_ReturnsEmptySequenceWhenNoWarningsExist()
    {
        var folder = new ModFolder(new DirectoryInfo("CleanMod"), "CleanMod", "Clean Mod");

        Assert.Empty(WarningCollector.Collect(new[] { folder }));
    }

    [Fact]
    public void Collect_PreservesInputOrder()
    {
        var first = new ModFolder(new DirectoryInfo("First"), "First", "First");
        var second = new ModFolder(new DirectoryInfo("Second"), "Second", "Second");
        first.Warnings.Add("first");
        second.Warnings.Add("second");

        var result = WarningCollector.Collect(new[] { first, second }).ToArray();

        Assert.Equal(new[] { "First", "Second" }, result.Select(item => item.ModName));
    }
}

public sealed class MarkdownGeneratorTests
{
    [Fact]
    public void GenerateSummary_ContainsModNameAndTranslationStatuses()
    {
        var folder = new ModFolder(new DirectoryInfo("AddMoney"), "AddMoney", "Add Money");
        folder.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["pt"] = TranslationStatusEnum.Complete,
            ["de"] = TranslationStatusEnum.Missing
        };

        var markdown = MarkdownGenerator.GenerateSummary(new[] { folder });

        Assert.Contains("Add Money", markdown);
        Assert.Contains("pt.json", markdown);
        Assert.Contains("✓", markdown);
        Assert.Contains("❑", markdown);
    }

    [Fact]
    public void GenerateSummary_IsDeterministicForTheSameInput()
    {
        var folder = new ModFolder(new DirectoryInfo("AddMoney"), "AddMoney", "Add Money");
        folder.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["pt"] = TranslationStatusEnum.Complete,
            ["de"] = TranslationStatusEnum.Incomplete
        };

        Assert.Equal(
            MarkdownGenerator.GenerateSummary(new[] { folder }),
            MarkdownGenerator.GenerateSummary(new[] { folder }));
    }

    [Fact]
    public void GenerateSummary_HandlesEmptyModCollection()
    {
        var markdown = MarkdownGenerator.GenerateSummary(Array.Empty<ModFolder>());

        Assert.Contains("## Translating the mods", markdown);
        Assert.Contains("Translation support", markdown);
        Assert.DoesNotContain("German", markdown);
    }

    [Fact]
    public void TranslationDiagnostic_ToStringOmitsKeyWhenNoKeyIsAvailable()
    {
        var diagnostic = new TranslationDiagnostic(
            TranslationDiagnosticSeverity.Error,
            "INVALID_JSON",
            "i18n/pt.json",
            "pt",
            null,
            "Invalid JSON.");

        string message = diagnostic.ToString();

        Assert.Contains("INVALID_JSON", message);
        Assert.DoesNotContain("Key", message);
    }

    [Fact]
    public void GenerateDiagnostics_FormatsValidationResultsAndHandlesEmptyInput()
    {
        var diagnostic = new TranslationDiagnostic(
            TranslationDiagnosticSeverity.Error,
            "MISSING_KEY",
            "i18n/pt.json",
            "pt",
            "title",
            "The translation is missing a key.",
            3,
            5);

        string markdown = MarkdownGenerator.GenerateDiagnostics(new[] { diagnostic });

        Assert.Contains("## Translation validation", markdown);
        Assert.Contains("i18n/pt.json(3,5)", markdown);
        Assert.Contains("[MISSING_KEY]", markdown);
        Assert.Equal(string.Empty, MarkdownGenerator.GenerateDiagnostics(Array.Empty<TranslationDiagnostic>()));
    }

    [Fact]
    public void GenerateWarnings_ContainsModPathAndWarningDetails()
    {
        var warnings = new[]
        {
            ("AutoWater", "AutoWater", new HashSet<string> { "Missing token {0}" })
        };

        var markdown = MarkdownGenerator.GenerateWarnings(warnings);

        Assert.Contains("AutoWater", markdown);
        Assert.Contains("Missing token {0}", markdown);
    }

    [Fact]
    public void GenerateWarnings_HandlesEmptyCollection()
    {
        Assert.Contains("## Warnings", MarkdownGenerator.GenerateWarnings(
            Array.Empty<(string ModName, string RelativePath, HashSet<string> Warnings)>()));
    }
}
