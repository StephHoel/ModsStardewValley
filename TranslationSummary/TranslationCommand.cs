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

            ModFolder[] modFolders = ModScanner.GetModFolders(rootDirectory, Constants.RenameMods);
            TranslationValidationResult validation = TranslationValidator.Validate(modFolders);

            foreach (TranslationDiagnostic diagnostic in validation.Diagnostics)
                output(diagnostic.ToString());

            if (checkMode)
            {
                output(validation.HasErrors
                    ? "Translation validation failed."
                    : "Translation validation completed successfully.");
                return validation.HasErrors ? 1 : 0;
            }

            string readmePath = Path.Combine(rootDirectory, "README.md");
            string generatedContent = MarkdownGenerator.GenerateManagedSection(modFolders, validation);
            bool changed = ReadmeSectionUpdater.Update(readmePath, generatedContent);

            output(changed
                ? $"Translation summary was updated in: {readmePath}"
                : $"Translation summary is already up to date: {readmePath}");

            return validation.HasErrors ? 1 : 0;
        }
        catch (Exception exception)
        {
            output($"ERROR: {exception.Message}");
            return 2;
        }
    }
}
