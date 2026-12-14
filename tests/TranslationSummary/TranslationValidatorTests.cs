using TranslationSummary;
using Xunit;

namespace ModsStardewValley.Tests.TranslationSummary;

public sealed class TranslationValidatorTests
{
    [Fact]
    public void Validate_RejectsNullModCollection()
    {
        Assert.Throws<ArgumentNullException>(() => TranslationValidator.Validate(null!));
    }

    [Fact]
    public void Validate_MarksOnlyTheAffectedModIncompleteWhenFormattingTokensDiffer()
    {
        using var repository = new TemporaryRepository();
        using var secondRepository = new TemporaryRepository();
        var mod = repository.CreateMod(
            "{\"title\":\"Hello {0}\"}",
            "{\"title\":\"Bonjour\"}");
        var secondMod = secondRepository.CreateMod(
            "{\"title\":\"Hello {0}\"}",
            "{\"title\":\"Bonjour {0}\"}");
        var mods = new[] { mod, secondMod };
        var result = TranslationValidator.Validate(mods);

        Assert.Contains(result.Diagnostics, item => item.Code == "TOKEN_MISMATCH");
        Assert.Equal(global::TranslationSummary.Enums.TranslationStatusEnum.Incomplete, mod.GetStatusForLocale("pt")["i18n"]);
        Assert.Equal(global::TranslationSummary.Enums.TranslationStatusEnum.Complete, secondMod.GetStatusForLocale("pt")["i18n"]);
    }

    [Fact]
    public void Validate_CalculatesStatusForDiscoveredLocales()
    {
        using var repository = new TemporaryRepository();
        var mod = repository.CreateMod(
            "{\"title\":\"Hello {0}\"}",
            "{\"title\":\"Bonjour\"}");

        TranslationValidator.Validate(new[] { mod });

        Assert.Equal(
            global::TranslationSummary.Enums.TranslationStatusEnum.Incomplete,
            mod.TranslationStatus["i18n"]["pt"]);
    }

    [Fact]
    public void Validate_AcceptsMatchingKeysAndFormattingTokens()
    {
        using var repository = new TemporaryRepository();
        var mod = repository.CreateMod(
            "{\"title\":\"Hello {0} {{Season}} %s\",\"nested\":{\"text\":\"Value {1}\"}}",
            "{\"title\":\"Bonjour %s {{Season}} {0}\",\"nested\":{\"text\":\"Valeur {1}\"}}");

        var result = TranslationValidator.Validate(new[] { mod });

        Assert.Empty(result.Diagnostics);
        Assert.False(result.HasErrors);
    }

    [Fact]
    public void Validate_ReportsMissingAndAdditionalKeys()
    {
        using var repository = new TemporaryRepository();
        var mod = repository.CreateMod(
            "{\"title\":\"Title\",\"description\":\"Description\"}",
            "{\"title\":\"Titre\",\"obsolete\":\"Ancienne clé\"}");

        var result = TranslationValidator.Validate(new[] { mod });

        Assert.Contains(result.Diagnostics, item => item.Code == "MISSING_KEY" && item.Key == "description");
        Assert.Contains(result.Diagnostics, item => item.Code == "EXTRA_KEY" && item.Key == "obsolete");
        Assert.True(result.HasErrors);
    }

    [Fact]
    public void Validate_ReportsInvalidJsonWithFileAndLineInformation()
    {
        using var repository = new TemporaryRepository();
        var mod = repository.CreateMod(
            "{\"title\":\"Title\"}",
            "{\n  \"title\": \"Titre\",\n");

        var result = TranslationValidator.Validate(new[] { mod });
        var diagnostic = Assert.Single(result.Diagnostics);

        Assert.Equal("INVALID_JSON", diagnostic.Code);
        Assert.Contains("pt.json", diagnostic.FilePath);
        Assert.True(diagnostic.Line.HasValue);
        Assert.True(diagnostic.Column.HasValue);
    }

    [Fact]
    public void Validate_RejectsNonStandardJsonComments()
    {
        using var repository = new TemporaryRepository();
        var mod = repository.CreateMod(
            "{\"title\":\"Title\"}",
            "// comment\n{\"title\":\"Titre\"}");

        var result = TranslationValidator.Validate(new[] { mod });

        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal("INVALID_JSON", diagnostic.Code);
        Assert.True(diagnostic.Line.HasValue);
        Assert.True(diagnostic.Column.HasValue);
    }

