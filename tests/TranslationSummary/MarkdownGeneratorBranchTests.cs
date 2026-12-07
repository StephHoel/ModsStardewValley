using TranslationSummary;
using TranslationSummary.Enums;
using Xunit;

namespace ModsStardewValley.Tests.TranslationSummary;

public sealed class MarkdownGeneratorBranchTests
{
    [Fact]
    public void GenerateSummary_UsesRowsPerModWhenModCountExceedsLocaleCount()
    {
        var folders = Enumerable.Range(1, 12)
            .Select(index => new ModFolder(
                new DirectoryInfo($"Mod{index}"),
                $"Mod{index}",
                $"Mod {index:00}"))
            .ToArray();

        folders[0].TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["pt"] = TranslationStatusEnum.Complete,
            ["pl"] = TranslationStatusEnum.Complete
        };

        var markdown = MarkdownGenerator.GenerateSummary(folders);

        Assert.Contains("Mod 01", markdown);
        Assert.Contains("Mod 12", markdown);
        Assert.Contains("Portuguese", markdown);
        Assert.Contains("[✓](Mod1/i18n/pt.json)", markdown);
        Assert.Contains("[Polish]", markdown);
        Assert.Contains("[Polish]: https://www.nexusmods.com/stardewvalley/mods/3616", markdown);
    }

    [Fact]
    public void GenerateSummary_UsesLocaleRowsAndDisplaysUnknownLocales()
    {
        var folder = new ModFolder(new DirectoryInfo("Sample"), "Sample", "Sample Mod");
        folder.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["xx"] = TranslationStatusEnum.Complete
        };

        var markdown = MarkdownGenerator.GenerateSummary(new[] { folder });

        Assert.Contains("Sample Mod", markdown);
        Assert.Contains("xx", markdown);
        Assert.Contains("[✓](Sample/i18n/xx.json)", markdown);
    }

    [Fact]
    public void GenerateSummary_HandlesEmptyAndNullDisplayValues()
    {
        var emptyMarkdown = MarkdownGenerator.GenerateSummary(Array.Empty<ModFolder>());
        Assert.Contains("## Translating the mods", emptyMarkdown);

        var folder = new ModFolder(new DirectoryInfo("NullName"), "NullName", null!);
        var markdown = MarkdownGenerator.GenerateSummary(new[] { folder });

        Assert.Contains("## Translating the mods", markdown);
    }

    [Fact]
    public void GenerateSummary_UsesUnknownLocaleColumnAndHandlesNullModName()
    {
        var folders = Enumerable.Range(1, 12)
            .Select(index => new ModFolder(
                new DirectoryInfo($"Mod{index}"),
                $"Mod{index}",
                $"Mod {index:00}"))
            .ToArray();

        folders[0] = new ModFolder(new DirectoryInfo("Sample"), "Sample", null!);
        folders[0].TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["xx"] = TranslationStatusEnum.Complete
        };

        var markdown = MarkdownGenerator.GenerateSummary(folders);

        Assert.Contains("xx", markdown);
        Assert.Contains("[✓](Sample/i18n/xx.json)", markdown);
    }

    [Fact]
    public void GenerateSummary_EncodesSpecialCharactersInTranslationLinks()
    {
        var folder = new ModFolder(
            new DirectoryInfo("Sample"),
            "Mods/[Sample Mod]",
            "Sample Mod");
        folder.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["pt"] = TranslationStatusEnum.Complete
        };

        var folders = Enumerable.Range(1, 12)
            .Select(index => new ModFolder(
                new DirectoryInfo($"Mod{index}"),
                $"Mod{index}",
                $"Mod {index:00}"))
            .ToArray();
        folders[0] = folder;

        var markdown = MarkdownGenerator.GenerateSummary(folders);

        Assert.Contains("[✓](Mods/%5BSample%20Mod%5D/i18n/pt.json)", markdown);
    }
}
