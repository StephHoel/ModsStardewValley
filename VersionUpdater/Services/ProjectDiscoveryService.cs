using VersionUpdater.Models;

namespace VersionUpdater.Services;

public sealed class ProjectDiscoveryService
{
    public IReadOnlyList<ModProject> Discover(string rootDirectory)
    {
        if (!Directory.Exists(rootDirectory))
        {
            throw new DirectoryNotFoundException($"Diretório não encontrado: {rootDirectory}");
        }

        return Directory.GetDirectories(rootDirectory)
            .Select(directory =>
            {
                var name = Path.GetFileName(directory);
                var projectFile = Path.Combine(directory, $"{name}.csproj");
                var manifestFile = Path.Combine(directory, "manifest.json");

                return new ModProject(name, directory, projectFile, manifestFile);
            })
            .Where(project => File.Exists(project.ProjectFilePath) && File.Exists(project.ManifestFilePath))
            .OrderBy(project => project.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
