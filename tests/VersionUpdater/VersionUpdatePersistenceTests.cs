using System.Text;
using VersionUpdater.Models;
using VersionUpdater.Services;
using Xunit;

namespace ModsStardewValley.Tests.VersionUpdater;

public sealed class VersionUpdatePersistenceTests
{
    [Fact]
    public void WriteVersion_PreservesUtf8ByteOrderMark()
    {
        using var directory = new TemporaryDirectory();
        var project = CreateProject(directory.Path, "<Project><PropertyGroup><Version>1.2.3</Version></PropertyGroup></Project>");
        var xml = File.ReadAllText(project.ProjectFilePath);
        var preamble = Encoding.UTF8.GetPreamble();
        File.WriteAllBytes(project.ProjectFilePath, preamble
            .Concat(Encoding.UTF8.GetBytes(xml)).ToArray());

        new VersionUpdateService().WriteVersion(project, "2.0.0");

        var bytes = File.ReadAllBytes(project.ProjectFilePath);
        Assert.Equal(preamble, bytes.Take(preamble.Length).ToArray());
        Assert.Equal("2.0.0", new VersionUpdateService().ReadCurrentVersion(project));
    }

    [Fact]
    public void WriteVersion_RejectsMissingVersionWithoutChangingFile()
    {
        using var directory = new TemporaryDirectory();
        var project = CreateProject(directory.Path, "<Project><PropertyGroup><AssemblyName>Sample</AssemblyName></PropertyGroup></Project>");
        var original = File.ReadAllBytes(project.ProjectFilePath);

        Assert.Throws<InvalidOperationException>(() =>
            new VersionUpdateService().WriteVersion(project, "2.0.0"));

        Assert.Equal(original, File.ReadAllBytes(project.ProjectFilePath));
    }

    [Fact]
    public void WriteVersion_RejectsDuplicateVersionElementsWithoutChangingFile()
    {
        using var directory = new TemporaryDirectory();
        var project = CreateProject(directory.Path, "<Project><PropertyGroup><Version>1.2.3</Version><Version>1.2.4</Version></PropertyGroup></Project>");
        var original = File.ReadAllBytes(project.ProjectFilePath);

        Assert.Throws<InvalidOperationException>(() =>
            new VersionUpdateService().WriteVersion(project, "2.0.0"));

        Assert.Equal(original, File.ReadAllBytes(project.ProjectFilePath));
    }

    [Fact]
    public void Update_DoesNotWriteProjectWhenVersionIncrementOverflows()
    {
        using var directory = new TemporaryDirectory();
        var project = CreateProject(directory.Path, "<Project><PropertyGroup><Version>1.2.2147483647</Version></PropertyGroup></Project>");
        var original = File.ReadAllBytes(project.ProjectFilePath);

        Assert.Throws<OverflowException>(() =>
            new VersionUpdateService().Update(project, ReleaseType.Patch));

        Assert.Equal(original, File.ReadAllBytes(project.ProjectFilePath));
    }

    [Fact]
    public void Discover_ReturnsEmptyWhenRootContainsNoValidProjects()
    {
        using var directory = new TemporaryDirectory();

        var result = new ProjectDiscoveryService().Discover(directory.Path);

        Assert.Empty(result);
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
