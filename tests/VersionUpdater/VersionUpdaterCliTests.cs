using Xunit;

namespace ModsStardewValley.Tests.VersionUpdater;

[CollectionDefinition("VersionUpdater CLI", DisableParallelization = true)]
public sealed class VersionUpdaterCliCollectionDefinition
{
}

[Collection("VersionUpdater CLI")]
public sealed class VersionUpdaterCliTests
{
    [Fact]
    public void Main_PrintsHelpAndReturnsSuccess()
    {
        using var fixture = new CliFixture();

        var exitCode = fixture.Run("--help");

        Assert.Equal(0, exitCode);
        Assert.Contains("Uso interativo", fixture.Output);
        Assert.Contains("--project", fixture.Output);
    }

    [Fact]
    public void Main_UpdatesProjectUsingPortugueseOptionAliases()
    {
        using var fixture = new CliFixture();
        fixture.CreateProject();

        var exitCode = fixture.Run("--projeto", "AddMoney", "--tipo", "patch");

        Assert.Equal(0, exitCode);
        Assert.Equal("1.2.4", fixture.ReadVersion());
        Assert.Contains("AddMoney: 1.2.3 -> 1.2.4", fixture.Output);
    }

    [Fact]
    public void Main_UpdatesSpecificVersionUsingShortAliases()
    {
        using var fixture = new CliFixture();
        fixture.CreateProject();

        var exitCode = fixture.Run("-p", "AddMoney", "-t", "specific", "-v", "3.4.5");

        Assert.Equal(0, exitCode);
        Assert.Equal("3.4.5", fixture.ReadVersion());
    }

    [Theory]
    [InlineData("--project")]
    [InlineData("--project", "--type", "patch")]
    [InlineData("--project", "AddMoney")]
    [InlineData("--unknown", "value", "--project", "AddMoney", "--type", "patch")]
    [InlineData("--project", "AddMoney", "--type", "invalid")]
    [InlineData("--project", "AddMoney", "--type", "specific")]
    [InlineData("--project", "AddMoney", "--type", "patch", "--version", "2.0.0")]
    public void Main_RejectsInvalidCommandLineArguments(params string[] args)
    {
        using var fixture = new CliFixture();
        fixture.CreateProject();

        var exitCode = fixture.Run(args);

        Assert.Equal(1, exitCode);
        Assert.Contains("Erro:", fixture.Error);
        Assert.Equal("1.2.3", fixture.ReadVersion());
    }

    [Fact]
    public void Main_ReturnsErrorWhenProjectDoesNotExist()
    {
        using var fixture = new CliFixture();
        fixture.CreateProject();

        var exitCode = fixture.Run("--project", "Missing", "--type", "patch");

        Assert.Equal(1, exitCode);
        Assert.Contains("não encontrado", fixture.Error);
    }

    [Fact]
    public void Main_InteractiveFlowConfirmsPatchUpdate()
    {
        using var fixture = new CliFixture(input: "1\n1\n1\n");
        fixture.CreateProject();

        var exitCode = fixture.Run();

        Assert.Equal(0, exitCode);
        Assert.Equal("1.2.4", fixture.ReadVersion());
        Assert.Contains("atualizada com sucesso", fixture.Output);
    }

    [Fact]
    public void Main_InteractiveFlowAcceptsSpecificVersion()
    {
        using var fixture = new CliFixture(input: "1\n4\n3.4.5\n1\n");
        fixture.CreateProject();

        var exitCode = fixture.Run();

        Assert.Equal(0, exitCode);
        Assert.Equal("3.4.5", fixture.ReadVersion());
    }

    [Fact]
    public void Main_InteractiveFlowRetriesInvalidSelection()
    {
        using var fixture = new CliFixture(input: "0\n1\n1\n1\n");
        fixture.CreateProject();

        var exitCode = fixture.Run();

        Assert.Equal(0, exitCode);
        Assert.Equal("1.2.4", fixture.ReadVersion());
        Assert.Contains("Opção inválida", fixture.Output);
    }

