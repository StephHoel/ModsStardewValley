using VersionUpdater.Models;
using VersionUpdater.Services;
using Xunit;

namespace ModsStardewValley.Tests.VersionUpdater;

public sealed class VersionUpdateEdgeCaseTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("1")]
    [InlineData("1.2")]
    [InlineData("1.2.3.4")]
    [InlineData("01.2.3")]
    [InlineData("1.02.3")]
    [InlineData("1.2.03")]
    [InlineData("-1.2.3")]
    [InlineData("v1.2.3")]
    [InlineData("1.2.3-beta")]
    public void CalculateVersion_RejectsInvalidSpecificVersions(string version)
    {
        Assert.Throws<ArgumentException>(() =>
            VersionUpdateService.CalculateVersion("1.2.3", ReleaseType.Specific, version));
    }

    [Theory]
    [InlineData(ReleaseType.Patch, "1.2.2147483647")]
    [InlineData(ReleaseType.Minor, "1.2147483647.0")]
    [InlineData(ReleaseType.Major, "2147483647.0.0")]
    public void CalculateVersion_ThrowsWhenIncrementWouldOverflow(ReleaseType type, string currentVersion)
    {
        Assert.Throws<OverflowException>(() =>
            VersionUpdateService.CalculateVersion(currentVersion, type));
    }

    [Fact]
    public void CalculateVersion_RejectsUnknownReleaseType()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            VersionUpdateService.CalculateVersion("1.2.3", (ReleaseType)999));
    }

    [Fact]
    public void ReadCurrentVersion_TrimsWhitespaceAroundVersion()
    {
        using var directory = new TemporaryDirectory();
        var project = CreateProject(directory.Path, "<Project><PropertyGroup><Version> 1.2.3 </Version></PropertyGroup></Project>");

        var version = new VersionUpdateService().ReadCurrentVersion(project);

        Assert.Equal("1.2.3", version);
    }

    [Fact]
    public void ReadCurrentVersion_RejectsMissingVersionElement()
    {
        using var directory = new TemporaryDirectory();
        var project = CreateProject(directory.Path, "<Project><PropertyGroup><AssemblyName>Sample</AssemblyName></PropertyGroup></Project>");

        Assert.Throws<InvalidOperationException>(() =>
            new VersionUpdateService().ReadCurrentVersion(project));
    }

    [Fact]
    public void ReadCurrentVersion_RejectsMalformedXml()
    {
        using var directory = new TemporaryDirectory();
        var project = CreateProject(directory.Path, "<Project><PropertyGroup>");

        Assert.Throws<System.Xml.XmlException>(() =>
            new VersionUpdateService().ReadCurrentVersion(project));
    }

    [Fact]
    public void ReadCurrentVersion_RejectsExternalEntityDeclarations()
    {
        using var directory = new TemporaryDirectory();
        var xml = "<!DOCTYPE Project [<!ENTITY xxe SYSTEM \"file:///etc/passwd\">]><Project><PropertyGroup><Version>&xxe;</Version></PropertyGroup></Project>";
        var project = CreateProject(directory.Path, xml);

        Assert.Throws<System.Xml.XmlException>(() =>
            new VersionUpdateService().ReadCurrentVersion(project));
    }

    [Fact]
    public void WriteVersion_RejectsInvalidVersionWithoutChangingProjectFile()
    {
        using var directory = new TemporaryDirectory();
        var project = CreateProject(directory.Path, "<Project><PropertyGroup><Version>1.2.3</Version></PropertyGroup></Project>");
        var original = File.ReadAllBytes(project.ProjectFilePath);

        Assert.Throws<ArgumentException>(() =>
            new VersionUpdateService().WriteVersion(project, "1.2"));

        Assert.Equal(original, File.ReadAllBytes(project.ProjectFilePath));
    }

    [Fact]
    public void Discover_ThrowsForMissingRootDirectory()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        Assert.Throws<DirectoryNotFoundException>(() =>
            new ProjectDiscoveryService().Discover(missingPath));
    }

    [Fact]
    public void Discover_ReturnsProjectsInCaseInsensitiveNameOrder()
    {
        using var directory = new TemporaryDirectory();
        CreateDiscoverableProject(directory.Path, "zulu");
        CreateDiscoverableProject(directory.Path, "Alpha");
        CreateDiscoverableProject(directory.Path, "middle");

        var result = new ProjectDiscoveryService().Discover(directory.Path);

        Assert.Equal(new[] { "Alpha", "middle", "zulu" }, result.Select(project => project.Name));
    }

    private static ModProject CreateProject(string root, string projectXml)
    {
        var projectDirectory = Directory.CreateDirectory(Path.Combine(root, "SampleMod")).FullName;
        var projectPath = Path.Combine(projectDirectory, "SampleMod.csproj");
        var manifestPath = Path.Combine(projectDirectory, "manifest.json");
        File.WriteAllText(projectPath, projectXml);
        File.WriteAllText(manifestPath, "{}");
        return new ModProject("SampleMod", projectDirectory, projectPath, manifestPath);
    }

    private static void CreateDiscoverableProject(string root, string name)
    {
        var projectDirectory = Directory.CreateDirectory(Path.Combine(root, name));
        File.WriteAllText(Path.Combine(projectDirectory.FullName, name + ".csproj"), "<Project />");
        File.WriteAllText(Path.Combine(projectDirectory.FullName, "manifest.json"), "{}");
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
