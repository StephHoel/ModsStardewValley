using System.Xml.Linq;
using VersionUpdater.Models;
using VersionUpdater.Services;
using Xunit;

namespace ModsStardewValley.Tests.VersionUpdater;

public sealed class VersionUpdateServiceTests
{
    [Theory]
    [InlineData("1.2.3", ReleaseType.Patch, null, "1.2.4")]
    [InlineData("1.2.3", ReleaseType.Minor, null, "1.3.0")]
    [InlineData("1.2.3", ReleaseType.Major, null, "2.0.0")]
    [InlineData("1.2.3", ReleaseType.Specific, "4.5.6", "4.5.6")]
    public void CalculateVersion_ReturnsExpectedVersion(
        string currentVersion,
        ReleaseType releaseType,
        string? specificVersion,
        string expected)
    {
        var result = VersionUpdateService.CalculateVersion(currentVersion, releaseType, specificVersion);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("1.2")]
    [InlineData("1.2.3.4")]
    [InlineData("-1.2.3")]
    [InlineData("01.2.3")]
    [InlineData("v1.2.3")]
    public void CalculateVersion_RejectsInvalidCurrentVersion(string currentVersion)
    {
        Assert.Throws<ArgumentException>(() =>
            VersionUpdateService.CalculateVersion(currentVersion, ReleaseType.Patch));
    }

    [Fact]
    public void CalculateVersion_RequiresSpecificVersion()
    {
        Assert.Throws<ArgumentException>(() =>
            VersionUpdateService.CalculateVersion("1.2.3", ReleaseType.Specific));
    }

    [Fact]
    public void CalculateVersion_RejectsInvalidSpecificVersion()
    {
        Assert.Throws<ArgumentException>(() =>
            VersionUpdateService.CalculateVersion("1.2.3", ReleaseType.Specific, "2.0"));
    }

    [Fact]
    public void Update_ChangesOnlyProjectVersionAndKeepsManifestUntouched()
    {
        using var directory = new TemporaryDirectory();
        var project = CreateProject(directory.Path);
        var manifestBefore = File.ReadAllBytes(project.ManifestFilePath);

        var result = new VersionUpdateService().Update(project, ReleaseType.Minor);

        Assert.Equal("1.2.3", result.PreviousVersion);
        Assert.Equal("1.3.0", result.NewVersion);
        Assert.Equal(manifestBefore, File.ReadAllBytes(project.ManifestFilePath));

        var document = XDocument.Load(project.ProjectFilePath);
        Assert.Equal("1.3.0", document.Descendants().Single(element => element.Name.LocalName == "Version").Value);
        Assert.Equal("KeepThisValue", document.Descendants().Single(element => element.Name.LocalName == "AssemblyName").Value);
    }

    [Fact]
    public void ReadCurrentVersion_RejectsMultipleVersionElements()
    {
        using var directory = new TemporaryDirectory();
        var project = CreateProject(directory.Path);
        File.WriteAllText(project.ProjectFilePath,
            "<Project><PropertyGroup><Version>1.2.3</Version><Version>1.2.4</Version></PropertyGroup></Project>");

        Assert.Throws<InvalidOperationException>(() =>
            new VersionUpdateService().ReadCurrentVersion(project));
    }

    private static ModProject CreateProject(string root)
    {
        var projectDirectory = Directory.CreateDirectory(Path.Combine(root, "SampleMod")).FullName;
        var projectPath = Path.Combine(projectDirectory, "SampleMod.csproj");
        var manifestPath = Path.Combine(projectDirectory, "manifest.json");

        File.WriteAllText(projectPath,
            "<Project>\n  <PropertyGroup>\n    <Version>1.2.3</Version>\n    <AssemblyName>KeepThisValue</AssemblyName>\n  </PropertyGroup>\n</Project>");
        File.WriteAllText(manifestPath, "{\"Name\":\"Sample Mod\",\"Version\":\"%ProjectVersion%\"}");

        return new ModProject("SampleMod", projectDirectory, projectPath, manifestPath);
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
            {
                Directory.Delete(Path, recursive: true);
            }
        }
    }
}

public sealed class ProjectDiscoveryServiceTests
{
    [Fact]
    public void Discover_ReturnsOnlyDirectoriesWithMatchingProjectAndManifest()
    {
        var temporaryPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var root = Directory.CreateDirectory(temporaryPath);

        try
        {
            var valid = Directory.CreateDirectory(Path.Combine(root.FullName, "ValidMod"));
            File.WriteAllText(Path.Combine(valid.FullName, "ValidMod.csproj"), "<Project />");
            File.WriteAllText(Path.Combine(valid.FullName, "manifest.json"), "{}");

            var missingManifest = Directory.CreateDirectory(Path.Combine(root.FullName, "MissingManifest"));
            File.WriteAllText(Path.Combine(missingManifest.FullName, "MissingManifest.csproj"), "<Project />");

            var missingProject = Directory.CreateDirectory(Path.Combine(root.FullName, "MissingProject"));
            File.WriteAllText(Path.Combine(missingProject.FullName, "manifest.json"), "{}");

            var result = new ProjectDiscoveryService().Discover(root.FullName);

            Assert.Single(result);
            Assert.Equal("ValidMod", result[0].Name);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }
}
