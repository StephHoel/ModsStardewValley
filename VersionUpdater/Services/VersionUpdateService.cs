using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using VersionUpdater.Models;

namespace VersionUpdater.Services;

public sealed class VersionUpdateService
{
    private static readonly Regex VersionPattern = new(
        @"\A(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)\z",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public string ReadCurrentVersion(ModProject project)
    {
        var document = LoadProject(project.ProjectFilePath);
        var versionElements = document.Descendants()
            .Where(element => element.Name.LocalName == "Version")
            .ToArray();

        if (versionElements.Length != 1)
        {
            throw new InvalidOperationException(
                $"Era esperado exatamente um elemento <Version> em '{project.ProjectFilePath}', mas foram encontrados {versionElements.Length}.");
        }

        var currentVersion = versionElements[0].Value.Trim();
        ParseVersion(currentVersion);
        return currentVersion;
    }

    public VersionUpdateResult Update(
        ModProject project,
        ReleaseType releaseType,
        string? specificVersion = null)
    {
        var currentVersion = ReadCurrentVersion(project);
        var newVersion = CalculateVersion(currentVersion, releaseType, specificVersion);
        WriteVersion(project, newVersion);
        return new VersionUpdateResult(currentVersion, newVersion);
    }

    public void WriteVersion(ModProject project, string newVersion)
    {
        ParseVersion(newVersion);
        var document = LoadProject(project.ProjectFilePath);
        var versionElements = document.Descendants()
            .Where(element => element.Name.LocalName == "Version")
            .ToArray();

        if (versionElements.Length != 1)
        {
            throw new InvalidOperationException(
                $"Era esperado exatamente um elemento <Version> em '{project.ProjectFilePath}', mas foram encontrados {versionElements.Length}.");
        }

        versionElements[0].Value = newVersion;

        var encoding = DetectEncoding(project.ProjectFilePath);
        var settings = new XmlWriterSettings
        {
            Encoding = encoding,
            Indent = false,
            NewLineHandling = NewLineHandling.None,
            OmitXmlDeclaration = document.Declaration is null
        };

        using var stream = new MemoryStream();
        using (var writer = XmlWriter.Create(stream, settings))
        {
            document.Save(writer);
        }

        File.WriteAllBytes(project.ProjectFilePath, stream.ToArray());
    }

    public static string CalculateVersion(
        string currentVersion,
        ReleaseType releaseType,
        string? specificVersion = null)
    {
        var (major, minor, patch) = ParseVersion(currentVersion);

        return releaseType switch
        {
            ReleaseType.Patch => $"{major}.{minor}.{checked(patch + 1)}",
            ReleaseType.Minor => $"{major}.{checked(minor + 1)}.0",
            ReleaseType.Major => $"{checked(major + 1)}.0.0",
            ReleaseType.Specific => ValidateSpecificVersion(specificVersion),
            _ => throw new ArgumentOutOfRangeException(nameof(releaseType), releaseType, "Tipo de versão inválido.")
        };
    }

    private static string ValidateSpecificVersion(string? version)
    {
        if (string.IsNullOrWhiteSpace(version))
        {
            throw new ArgumentException("Uma versão específica deve ser informada.", nameof(version));
        }

        ParseVersion(version);
        return version;
    }

    private static (int Major, int Minor, int Patch) ParseVersion(string value)
    {
        var match = VersionPattern.Match(value.Trim());
        if (!match.Success)
        {
            throw new ArgumentException(
                $"Versão inválida: '{value}'. Informe uma versão no formato MAJOR.MINOR.PATCH (ex.: 1.2.3).",
                nameof(value));
        }

        return (
            int.Parse(match.Groups[1].Value),
            int.Parse(match.Groups[2].Value),
            int.Parse(match.Groups[3].Value));
    }

    private static XDocument LoadProject(string path)
    {
        using var reader = XmlReader.Create(path, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        });

        return XDocument.Load(reader, LoadOptions.PreserveWhitespace);
    }

    private static Encoding DetectEncoding(string path)
    {
        using var reader = new StreamReader(path, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        reader.Read();
        return reader.CurrentEncoding;
    }
}
