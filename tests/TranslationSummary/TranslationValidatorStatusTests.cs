using TranslationSummary;
using TranslationSummary.Enums;
using Xunit;

namespace ModsStardewValley.Tests.TranslationSummary;

public sealed class TranslationValidatorStatusTests
{
    [Fact]
    public void Validate_DistinguishesUnsupportedMissingReferenceAndNoTranslations()
    {
        using var directory = new TemporaryDirectory();
        var unsupported = CreateMod(directory.Path, "Unsupported");
        var missingReference = CreateMod(directory.Path, "MissingReference");
        var noTranslations = CreateMod(directory.Path, "NoTranslations");
        var hasTranslations = CreateMod(directory.Path, "HasTranslations");

        var missingI18n = Directory.CreateDirectory(Path.Combine(missingReference.FullName, "i18n"));
        var emptyReference = Directory.CreateDirectory(Path.Combine(noTranslations.FullName, "i18n"));
        File.WriteAllText(Path.Combine(emptyReference.FullName, "default.json"), "{\"title\":\"Title\"}");
        var translated = Directory.CreateDirectory(Path.Combine(hasTranslations.FullName, "i18n"));
        File.WriteAllText(Path.Combine(translated.FullName, "default.json"), "{\"title\":\"Title\"}");
        File.WriteAllText(Path.Combine(translated.FullName, "pt.json"), "{\"title\":\"Título\"}");

        var mods = new[]
        {
            new ModFolder(unsupported, "Unsupported", "Unsupported"),
            new ModFolder(missingReference, "MissingReference", "Missing Reference"),
            new ModFolder(noTranslations, "NoTranslations", "No Translations"),
            new ModFolder(hasTranslations, "HasTranslations", "Has Translations")
        };
        mods[1].TranslationDirs.Add(missingI18n);
        mods[2].TranslationDirs.Add(emptyReference);
        mods[3].TranslationDirs.Add(translated);

        TranslationValidationResult result = TranslationValidator.Validate(mods);

        Assert.False(mods[0].HasTranslationSupport);
        Assert.Empty(mods[0].TranslationDirectoryStatuses);
        Assert.True(mods[1].HasTranslationSupport);
        Assert.Equal(
            TranslationDirectoryStatusEnum.MissingReference,
            mods[1].TranslationDirectoryStatuses["i18n"]);
        Assert.Equal(
            TranslationDirectoryStatusEnum.NoTranslations,
            mods[2].TranslationDirectoryStatuses["i18n"]);
        Assert.Equal(
            TranslationDirectoryStatusEnum.HasTranslations,
            mods[3].TranslationDirectoryStatuses["i18n"]);
        Assert.Contains(result.Diagnostics, item => item.Code == "REFERENCE_FILE_MISSING");
    }

    [Fact]
    public void Validate_MarksInvalidReferenceAndLocaleFilesAsInvalid()
    {
        using var directory = new TemporaryDirectory();
        var modDirectory = CreateMod(directory.Path, "Invalid");
        var i18n = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "i18n"));
        File.WriteAllText(Path.Combine(i18n.FullName, "default.json"), "{ invalid json");
        File.WriteAllText(Path.Combine(i18n.FullName, "pt.json"), "{\"title\":\"Título\"}");

        var mod = new ModFolder(modDirectory, "Invalid", "Invalid");
        mod.TranslationDirs.Add(i18n);

        TranslationValidator.Validate(new[] { mod });

        Assert.Equal(
            TranslationDirectoryStatusEnum.InvalidReference,
            mod.TranslationDirectoryStatuses["i18n"]);
        Assert.Equal(TranslationStatusEnum.Invalid, mod.TranslationStatus["i18n"]["pt"]);
    }

    [Fact]
    public void Validate_MarksTodoTranslationsIncompleteAndClearsPreviousWarnings()
    {
        using var directory = new TemporaryDirectory();
        var modDirectory = CreateMod(directory.Path, "Todo");
        var i18n = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "i18n"));
        File.WriteAllText(Path.Combine(i18n.FullName, "default.json"), "{\"title\":\"Title\"}");
        File.WriteAllText(Path.Combine(i18n.FullName, "pt.json"), "{\"title\":\"// TODO translate\"}");

        var mod = new ModFolder(modDirectory, "Todo", "Todo");
        mod.TranslationDirs.Add(i18n);

        TranslationValidator.Validate(new[] { mod });
        string[] firstWarnings = mod.Warnings.ToArray();
        TranslationValidator.Validate(new[] { mod });

        Assert.Equal(TranslationStatusEnum.Incomplete, mod.TranslationStatus["i18n"]["pt"]);
        Assert.Single(mod.Warnings);
        Assert.Equal(firstWarnings, mod.Warnings);
    }

    [Fact]
    public void Validate_ReturnsMissingForUndiscoveredLocalesWithoutInventingTranslationFiles()
    {
        using var directory = new TemporaryDirectory();
        var modDirectory = CreateMod(directory.Path, "MissingLocale");
        var i18n = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "i18n"));
        File.WriteAllText(Path.Combine(i18n.FullName, "default.json"), "{\"title\":\"Title\"}");

        var mod = new ModFolder(modDirectory, "MissingLocale", "Missing Locale");
        mod.TranslationDirs.Add(i18n);

        TranslationValidator.Validate(new[] { mod });

        Assert.Equal(TranslationStatusEnum.Missing, mod.GetStatusForLocale("pt")["i18n"]);
        Assert.DoesNotContain("pt", mod.TranslationStatus["i18n"].Keys);
    }

    [Fact]
    public void Validate_MarksReferenceInvalidWhenDefaultContainsDuplicateKeys()
    {
        using var directory = new TemporaryDirectory();
        var modDirectory = CreateMod(directory.Path, "DuplicateReference");
        var i18n = Directory.CreateDirectory(Path.Combine(modDirectory.FullName, "i18n"));
        File.WriteAllText(Path.Combine(i18n.FullName, "default.json"),
            @"{""title"":""Title"",""TITLE"":""Duplicate""}");
        File.WriteAllText(Path.Combine(i18n.FullName, "pt.json"), @"{""title"":""Título""}");

        var mod = new ModFolder(modDirectory, "DuplicateReference", "Duplicate Reference");
        mod.TranslationDirs.Add(i18n);

        TranslationValidationResult result = TranslationValidator.Validate(new[] { mod });

        Assert.Contains(result.Diagnostics, item => item.Code == "DUPLICATE_KEY");
        Assert.Equal(
            TranslationDirectoryStatusEnum.InvalidReference,
            mod.TranslationDirectoryStatuses["i18n"]);
        Assert.Equal(TranslationStatusEnum.Invalid, mod.TranslationStatus["i18n"]["pt"]);
    }

    private static DirectoryInfo CreateMod(string root, string name)
    {
        return Directory.CreateDirectory(Path.Combine(root, name));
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