    [Fact]
    public void Validate_ReportsInvalidReferenceJson()
    {
        using var repository = new TemporaryRepository();
        var mod = repository.CreateMod("{ invalid json", "{\"title\":\"Titre\"}");

        var result = TranslationValidator.Validate(new[] { mod });

        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal("INVALID_JSON", diagnostic.Code);
        Assert.Contains("default.json", diagnostic.FilePath);
    }

    [Fact]
    public void Validate_ReportsTokenMismatches()
    {
        using var repository = new TemporaryRepository();
        var mod = repository.CreateMod(
            "{\"title\":\"Hello {0} {{Season}} %s\"}",
            "{\"title\":\"Bonjour {1} {{Season}} %s\"}");

        var result = TranslationValidator.Validate(new[] { mod });

        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal("TOKEN_MISMATCH", diagnostic.Code);
        Assert.Equal("title", diagnostic.Key);
    }

    [Fact]
    public void Validate_ReportsTodoMarkersAsWarningsWithoutFailingValidation()
    {
        using var repository = new TemporaryRepository();
        var mod = repository.CreateMod(
            "{\"title\":\"Title\"}",
            "{\"title\":\"// TODO translate\"}");

        var result = TranslationValidator.Validate(new[] { mod });

        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(TranslationDiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("TODO_MARKER", diagnostic.Code);
        Assert.False(result.HasErrors);
    }

    [Fact]
    public void Validate_ReportsNonObjectRootsAndCaseInsensitiveDuplicateKeys()
    {
        using var nonObjectRepository = new TemporaryRepository();
        var nonObjectMod = nonObjectRepository.CreateMod(
            "{\"title\":\"Title\"}",
            "[\"not an object\"]");

        var nonObjectResult = TranslationValidator.Validate(new[] { nonObjectMod });
        Assert.Equal("JSON_ROOT_NOT_OBJECT", Assert.Single(nonObjectResult.Diagnostics).Code);

        using var duplicateRepository = new TemporaryRepository();
        var duplicateMod = duplicateRepository.CreateMod(
            "{\"title\":\"Title\"}",
            "{\"title\":\"Titre\",\"TITLE\":\"Titre\"}");

        var duplicateResult = TranslationValidator.Validate(new[] { duplicateMod });
        Assert.Contains(duplicateResult.Diagnostics, item => item.Code == "DUPLICATE_KEY");

        using var exactDuplicateRepository = new TemporaryRepository();
        var exactDuplicateMod = exactDuplicateRepository.CreateMod(
            "{\"title\":\"Title\"}",
            "{\"title\":\"Titre\",\"title\":\"Autre titre\"}");

        var exactDuplicateResult = TranslationValidator.Validate(new[] { exactDuplicateMod });
        Assert.Equal("INVALID_JSON", Assert.Single(exactDuplicateResult.Diagnostics).Code);
    }

    [Fact]
    public void Validate_ReportsMissingReferenceFile()
    {
        using var repository = new TemporaryRepository();
        var translationDirectory = Directory.CreateDirectory(Path.Combine(repository.Path, "i18n"));
        var mod = new ModFolder(new DirectoryInfo(repository.Path), "SampleMod", "Sample Mod");
        mod.TranslationDirs.Add(translationDirectory);

        var result = TranslationValidator.Validate(new[] { mod });

        Assert.Equal("REFERENCE_FILE_MISSING", Assert.Single(result.Diagnostics).Code);
    }

    [Fact]
    public void Validate_ProducesStableDiagnosticOrdering()
    {
        using var repository = new TemporaryRepository();
        var mod = repository.CreateMod(
            "{\"z\":\"{0}\",\"a\":\"{1}\"}",
            "{\"z\":\"{2}\",\"extra\":\"Extra\"}");
        File.WriteAllText(Path.Combine(mod.TranslationDirs[0].FullName, "de.json"),
            "{\"z\":\"{3}\",\"extra\":\"Extra\"}");

        var first = TranslationValidator.Validate(new[] { mod }).Diagnostics.Select(item => item.ToString()).ToArray();
        var second = TranslationValidator.Validate(new[] { mod }).Diagnostics.Select(item => item.ToString()).ToArray();

        Assert.Equal(first, second);
    }

    private sealed class TemporaryRepository : IDisposable
    {
        public TemporaryRepository()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public ModFolder CreateMod(string defaultJson, string translationJson)
        {
            string modPath = System.IO.Path.Combine(Path, "SampleMod");
            var modDirectory = Directory.CreateDirectory(modPath);
            var translationDirectory = Directory.CreateDirectory(System.IO.Path.Combine(modPath, "i18n"));
            File.WriteAllText(System.IO.Path.Combine(translationDirectory.FullName, "default.json"), defaultJson);
            File.WriteAllText(System.IO.Path.Combine(translationDirectory.FullName, "pt.json"), translationJson);

            var mod = new ModFolder(modDirectory, "SampleMod", "Sample Mod");
            mod.TranslationDirs.Add(translationDirectory);
            return mod;
        }

        public void Dispose()
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, recursive: true);
        }
    }
}