    [Fact]
    public void Main_InteractiveFlowCancelsWhenInputEnds()
    {
        using var fixture = new CliFixture();
        fixture.CreateProject();

        var exitCode = fixture.Run();

        Assert.Equal(0, exitCode);
        Assert.Equal("1.2.3", fixture.ReadVersion());
        Assert.Contains("Operação cancelada", fixture.Output);
    }

    [Fact]
    public void Main_InteractiveFlowReturnsErrorWhenNoProjectsExist()
    {
        using var fixture = new CliFixture();

        var exitCode = fixture.Run();

        Assert.Equal(1, exitCode);
        Assert.Contains("Nenhum projeto", fixture.Output);
    }


    [Fact]
    public void Main_ExplicitInteractiveFlagStartsMenus()
    {
        using var fixture = new CliFixture(input: "1\n1\n1\n");
        fixture.CreateProject();

        var exitCode = fixture.Run("--interactive");

        Assert.Equal(0, exitCode);
        Assert.Equal("1.2.4", fixture.ReadVersion());
    }

    [Fact]
    public void Main_InteractiveFlowCancelsAtReleaseSelection()
    {
        using var fixture = new CliFixture(input: "1\n");
        fixture.CreateProject();

        var exitCode = fixture.Run();

        Assert.Equal(0, exitCode);
        Assert.Equal("1.2.3", fixture.ReadVersion());
        Assert.Contains("Operação cancelada", fixture.Output);
    }

    [Fact]
    public void Main_InteractiveFlowCancelsAtConfirmation()
    {
        using var fixture = new CliFixture(input: "1\n1\n2\n");
        fixture.CreateProject();

        var exitCode = fixture.Run();

        Assert.Equal(0, exitCode);
        Assert.Equal("1.2.3", fixture.ReadVersion());
        Assert.Contains("Operação cancelada", fixture.Output);
    }

    [Fact]
    public void Main_InteractiveFlowRejectsBlankSpecificVersion()
    {
        using var fixture = new CliFixture(input: "1\n4\n  \n");
        fixture.CreateProject();

        var exitCode = fixture.Run();

        Assert.Equal(1, exitCode);
        Assert.Equal("1.2.3", fixture.ReadVersion());
        Assert.Contains("nenhuma versão foi informada", fixture.Output);
    }

    [Fact]
    public void Main_InteractiveFlowRetriesInvalidReleaseAndConfirmationSelections()
    {
        using var fixture = new CliFixture(input: "1\n0\n1\n0\n1\n");
        fixture.CreateProject();

        var exitCode = fixture.Run();

        Assert.Equal(0, exitCode);
        Assert.Equal("1.2.4", fixture.ReadVersion());
        Assert.Equal(2, fixture.Output.Split("Opção inválida").Length - 1);
    }

    [Fact]
    public void Main_CatchesMalformedProjectXml()
    {
        using var fixture = new CliFixture();
        fixture.CreateMalformedProject();

        var exitCode = fixture.Run("--project", "AddMoney", "--type", "patch");

        Assert.Equal(1, exitCode);
        Assert.Contains("Erro:", fixture.Error);
    }

    [Fact]
    public void Main_AcceptsPortugueseSpecificReleaseAlias()
    {
        using var fixture = new CliFixture();
        fixture.CreateProject();

        var exitCode = fixture.Run("--project", "AddMoney", "--type", "específico", "--version", "2.3.4");

        Assert.Equal(0, exitCode);
        Assert.Equal("2.3.4", fixture.ReadVersion());
    }

    [Theory]
    [InlineData("minor", "1.3.0")]
    [InlineData("major", "2.0.0")]
    public void Main_UpdatesMinorAndMajorVersions(string releaseType, string expectedVersion)
    {
        using var fixture = new CliFixture();
        fixture.CreateProject();

        var exitCode = fixture.Run("--project", "AddMoney", "--type", releaseType);

        Assert.Equal(0, exitCode);
        Assert.Equal(expectedVersion, fixture.ReadVersion());
    }

