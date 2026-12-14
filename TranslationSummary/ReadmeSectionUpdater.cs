using System.Text;

namespace TranslationSummary;

public static class ReadmeSectionUpdater
{
    public const string StartMarker = "<!-- TRANSLATIONS:START -->";
    public const string EndMarker = "<!-- TRANSLATIONS:END -->";

    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    public static bool Update(string readmePath, string generatedContent)
    {
        ArgumentNullException.ThrowIfNull(generatedContent);

        if (string.IsNullOrWhiteSpace(readmePath))
            throw new ArgumentException("A README path is required.", nameof(readmePath));

        string fullPath = Path.GetFullPath(readmePath);
        byte[] originalBytes = File.ReadAllBytes(fullPath);
        bool hasUtf8Bom = HasUtf8Bom(originalBytes);
        int byteOffset = hasUtf8Bom ? Encoding.UTF8.GetPreamble().Length : 0;
        string originalContent = StrictUtf8.GetString(
            originalBytes,
            byteOffset,
            originalBytes.Length - byteOffset);

        string updatedContent = ReplaceManagedSection(originalContent, generatedContent);
        if (string.Equals(originalContent, updatedContent, StringComparison.Ordinal))
            return false;

        byte[] contentBytes = StrictUtf8.GetBytes(updatedContent);
        byte[] updatedBytes = hasUtf8Bom
            ? Encoding.UTF8.GetPreamble().Concat(contentBytes).ToArray()
            : contentBytes;

        string directory = Path.GetDirectoryName(fullPath)!;
        string temporaryPath = Path.Combine(
            directory,
            $".{Path.GetFileName(fullPath)}.{Guid.NewGuid():N}.tmp");

        try
        {
            File.WriteAllBytes(temporaryPath, updatedBytes);
            File.Move(temporaryPath, fullPath, overwrite: true);
            return true;
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    public static string ReplaceManagedSection(string readmeContent, string generatedContent)
    {
        ArgumentNullException.ThrowIfNull(readmeContent);
        ArgumentNullException.ThrowIfNull(generatedContent);

        int startIndex = FindUniqueMarker(readmeContent, StartMarker);
        int endIndex = FindUniqueMarker(readmeContent, EndMarker);

        if (startIndex >= endIndex)
            throw new InvalidOperationException("The translations start marker must appear before the end marker.");

        EnsureMarkerIsOnItsOwnLine(readmeContent, startIndex, StartMarker);
        EnsureMarkerIsOnItsOwnLine(readmeContent, endIndex, EndMarker);

        int contentStart = GetContentStart(readmeContent, startIndex + StartMarker.Length);
        int endLineStart = GetLineStart(readmeContent, endIndex);

        string newline = DetectNewline(readmeContent);
        string normalizedContent = NormalizeNewlines(generatedContent, newline)
            .Trim('\r', '\n');

        string replacement = normalizedContent.Length == 0
            ? string.Empty
            : normalizedContent + newline;

        return string.Concat(
            readmeContent.Substring(0, contentStart),
            replacement,
            readmeContent.Substring(endLineStart));
    }

    private static int FindUniqueMarker(string content, string marker)
    {
        int firstIndex = content.IndexOf(marker, StringComparison.Ordinal);
        if (firstIndex < 0)
            throw new InvalidOperationException($"README marker not found: {marker}");

        int secondIndex = content.IndexOf(marker, firstIndex + marker.Length, StringComparison.Ordinal);
        if (secondIndex >= 0)
            throw new InvalidOperationException($"README marker must appear exactly once: {marker}");

        return firstIndex;
    }

    private static void EnsureMarkerIsOnItsOwnLine(string content, int markerIndex, string marker)
    {
        bool isAtLineStart = markerIndex == 0
            || content[markerIndex - 1] == '\n'
            || content[markerIndex - 1] == '\r';
        int markerEnd = markerIndex + marker.Length;
        bool isAtLineEnd = markerEnd == content.Length
            || content[markerEnd] == '\n'
            || content[markerEnd] == '\r';

        if (!isAtLineStart || !isAtLineEnd)
            throw new InvalidOperationException($"README marker must occupy its own line: {marker}");
    }

    private static int GetContentStart(string content, int markerEnd)
    {
        return content[markerEnd] == '\r'
            && markerEnd + 1 < content.Length
            && content[markerEnd + 1] == '\n'
                ? markerEnd + 2
                : markerEnd + 1;
    }

    private static int GetLineStart(string content, int index)
    {
        int previousLineFeed = content.LastIndexOf('\n', index - 1);
        int previousCarriageReturn = content.LastIndexOf('\r', index - 1);
        return Math.Max(previousLineFeed, previousCarriageReturn) + 1;
    }

    private static string DetectNewline(string content)
    {
        int newlineIndex = content.IndexOfAny(new[] { '\r', '\n' });
        return content[newlineIndex] == '\r'
            && newlineIndex + 1 < content.Length
            && content[newlineIndex + 1] == '\n'
                ? "\r\n"
                : content[newlineIndex].ToString();
    }

    private static string NormalizeNewlines(string content, string newline)
    {
        return content
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace("\r", "\n", StringComparison.Ordinal)
            .Replace("\n", newline, StringComparison.Ordinal);
    }

    private static bool HasUtf8Bom(byte[] content)
    {
        byte[] preamble = Encoding.UTF8.GetPreamble();
        return content.Length >= preamble.Length
            && content.Take(preamble.Length).SequenceEqual(preamble);
    }
}
