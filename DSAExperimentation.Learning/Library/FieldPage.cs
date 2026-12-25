using System.Text;
using System.Text.Json;

namespace DSAExperimentation.Learning.Library;

// Where each subject went. The library is arranged by structure, so a field's ideas are spread over it, and this is how to
// find them from the field's side. The outlines are the ones that field coverage is checked against.
internal static class FieldPage
{
    private const string OutlinesFile = "COVERAGE-OUTLINES.json";
    private const string RepositoryRoot = "../../../";
    private static readonly string[] Parts = ["fields", "subjects"];

    public const string FileName = "Fields.md";

    public static string Render(string root)
    {
        using var outlines = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, OutlinesFile)));
        var page = new StringBuilder("# Where each field's ideas are\n\n");
        LibraryPages.AppendNote(page);
        page.Append("*Covered* means implemented and tested. *Witnessed* means shown on a finite or numerical case, with the rest named in\n")
            .Append($"the notes of [{OutlinesFile}]({RepositoryRoot}{OutlinesFile}).\n\n");

        foreach (var field in Parts.SelectMany(part => outlines.RootElement.GetProperty(part).EnumerateObject()))
        {
            page.Append($"## {Sentence(field.Name)}\n\n");

            foreach (var item in field.Value.GetProperty("items").EnumerateArray())
            {
                page.Append($"- {item.GetProperty("topic").GetString()} — {item.GetProperty("status").GetString()}{Places(item)}\n");
            }

            page.Append('\n');
        }

        return page.ToString();
    }

    private static string Places(JsonElement item)
    {
        if (!item.TryGetProperty("evidence", out var evidence))
        {
            return string.Empty;
        }

        var links = evidence.EnumerateArray().Select(path => path.GetString()!)
            .Select(path => $"[{Path.GetFileNameWithoutExtension(path)}]({RepositoryRoot}{path})");
        return $": {string.Join(", ", links)}";
    }

    private static string Sentence(string key) => char.ToUpperInvariant(key[0]) + key[1..].Replace('_', ' ').Replace('-', ' ');
}
