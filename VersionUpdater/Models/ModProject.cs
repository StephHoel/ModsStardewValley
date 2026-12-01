namespace VersionUpdater.Models;

public sealed record ModProject(string Name, string DirectoryPath, string ProjectFilePath, string ManifestFilePath);

public sealed record VersionUpdateResult(string PreviousVersion, string NewVersion);
