using System.Text;

namespace TranslationSummary;

public static class TranslationCommand
{
    public static int Run(
        string[] args,
        string? defaultRootDirectory = null,
        Action<string>? writeLine = null)
    {
        ArgumentNullException.ThrowIfNull(args);
        var output = writeLine ?? Console.WriteLine;

        bool checkMode = args.Length > 0 && args[0] == "--check";
        if ((!checkMode && args.Length > 0) || (checkMode && args.Length > 2))
        {
            output("Usage: TranslationSummary [--check [directory]]");
            return 2;
        }

        string rootDirectory = checkMode && args.Length == 2
            ? Path.GetFullPath(args[1])
            : Path.GetFullPath(defaultRootDirectory
                ?? Path.Combine(AppContext.BaseDirectory, "../../../../"));

        try
        {
            if (!Directory.Exists(rootDirectory))
            {
                output($"ERROR: Directory does not exist: {rootDirectory}");
                return 2;
            }

            var modFolders = ModScanner.GetModFolders(rootDirectory, Constants.RenameMods);
            if (!checkMode)
                ModScanner.PopulateTranslationStatus(modFolders, Constants.Languages);

            var validation = TranslationValidator.Validate(modFolders);

            foreach (var diagnostic in validation.Diagnostics)
                output(diagnostic.ToString());

            if (checkMode)
            {
                output(validation.HasErrors
                    ? "Translation validation failed."
                    : "Translation validation completed successfully.");
                return validation.HasErrors ? 1 : 0;
            }

            var warnings = WarningCollector.Collect(modFolders);
            var markdown = new StringBuilder();
            markdown.AppendLine(Constants.InitReadme.Trim() + "\n");

            if (warnings.Any())
                markdown.Append(MarkdownGenerator.GenerateWarnings(warnings));

            markdown.Append(MarkdownGenerator.GenerateDiagnostics(
                validation.Diagnostics.Where(item => item.Severity == TranslationDiagnosticSeverity.Error)));
            markdown.Append(MarkdownGenerator.GenerateSummary(modFolders));
            markdown.AppendLine(Constants.FinalReadme.Trim());

            string readmePath = Path.Combine(rootDirectory, "README.md");
            File.WriteAllText(readmePath, markdown.ToString(), Encoding.UTF8);
            output($"Translation summary and warnings were written to: {readmePath}");

            return validation.HasErrors ? 1 : 0;
        }
        catch (Exception exception)
        {
            output($"ERROR: {exception.Message}");
            return 2;
        }
    }
}