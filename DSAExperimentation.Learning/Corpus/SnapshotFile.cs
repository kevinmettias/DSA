using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DSAExperimentation.Learning.Corpus;

// How a snapshot lies on disk: JSON with one record to a line, so that a refresh shows which objects the
// source changed.
internal static class SnapshotFile
{
    private const string Folder = "Corpus/Snapshot";
    private const string Indent = "  ";

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    internal static string RelativePath(string fileName) => $"{LearningConstants.LearningFolder}/{Folder}/{fileName}";

    internal static InvariantSnapshot<TRecord> Read<TRecord>(string root, string fileName) =>
        Parse<TRecord>(File.ReadAllText(Path.Combine(root, RelativePath(fileName))));

    internal static InvariantSnapshot<TRecord> Parse<TRecord>(string text) =>
        JsonSerializer.Deserialize<InvariantSnapshot<TRecord>>(text, Options)
        ?? throw new InvalidOperationException("A snapshot file holds one object.");

    internal static void Write<TRecord>(string root, string fileName, InvariantSnapshot<TRecord> snapshot)
    {
        var path = Path.Combine(root, RelativePath(fileName));
        Directory.CreateDirectory(Path.GetDirectoryName(path) ?? root);
        File.WriteAllText(path, Render(snapshot), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    internal static string Render<TRecord>(InvariantSnapshot<TRecord> snapshot)
    {
        var text = new StringBuilder("{").Append(LearningConstants.LineFeed);

        AppendMember(text, nameof(snapshot.Source), snapshot.Source);
        AppendMember(text, nameof(snapshot.License), snapshot.License);
        AppendMember(text, nameof(snapshot.Requests), snapshot.Requests);
        AppendMember(text, nameof(snapshot.Retrieved), snapshot.Retrieved);

        text.Append(Indent).Append('"').Append(NameOf(nameof(snapshot.Records))).Append("\": [").Append(LearningConstants.LineFeed)
            .AppendJoin(
                $",{LearningConstants.LineFeed}",
                snapshot.Records.Select(record => $"{Indent}{Indent}{JsonSerializer.Serialize(record, Options)}"))
            .Append(LearningConstants.LineFeed).Append(Indent).Append(']').Append(LearningConstants.LineFeed)
            .Append('}').Append(LearningConstants.LineFeed);

        return text.ToString();
    }

    private static void AppendMember<TValue>(StringBuilder text, string name, TValue value) =>
        text.Append(Indent).Append('"').Append(NameOf(name)).Append("\": ")
            .Append(JsonSerializer.Serialize(value, Options)).Append(',').Append(LearningConstants.LineFeed);

    private static string NameOf(string member) => JsonNamingPolicy.CamelCase.ConvertName(member);
}
