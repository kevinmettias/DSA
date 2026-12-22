using System.Text;
using System.Text.RegularExpressions;

using DSAExperimentation.Learning.Evidence;

namespace DSAExperimentation.Learning.Documentation;

// The generated navigation references for the repository's large architecture and worklist records:
// the active architectural rules stay in ARCHITECTURE.md, the detailed history, evidence, worked
// examples, representation decisions and inventories stay in their companions, and the active ledger
// stays in IMPROVEMENT-WORKLIST.md while closed ledgers stay in its history. These references join
// every document's stable section headings into one navigable index without duplicating or rewriting
// the history. Generation is deterministic and compared with the committed references.
internal static class ReferenceDocuments
{
    internal const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- docs";

    internal const string ArchitectureReferenceFile = "ARCHITECTURE-REFERENCE.md";

    internal const string WorklistReferenceFile = "IMPROVEMENT-WORKLIST-REFERENCE.md";

    private static readonly Regex Heading =
        new(@"^(?<level>#{2,6})[ \t]+(?<text>[^\r\n]+?)[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.CultureInvariant);

    private static readonly IReadOnlyList<(string File, string Role, string Purpose)> ArchitectureDocuments =
    [
        ("ARCHITECTURE.md", "Active rules", "the rules in force, with every stable section number"),
        ("ARCHITECTURE-RATIONALE.md", "Rationale", "detailed operational notes, migration status and case studies"),
        ("ARCHITECTURE-HISTORY.md", "History", "how the rules changed and the migration decision log"),
        ("ARCHITECTURE-EVIDENCE.md", "Evidence", "measurements, run logs and generated-code inspections"),
        ("ARCHITECTURE-REPRESENTATIONS.md", "Decisions", "the detailed representation-decision rationale"),
        ("ARCHITECTURE-EXAMPLES.md", "Worked examples", "the worked examples linked from the active rules"),
        ("ARCHITECTURE-INVENTORY.md", "Inventory", "the folder and type inventories"),
    ];

    private static readonly IReadOnlyList<(string File, string Role, string Purpose)> WorklistDocuments =
    [
        ("IMPROVEMENT-WORKLIST.md", "Active ledger", "open work, owner queue, open programmes and recorded objectives"),
        ("IMPROVEMENT-WORKLIST-PROGRAM.md", "Programme records", "detailed programme specifications and decision records"),
        ("IMPROVEMENT-WORKLIST-HISTORY.md", "History", "closed phase ledgers and loop decisions"),
    ];

    internal static IReadOnlyList<(string RelativePath, string Content)> Render(string root)
    {
        var architecture = ArchitectureReference(root);
        var worklist = WorklistReference(root);

        return
        [
            (ArchitectureReferenceFile, architecture),
            (WorklistReferenceFile, worklist),
        ];
    }

    internal static string ArchitectureReference(string root)
    {
        var text = new StringBuilder();

        AppendHeader(text, "# Architecture reference");
        text.Append("The active rules and the detailed evidence are kept apart: [ARCHITECTURE.md](ARCHITECTURE.md)")
            .Append('\n');
        text.Append("states what is in force and keeps every stable section number, while the companions hold")
            .Append('\n');
        text.Append("the rationale, history, measurements, decisions, examples and inventories. This reference joins their")
            .Append('\n');
        text.Append("headings into one navigable view and names the companion for every section.")
            .Append('\n').Append('\n');

        AppendDocuments(text, root, ArchitectureDocuments);
        text.Append("## Active rules").Append('\n').Append('\n');

        foreach (var heading in HeadingsIn(root, "ARCHITECTURE.md"))
        {
            AppendHeading(text, "ARCHITECTURE.md", heading);
        }

        text.Append('\n').Append("## Detailed companions").Append('\n').Append('\n');

        foreach (var document in ArchitectureDocuments.Where(document => document.File != "ARCHITECTURE.md"))
        {
            text.Append("### ").Append(document.File).Append(" — ").Append(document.Role).Append('\n').Append('\n');

            foreach (var heading in HeadingsIn(root, document.File))
            {
                AppendHeading(text, document.File, heading);
            }

            text.Append('\n');
        }

        text.Append("The active rules: [ARCHITECTURE.md](ARCHITECTURE.md).")
            .Append('\n');

        return text.ToString();
    }

    internal static string WorklistReference(string root)
    {
        var text = new StringBuilder();

        AppendHeader(text, "# Improvement worklist reference");
        text.Append("The active ledger, detailed programme records and closed history are kept apart:")
            .Append('\n');
        text.Append("[IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md) keeps current work, questions and objectives, ")
            .Append('\n');
        text.Append("[IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md) keeps detailed specifications ")
            .Append('\n');
        text.Append("and decision records, and [IMPROVEMENT-WORKLIST-HISTORY.md](IMPROVEMENT-WORKLIST-HISTORY.md) keeps ")
            .Append('\n');
        text.Append("the closed phase ledgers and loop decisions with their item ids and headings unchanged.")
            .Append('\n').Append('\n');

        AppendDocuments(text, root, WorklistDocuments);
        text.Append("## Active worklist").Append('\n').Append('\n');

        foreach (var heading in HeadingsIn(root, "IMPROVEMENT-WORKLIST.md"))
        {
            AppendHeading(text, "IMPROVEMENT-WORKLIST.md", heading);
        }

        text.Append('\n').Append("## Programme records").Append('\n').Append('\n');

        foreach (var heading in HeadingsIn(root, "IMPROVEMENT-WORKLIST-PROGRAM.md"))
        {
            AppendHeading(text, "IMPROVEMENT-WORKLIST-PROGRAM.md", heading);
        }

        text.Append('\n').Append("## Closed history").Append('\n').Append('\n');

        foreach (var heading in HeadingsIn(root, "IMPROVEMENT-WORKLIST-HISTORY.md"))
        {
            AppendHeading(text, "IMPROVEMENT-WORKLIST-HISTORY.md", heading);
        }

        text.Append('\n').Append("The active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md).")
            .Append('\n');

        return text.ToString();
    }

    private static void AppendHeader(StringBuilder text, string title)
    {
        text.Append(title).Append('\n').Append('\n');
        text.Append("_Generated by `").Append(RefreshCommand).Append("`; do not edit by hand._")
            .Append('\n').Append('\n');
    }

    private static void AppendDocuments(
        StringBuilder text,
        string root,
        IReadOnlyList<(string File, string Role, string Purpose)> documents)
    {
        text.Append("## Documents").Append('\n').Append('\n');

        foreach (var document in documents)
        {
            var path = Path.Combine(root, document.File);
            var lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;

            text.Append("- [").Append(document.File).Append("](").Append(document.File).Append(") — ")
                .Append(document.Role).Append(": ").Append(document.Purpose)
                .Append(" (").Append(lines).Append(" lines).").Append('\n');
        }

        text.Append('\n');
    }

    private static IEnumerable<string> HeadingsIn(string root, string file)
    {
        var path = Path.Combine(root, file);

        if (!File.Exists(path))
        {
            return [];
        }

        return Heading.Matches(File.ReadAllText(path))
            .Select(match => match.Groups["text"].Value.Trim())
            .Where(text => !string.IsNullOrWhiteSpace(text));
    }

    private static void AppendHeading(StringBuilder text, string file, string heading)
    {
        text.Append("- [").Append(heading.Replace("]", "\\]", StringComparison.Ordinal)).Append("](")
            .Append(file).Append('#').Append(EvidenceModel.AnchorOf(heading)).Append(')').Append('\n');
    }

    internal static void Write(string root)
    {
        foreach (var (relativePath, content) in Render(root))
        {
            File.WriteAllText(Path.Combine(root, relativePath), content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }
    }
}