public sealed class TranslationCommandTests
{
    [Fact]
    public void Run_CheckModeUsesTheExecutableDirectoryWhenNoDirectoryIsProvided()
    {
        int exitCode = TranslationCommand.Run(new[] { "--check" }, writeLine: _ => { });

        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void Run_DefaultModeReportsTodoMarkersAsWarnings()
    {
        using var repository = new TemporaryRepository();
        string translationPath = System.IO.Path.Combine(repository.Path, "SampleMod", "i18n", "pt.json");
        File.WriteAllText(translationPath, "{\"title\":\"// TODO translate\",\"description\":\"Description\"}");

        int exitCode = TranslationCommand.Run(Array.Empty<string>(), repository.Path, _ => { });
        string readme = File.ReadAllText(System.IO.Path.Combine(repository.Path, "README.md"));

        Assert.Equal(0, exitCode);
        Assert.Contains("## Warnings", readme);
        Assert.Contains("TODO marker", readme);
    }

    [Fact]
    public void Run_DefaultModeReturnsValidationFailureAndStillWritesReport()
    {
        using var repository = new TemporaryRepository(invalidTranslation: true);

        int exitCode = TranslationCommand.Run(Array.Empty<string>(), repository.Path, _ => { });
        string readmePath = System.IO.Path.Combine(repository.Path, "README.md");

        Assert.Equal(1, exitCode);
        Assert.True(File.Exists(readmePath));
        Assert.Contains("## Translation validation", File.ReadAllText(readmePath));
    }

    [Fact]
    public void Run_CheckModeReturnsSuccessWithoutWritingReadme()
    {
        using var repository = new TemporaryRepository();
        var output = new List<string>();
        string readmePath = System.IO.Path.Combine(repository.Path, "README.md");
        File.WriteAllText(readmePath, "existing README");

        int exitCode = TranslationCommand.Run(new[] { "--check" }, repository.Path, output.Add);

        Assert.Equal(0, exitCode);
        Assert.Equal("existing README", File.ReadAllText(readmePath));
        Assert.Contains(output, item => item.Contains("completed successfully", StringComparison.Ordinal));
    }

    [Fact]
    public void Run_CheckModeReturnsValidationFailure()
    {
        using var repository = new TemporaryRepository(invalidTranslation: true);
        var output = new List<string>();

        int exitCode = TranslationCommand.Run(new[] { "--check" }, repository.Path, output.Add);

        Assert.Equal(1, exitCode);
        Assert.Contains(output, item => item.Contains("MISSING_KEY", StringComparison.Ordinal));
    }

    [Fact]
    public void Run_CheckModeAcceptsAnExplicitDirectory()
    {
        using var repository = new TemporaryRepository();
        var output = new List<string>();

        int exitCode = TranslationCommand.Run(
            new[] { "--check", repository.Path },
            writeLine: output.Add);

        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void Run_ReturnsOperationalErrorForMissingDirectory()
    {
        string missingPath = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            Guid.NewGuid().ToString("N"));

        int exitCode = TranslationCommand.Run(new[] { "--check", missingPath }, writeLine: _ => { });

        Assert.Equal(2, exitCode);
    }

    [Fact]
    public void Run_ReturnsUsageErrorForUnsupportedArguments()
    {
        int unknownArgument = TranslationCommand.Run(new[] { "--unknown" }, writeLine: _ => { });
        int tooManyArguments = TranslationCommand.Run(new[] { "--check", ".", "extra" }, writeLine: _ => { });

        Assert.Equal(2, unknownArgument);
        Assert.Equal(2, tooManyArguments);
    }

    [Fact]
    public void Run_ReturnsOperationalErrorWhenManifestIsInvalid()
    {
        using var repository = new TemporaryRepository();
        File.WriteAllText(
            System.IO.Path.Combine(repository.Path, "SampleMod", "manifest.json"),
            "{ invalid json");

        int exitCode = TranslationCommand.Run(new[] { "--check" }, repository.Path, _ => { });

        Assert.Equal(2, exitCode);
    }

    [Fact]
    public void Run_UsesConsoleOutputWhenNoWriterIsProvided()
    {
        using var repository = new TemporaryRepository();

        int exitCode = TranslationCommand.Run(new[] { "--check" }, repository.Path);

        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void Run_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => TranslationCommand.Run(null!));
    }

