using System.Text;
using TranslationSummary;
using Xunit;

namespace ModsStardewValley.Tests.TranslationSummary;

public sealed class ReadmeSectionUpdaterTests
{
    [Fact]
    public void ReplaceManagedSection_ReplacesOnlyTheContentBetweenMarkers()
    {
        const string readme =
            "# Header\n" +
            "Keep this introduction.\n" +
            "<!-- TRANSLATIONS:START -->\n" +
            "Old generated content.\n" +
            "<!-- TRANSLATIONS:END -->\n" +
            "Keep this footer.\n";

        string updated = ReadmeSectionUpdater.ReplaceManagedSection(readme, "New generated content.");

        Assert.Equal(
            "# Header\n" +
            "Keep this introduction.\n" +
            "<!-- TRANSLATIONS:START -->\n" +
            "New generated content.\n" +
            "<!-- TRANSLATIONS:END -->\n" +
            "Keep this footer.\n",
            updated);
    }

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    [InlineData("\r")]
    public void ReplaceManagedSection_PreservesTheExistingNewlineStyle(string newline)
    {
        string readme = string.Join(newline, new[]
        {
            "Header",
            ReadmeSectionUpdater.StartMarker,
            "Old",
            ReadmeSectionUpdater.EndMarker,
            "Footer",
            string.Empty
        });

        string updated = ReadmeSectionUpdater.ReplaceManagedSection(readme, "First\nSecond\r\nThird");

        Assert.Contains("First" + newline + "Second" + newline + "Third" + newline, updated);
    }

    [Fact]
    public void Update_PreservesUtf8BomAndCrLf()
    {
        using var directory = new TemporaryDirectory();
        string path = Path.Combine(directory.Path, "README.md");
        string content = string.Join("\r\n", new[]
        {
            "Título",
            ReadmeSectionUpdater.StartMarker,
            "Old",
            ReadmeSectionUpdater.EndMarker,
            "Rodapé",
            string.Empty
        });
        byte[] bytes = Encoding.UTF8.GetPreamble()
            .Concat(new UTF8Encoding(false).GetBytes(content))
            .ToArray();
        File.WriteAllBytes(path, bytes);

        bool changed = ReadmeSectionUpdater.Update(path, "Nova seção\ncom acentuação");

        byte[] updatedBytes = File.ReadAllBytes(path);
        Assert.True(changed);
        Assert.True(updatedBytes.Take(3).SequenceEqual(Encoding.UTF8.GetPreamble()));
        string updated = new UTF8Encoding(false, true).GetString(updatedBytes, 3, updatedBytes.Length - 3);
        Assert.Contains("Nova seção\r\ncom acentuação\r\n", updated);
        Assert.Contains("Rodapé\r\n", updated);
    }

    [Fact]
    public void Update_IsIdempotentAndDoesNotRewriteUnchangedContent()
    {
        using var directory = new TemporaryDirectory();
        string path = CreateReadme(directory.Path, "\n");
        const string generated = "Generated section";

        Assert.True(ReadmeSectionUpdater.Update(path, generated));
        byte[] firstWrite = File.ReadAllBytes(path);

        Assert.False(ReadmeSectionUpdater.Update(path, generated));
        Assert.Equal(firstWrite, File.ReadAllBytes(path));
    }

    [Theory]
    [InlineData("Header\n<!-- TRANSLATIONS:END -->\nFooter\n")]
    [InlineData("Header\n<!-- TRANSLATIONS:START -->\nOld\nFooter\n")]
    [InlineData("<!-- TRANSLATIONS:START -->\nA\n<!-- TRANSLATIONS:START -->\nB\n<!-- TRANSLATIONS:END -->\n")]
    [InlineData("<!-- TRANSLATIONS:START -->\nA\n<!-- TRANSLATIONS:END -->\n<!-- TRANSLATIONS:END -->\n")]
    [InlineData("<!-- TRANSLATIONS:END -->\nA\n<!-- TRANSLATIONS:START -->\n")]
    [InlineData("Prefix <!-- TRANSLATIONS:START -->\nOld\n<!-- TRANSLATIONS:END -->\n")]
    [InlineData("<!-- TRANSLATIONS:START --> suffix\nOld\n<!-- TRANSLATIONS:END -->\n")]
    public void Update_RejectsInvalidMarkersWithoutChangingTheFile(string content)
    {
        using var directory = new TemporaryDirectory();
        string path = Path.Combine(directory.Path, "README.md");
        File.WriteAllText(path, content, new UTF8Encoding(false));
        byte[] original = File.ReadAllBytes(path);

        Assert.Throws<InvalidOperationException>(() =>
            ReadmeSectionUpdater.Update(path, "New generated content"));

        Assert.Equal(original, File.ReadAllBytes(path));
    }

    [Fact]
    public void Update_RejectsNullGeneratedContent()
    {
        using var directory = new TemporaryDirectory();
        string path = CreateReadme(directory.Path, "\n");

        Assert.Throws<ArgumentNullException>(() =>
            ReadmeSectionUpdater.Update(path, null!));
    }

    [Fact]
    public void ReplaceManagedSection_HandlesEmptyGeneratedContent()
    {
        const string readme =
            "<!-- TRANSLATIONS:START -->\n" +
            "Old content\n" +
            "<!-- TRANSLATIONS:END -->\n";

        string updated = ReadmeSectionUpdater.ReplaceManagedSection(readme, string.Empty);

        Assert.Equal(
            "<!-- TRANSLATIONS:START -->\n" +
            "<!-- TRANSLATIONS:END -->\n",
            updated);
    }

    [Fact]
    public void Update_RejectsWhitespacePath()
    {
        Assert.Throws<ArgumentException>(() =>
            ReadmeSectionUpdater.Update(" ", "Generated content"));
    }

    [Fact]
    public void Update_RejectsShortReadmeWithoutChangingTheFile()
    {
        using var directory = new TemporaryDirectory();
        string path = Path.Combine(directory.Path, "README.md");
        File.WriteAllText(path, "x", new UTF8Encoding(false));
        byte[] original = File.ReadAllBytes(path);

        Assert.Throws<InvalidOperationException>(() =>
            ReadmeSectionUpdater.Update(path, "Generated content"));

        Assert.Equal(original, File.ReadAllBytes(path));
    }

    private static string CreateReadme(string root, string newline)
    {
        string path = Path.Combine(root, "README.md");
        string content = string.Join(newline, new[]
        {
            "Header",
            ReadmeSectionUpdater.StartMarker,
            "Old content",
            ReadmeSectionUpdater.EndMarker,
            "Footer",
            string.Empty
        });
        File.WriteAllText(path, content, new UTF8Encoding(false));
        return path;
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
