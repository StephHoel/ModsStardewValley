using TranslationSummary;
using TranslationSummary.Enums;
using Xunit;

namespace ModsStardewValley.Tests.TranslationSummary;

public sealed class MarkdownGeneratorInvalidStatusTests
{
    [Fact]
    public void GenerateSummary_RendersInvalidTranslationsWithWarningSymbol()
    {
        var folder = new ModFolder(new DirectoryInfo("SampleMod"), "SampleMod", "Sample Mod");
        folder.TranslationStatus["i18n"] = new Dictionary<string, TranslationStatusEnum>
        {
            ["pt"] = TranslationStatusEnum.Invalid
        };

        string markdown = MarkdownGenerator.GenerateSummary(new[] { folder });

        Assert.Contains("⚠", markdown);
    }
}
