using System.Text;

using DSAExperimentation.Learning;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

// The learning program (ARCHITECTURE 21.4): the concept index's model, and the commands that write
// the index and the study views. `index` writes the derived relationship file (P1.2); `pages` follows
// in P1.5. An unknown command is refused rather than silently ignored.
const int NoCommandExitCode = 2;
const string IndexCommand = "index";

if (args is [IndexCommand])
{
    var rows = GeneratedIndex.Rows();
    var path = GeneratedIndex.PathIn(Repository.Root());
    var directory = Path.GetDirectoryName(path)
        ?? throw new InvalidOperationException($"The generated index path {path} names no directory.");

    Directory.CreateDirectory(directory);
    File.WriteAllText(path, GeneratedIndex.Render(rows), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

    var strategiesWithReach = rows
        .Where(row => row.Kind == RelationshipKind.Uses)
        .Select(row => row.From)
        .Distinct(StringComparer.Ordinal)
        .Count();

    Console.WriteLine($"Wrote {rows.Count} relationships to {GeneratedIndex.RelativePath}, {strategiesWithReach} strategies among them.");

    foreach (var group in rows.GroupBy(row => (row.Kind, row.Evidence)).OrderBy(group => group.Key.Kind).ThenBy(group => group.Key.Evidence))
    {
        Console.WriteLine($"  {group.Key.Kind} / {group.Key.Evidence}: {group.Count()}");
    }

    return 0;
}

if (args.Length > 0)
{
    Console.Error.WriteLine($"Unknown command '{args[0]}'.");
    return NoCommandExitCode;
}

return 0;
