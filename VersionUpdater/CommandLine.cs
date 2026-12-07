using VersionUpdater.Models;
using VersionUpdater.Services;

namespace VersionUpdater;

internal static class CommandLine
{
    private static readonly string[] ReleaseTypeOptions = { "patch", "minor", "major", "specific" };

    public static int Run(string[] args)
    {
        try
        {
            var rootDirectory = FindRepositoryRoot();
            var discoveryService = new ProjectDiscoveryService();
            var updateService = new VersionUpdateService();

            if (args.Length == 0 || args.Length == 1 && args[0] == "--interactive")
            {
                return RunInteractive(rootDirectory, discoveryService, updateService);
            }

            if (args.Contains("--help", StringComparer.OrdinalIgnoreCase) ||
                args.Contains("-h", StringComparer.OrdinalIgnoreCase))
            {
                PrintUsage();
                return 0;
            }

            var options = ParseArguments(args);
            var projects = discoveryService.Discover(rootDirectory);
            var project = projects.SingleOrDefault(item =>
                string.Equals(item.Name, options.Project, StringComparison.OrdinalIgnoreCase));

            if (project is null)
            {
                throw new ArgumentException(
                    $"Projeto '{options.Project}' não encontrado. Use --help para consultar o uso.");
            }

            var releaseType = ParseReleaseType(options.Type);
            var updatedVersion = updateService.Update(project, releaseType, options.Version);

            Console.WriteLine($"{project.Name}: {updatedVersion.PreviousVersion} -> {updatedVersion.NewVersion}");
            return 0;
        }
        catch (Exception exception) when (exception is ArgumentException
                                           or InvalidOperationException
                                           or IOException
                                           or UnauthorizedAccessException
                                           or System.Xml.XmlException)
        {
            Console.Error.WriteLine($"Erro: {exception.Message}");
            return 1;
        }
    }

    private static int RunInteractive(
        string rootDirectory,
        ProjectDiscoveryService discoveryService,
        VersionUpdateService updateService)
    {
        var projects = discoveryService.Discover(rootDirectory);
        if (projects.Count == 0)
        {
            Console.WriteLine("Nenhum projeto com manifesto e arquivo .csproj correspondente foi encontrado.");
            return 1;
        }

        Console.WriteLine("=== Atualizador de versão dos mods ===");
        Console.WriteLine();
        Console.WriteLine("Selecione o projeto:");

        for (var index = 0; index < projects.Count; index++)
        {
            Console.WriteLine($"{index + 1}. {projects[index].Name}");
        }

        var projectIndex = ReadSelection(projects.Count);
        if (projectIndex is null)
        {
            return Cancel();
        }

        var project = projects[projectIndex.Value];
        Console.WriteLine();
        Console.WriteLine($"Projeto selecionado: {project.Name}");
        Console.WriteLine("Selecione o tipo de atualização:");
        Console.WriteLine("1. Patch      (1.2.3 -> 1.2.4)");
        Console.WriteLine("2. Minor      (1.2.3 -> 1.3.0)");
        Console.WriteLine("3. Major      (1.2.3 -> 2.0.0)");
        Console.WriteLine("4. Específica (informar a versão)");

        var releaseIndex = ReadSelection(ReleaseTypeOptions.Length);
        if (releaseIndex is null)
        {
            return Cancel();
        }

        var releaseType = ParseReleaseType(ReleaseTypeOptions[releaseIndex.Value]);
        string? specificVersion = null;

        if (releaseType == ReleaseType.Specific)
        {
            Console.Write("Informe a nova versão (MAJOR.MINOR.PATCH): ");
            specificVersion = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(specificVersion))
            {
                Console.WriteLine("Operação cancelada: nenhuma versão foi informada.");
                return 1;
            }
        }

        var currentVersion = updateService.ReadCurrentVersion(project);
        var newVersion = VersionUpdateService.CalculateVersion(currentVersion, releaseType, specificVersion);

        Console.WriteLine();
        Console.WriteLine($"Projeto: {project.Name}");
        Console.WriteLine($"Versão atual: {currentVersion}");
        Console.WriteLine($"Nova versão: {newVersion}");
        Console.WriteLine("1. Confirmar atualização");
        Console.WriteLine("2. Cancelar");

