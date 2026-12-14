using TranslationSummary;
using TranslationSummary.Enums;
using Xunit;

namespace ModsStardewValley.Tests.TranslationSummary;

public sealed class MarkdownGeneratorDynamicStatusTests
{
    [Fact]
    public void GenerateSummary_UsesOnlyDiscoveredLocalesAndMarksModsWithoutSupport()
    {
        var translated = new ModFolder(new DirectoryInfo("Translated"), "Translated", "Translated Mod");
        translated.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["xx-YY"] = TranslationStatusEnum.Complete
        };
        var unsupported = new ModFolder(new DirectoryInfo("Unsupported"), "Unsupported", "Unsupported Mod");

        string markdown = MarkdownGenerator.GenerateSummary(new[] { unsupported, translated });

        Assert.Contains("xx-YY", markdown);
        Assert.DoesNotContain("German", markdown);
        Assert.Contains("—", markdown);
    }

    [Fact]
    public void GenerateSummary_RendersMissingReferenceAndNoTranslationsStates()
    {
        var missingReference = new ModFolder(new DirectoryInfo("Missing"), "Missing", "Missing Reference");
        missingReference.TranslationDirs.Add(new DirectoryInfo("Missing/i18n"));
        missingReference.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>();
        missingReference.TranslationDirectoryStatuses["i18n"] = TranslationDirectoryStatusEnum.MissingReference;

        var noTranslations = new ModFolder(new DirectoryInfo("Empty"), "Empty", "No Translations");
        noTranslations.TranslationDirs.Add(new DirectoryInfo("Empty/i18n"));
        noTranslations.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>();
        noTranslations.TranslationDirectoryStatuses["i18n"] = TranslationDirectoryStatusEnum.NoTranslations;

        string markdown = MarkdownGenerator.GenerateSummary(new[] { missingReference, noTranslations });

        Assert.Contains("Invalid reference", markdown);
        Assert.Contains("No translations", markdown);
    }

    [Fact]
    public void GenerateManagedSection_ContainsWarningsErrorsAndSummaryInsideOneGeneratedBlock()
    {
        var mod = new ModFolder(new DirectoryInfo("Sample"), "Sample", "Sample Mod");
        mod.Warnings.Add("TODO marker found.");
        mod.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["xx"] = TranslationStatusEnum.Incomplete
        };
        var validation = new TranslationValidationResult(new[]
        {
            new TranslationDiagnostic(
                TranslationDiagnosticSeverity.Error,
                "MISSING_KEY",
                "i18n/xx.json",
                "xx",
                "title",
                "Missing title.")
        });

        string markdown = MarkdownGenerator.GenerateManagedSection(new[] { mod }, validation);

        Assert.Contains("## Warnings", markdown);
        Assert.Contains("TODO marker found.", markdown);
        Assert.Contains("## Translation validation", markdown);
        Assert.Contains("MISSING_KEY", markdown);
        Assert.Contains("## Translating the mods", markdown);
    }
}