    [Fact]
    public void Main_FindsRepositoryRootFromApplicationBaseDirectoryWhenCurrentDirectoryIsNotRepository()
    {
        using var fixture = new CliFixture(createRootManifest: false);

        var exitCode = fixture.Run("--help");

        Assert.Equal(0, exitCode);
        Assert.Contains("Uso interativo", fixture.Output);
    }

    [Fact]
    public void RepositoryRootFinder_ThrowsWhenNoRepositoryMarkerExists()
    {
        using var fixture = new CliFixture(createRootManifest: false);

        var exception = Assert.Throws<DirectoryNotFoundException>(
            () => global::VersionUpdater.RepositoryRootFinder.Find(new[] { fixture.Root }));

        Assert.Contains("raiz do repositório", exception.Message);
    }

    [Fact]
    public void Main_AcceptsPortugueseVersionOptionAlias()
    {
        using var fixture = new CliFixture();
        fixture.CreateProject();

        var exitCode = fixture.Run("--project", "AddMoney", "--type", "specific", "--versao", "2.4.6");

        Assert.Equal(0, exitCode);
        Assert.Equal("2.4.6", fixture.ReadVersion());
    }

    [Fact]
    public void Main_InteractiveFlowRejectsSpecificVersionWhenInputEnds()
    {
        using var fixture = new CliFixture(input: "1\n4\n");
        fixture.CreateProject();

        var exitCode = fixture.Run();

        Assert.Equal(1, exitCode);
        Assert.Equal("1.2.3", fixture.ReadVersion());
        Assert.Contains("nenhuma versão foi informada", fixture.Output);
    }

    private sealed class CliFixture : IDisposable
    {
        private readonly string previousDirectory = Directory.GetCurrentDirectory();
        private readonly TextReader previousInput = Console.In;
        private readonly TextWriter previousOutput = Console.Out;
        private readonly TextWriter previousError = Console.Error;
        private readonly StringWriter output = new();
        private readonly StringWriter error = new();

        public CliFixture(string input = "", bool createRootManifest = true)
        {
            Root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Root);
            Directory.CreateDirectory(Path.Combine(Root, "AddMoney"));
            if (createRootManifest)
                File.WriteAllText(Path.Combine(Root, "AddMoney", "manifest.json"), "{}");

            Directory.SetCurrentDirectory(Root);
            Console.SetIn(new StringReader(input));
            Console.SetOut(output);
            Console.SetError(error);
        }

        public string Root { get; }
        public string Output => output.ToString();
        public string Error => error.ToString();

        public void CreateMalformedProject()
        {
            File.WriteAllText(
                Path.Combine(Root, "AddMoney", "AddMoney.csproj"),
                "<Project><PropertyGroup>");
        }

        public void CreateProject()
        {
            File.WriteAllText(
                Path.Combine(Root, "AddMoney", "AddMoney.csproj"),
                "<Project><PropertyGroup><Version>1.2.3</Version></PropertyGroup></Project>");
        }

        public string ReadVersion()
        {
            var document = System.Xml.Linq.XDocument.Load(
                Path.Combine(Root, "AddMoney", "AddMoney.csproj"));
            return document.Descendants().Single(element => element.Name.LocalName == "Version").Value;
        }

        public int Run(params string[] args) => global::VersionUpdater.Program.Main(args);

        public void Dispose()
        {
            Directory.SetCurrentDirectory(previousDirectory);
            Console.SetIn(previousInput);
            Console.SetOut(previousOutput);
            Console.SetError(previousError);
            output.Dispose();
            error.Dispose();

            if (Directory.Exists(Root))
                Directory.Delete(Root, recursive: true);
        }
    }
}