        var confirmation = ReadSelection(2);
        if (confirmation != 0)
        {
            return Cancel();
        }

        updateService.WriteVersion(project, newVersion);
        Console.WriteLine($"Versão atualizada com sucesso: {project.Name} {currentVersion} -> {newVersion}");
        return 0;
    }

    private static int? ReadSelection(int optionCount)
    {
        while (true)
        {
            Console.Write($"Digite uma opção (1-{optionCount}): ");
            var input = Console.ReadLine();

            if (input is null)
            {
                return null;
            }

            if (int.TryParse(input, out var selected) && selected >= 1 && selected <= optionCount)
            {
                return selected - 1;
            }

            Console.WriteLine("Opção inválida. Tente novamente.");
        }
    }

    private static int Cancel()
    {
        Console.WriteLine("Operação cancelada. Nenhum arquivo foi alterado.");
        return 0;
    }

    private static ReleaseType ParseReleaseType(string value)
    {
        return value.Trim().ToLowerInvariant() switch
        {
            "patch" => ReleaseType.Patch,
            "minor" => ReleaseType.Minor,
            "major" => ReleaseType.Major,
            "specific" or "especifico" or "específico" => ReleaseType.Specific,
            _ => throw new ArgumentException(
                $"Tipo de versão inválido: '{value}'. Use patch, minor, major ou specific.")
        };
    }

    private static CommandLineOptions ParseArguments(string[] args)
    {
        string? project = null;
        string? type = null;
        string? version = null;

        for (var index = 0; index < args.Length; index++)
        {
            var option = args[index];
            if (index + 1 >= args.Length || args[index + 1].StartsWith("--", StringComparison.Ordinal))
            {
                throw new ArgumentException($"O parâmetro '{option}' exige um valor.");
            }

            var value = args[++index];
            switch (option.ToLowerInvariant())
            {
                case "--project":
                case "--projeto":
                case "-p":
                    project = value;
                    break;
                case "--type":
                case "--tipo":
                case "-t":
                    type = value;
                    break;
                case "--version":
                case "--versao":
                case "-v":
                    version = value;
                    break;
                default:
                    throw new ArgumentException($"Parâmetro desconhecido: '{option}'.");
            }
        }

        if (string.IsNullOrWhiteSpace(project) || string.IsNullOrWhiteSpace(type))
        {
            throw new ArgumentException(
                "Informe --project e --type. Para usar os menus numerados, execute sem argumentos ou use --interactive.");
        }

        var parsedType = ParseReleaseType(type);
        if (parsedType == ReleaseType.Specific && string.IsNullOrWhiteSpace(version))
        {
            throw new ArgumentException("O parâmetro --version é obrigatório com --type specific.");
        }

        if (parsedType != ReleaseType.Specific && version is not null)
        {
            throw new ArgumentException("--version só pode ser usado com --type specific.");
        }

        return new CommandLineOptions(project, type, version);
    }

    private static string FindRepositoryRoot()
    {
        return RepositoryRootFinder.Find(new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory });
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Atualizador de versão dos mods");
        Console.WriteLine();
        Console.WriteLine("Uso interativo:");
        Console.WriteLine("  dotnet run --project VersionUpdater");
        Console.WriteLine();
        Console.WriteLine("Uso por linha de comando:");
        Console.WriteLine("  dotnet run --project VersionUpdater -- --project <nome> --type <patch|minor|major|specific> [--version <MAJOR.MINOR.PATCH>]");
        Console.WriteLine();
        Console.WriteLine("Exemplo:");
        Console.WriteLine("  dotnet run --project VersionUpdater -- --project AddMoney --type patch");
    }

    private sealed record CommandLineOptions(string Project, string Type, string? Version);
}


public static class RepositoryRootFinder
{
    public static string Find(IEnumerable<string> startPaths)
    {
        foreach (var startPath in startPaths)
        {
            var directory = new DirectoryInfo(startPath);
            while (directory is not null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "AddMoney", "manifest.json")))
                    return directory.FullName;

                directory = directory.Parent;
            }
        }

        throw new DirectoryNotFoundException(
            "Não foi possível localizar a raiz do repositório. Execute a ferramenta dentro do repositório.");
    }
}