    [Fact]
    public void Run_DefaultModePreservesContentOutsideManagedSection()
    {
        using var repository = new TemporaryRepository();

        int exitCode = TranslationCommand.Run(Array.Empty<string>(), repository.Path, _ => { });
        string readme = File.ReadAllText(System.IO.Path.Combine(repository.Path, "README.md"));

        Assert.Equal(0, exitCode);
        Assert.StartsWith("# Repository introduction" + Environment.NewLine, readme);
        Assert.Contains(string.Join(Environment.NewLine, new[]
        {
            "## Repository notes",
            string.Empty,
            "Keep this content."
        }), readme);
        Assert.Contains("## Translating the mods", readme);
        Assert.DoesNotContain("Old generated section", readme);
    }

    [Fact]
    public void Run_DefaultModeReturnsOperationalErrorWhenReadmeMarkersAreInvalid()
    {
        using var repository = new TemporaryRepository();
        string readmePath = System.IO.Path.Combine(repository.Path, "README.md");
        File.WriteAllText(readmePath, "README without markers");
        byte[] original = File.ReadAllBytes(readmePath);

        int exitCode = TranslationCommand.Run(Array.Empty<string>(), repository.Path, _ => { });

        Assert.Equal(2, exitCode);
        Assert.Equal(original, File.ReadAllBytes(readmePath));
    }

    [Fact]
    public void Run_GeneratesReadmeInDefaultMode()
    {
        using var repository = new TemporaryRepository();
        var output = new List<string>();

        int exitCode = TranslationCommand.Run(Array.Empty<string>(), repository.Path, output.Add);

        Assert.Equal(0, exitCode);
        Assert.True(File.Exists(System.IO.Path.Combine(repository.Path, "README.md")));
        Assert.Contains(output, item => item.Contains("README.md", StringComparison.Ordinal));
    }

    private sealed class TemporaryRepository : IDisposable
    {
        public TemporaryRepository(bool invalidTranslation = false)
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            var modDirectory = Directory.CreateDirectory(System.IO.Path.Combine(Path, "SampleMod"));
            var translationDirectory = Directory.CreateDirectory(System.IO.Path.Combine(modDirectory.FullName, "i18n"));
            File.WriteAllText(
                System.IO.Path.Combine(modDirectory.FullName, "manifest.json"),
                "{\"UniqueId\":\"Example.Sample\",\"Name\":\"Sample Mod\"}");
            File.WriteAllText(
                System.IO.Path.Combine(translationDirectory.FullName, "default.json"),
                "{\"title\":\"Title\",\"description\":\"Description\"}");
            File.WriteAllText(
                System.IO.Path.Combine(translationDirectory.FullName, "pt.json"),
                invalidTranslation ? "{\"title\":\"Título\"}" : "{\"title\":\"Título\",\"description\":\"Descrição\"}");
            string readmeTemplate = string.Join(Environment.NewLine, new[]
            {
                "# Repository introduction",
                string.Empty,
                "<!-- TRANSLATIONS:START -->",
                "Old generated section",
                "<!-- TRANSLATIONS:END -->",
                string.Empty,
                "## Repository notes",
                string.Empty,
                "Keep this content.",
                string.Empty
            });
            File.WriteAllText(System.IO.Path.Combine(Path, "README.md"), readmeTemplate);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, recursive: true);
        }
    }
}