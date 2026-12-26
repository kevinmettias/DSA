using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

using DSAExperimentation.Learning.Export;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Library;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Documentation;

// The generated navigation references for the repository's large architecture and worklist records:
// the active architectural rules stay in ARCHITECTURE.md, the detailed rationale, history, evidence,
// worked examples, representation decisions and inventories stay in their companions, and the active
// ledger, programme records and closed history stay in their own worklist documents. These references
// join every document's stable section headings into navigable human and agent indexes without
// duplicating or rewriting the history. Generation is deterministic and compared with the committed
// references.
internal static class ReferenceDocuments
{
    internal const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- docs";

    internal const string DocumentsFile = "DOCUMENTS.md";

    internal const string ArchitectureReferenceFile = "ARCHITECTURE-REFERENCE.md";

    internal const string WorklistReferenceFile = "IMPROVEMENT-WORKLIST-REFERENCE.md";

    internal const string DocumentationIndexFile = "DOCUMENTATION-INDEX.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    private static readonly Regex Heading =
        new(@"^(?<level>#{2,6})[ \t]+(?<text>[^\r\n]+?)[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.CultureInvariant);

    private static readonly Regex SectionNumber =
        new(@"^(?:§[ \t]*)?(?<number>\d+(?:\.\d+)*[a-z]?)(?=[.\s]|$)", RegexOptions.CultureInvariant);

    private static readonly Regex WorklistItem =
        new(@"^- \*\*(?<label>[^*]+)\*\*", RegexOptions.Multiline | RegexOptions.CultureInvariant);

    // A label may run over two lines. Kept as it is, the line break would be the one of the checkout, and the same commit would
    // give one index on Windows and another on Linux.
    private static readonly Regex LineBreakInLabel = new(@"\s*\r?\n\s*", RegexOptions.CultureInvariant);

    private static readonly Regex WorklistItemId =
        new(@"^(?<id>[A-Z]+\d+(?:\.\d+)?[a-z]?(?:-W\d+)?)[.\s]", RegexOptions.CultureInvariant);

    private static readonly Regex SectionComponent =
        new(@"^(?<number>\d+)(?<suffix>[a-z]?)$", RegexOptions.CultureInvariant);

    private static readonly IComparer<string> SectionOrder = Comparer<string>.Create(CompareSectionNumbers);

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

    private static readonly IReadOnlyList<(string Task, string Command)> RegenerationCommands =
    [
        ("repository documentation references and index", RefreshCommand),
        ("derived relationship index", GeneratedIndex.RefreshCommand),
        ("concept pages, evidence, coverage and matrices", ConceptPages.RefreshCommand),
        ("problem pages and the problem index", ProblemPages.RefreshCommand),
        ("study views, blind lists and progress", StudyPages.RefreshCommand),
        ("the library's parts, derivations and replacements", LibraryPages.RefreshCommand),
        ("machine-readable knowledge model", KnowledgeExport.RefreshCommand),
        ("full test suite", "dotnet test DSA.slnx"),
    ];

    private static readonly IReadOnlyList<(string Topic, string Route)> QuickRoutes =
    [
        ("a rule, law or invariant", "[ARCHITECTURE.md](ARCHITECTURE.md) (section map: [ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md))"),
        ("why a rule exists or how it changed", "[ARCHITECTURE-HISTORY.md](ARCHITECTURE-HISTORY.md) and [ARCHITECTURE-RATIONALE.md](ARCHITECTURE-RATIONALE.md)"),
        ("measurements or generated-code evidence", "[ARCHITECTURE-EVIDENCE.md](ARCHITECTURE-EVIDENCE.md) and [measurement evidence](DSAExperimentation.Learning/Generated/Evidence/README.md)"),
        ("a representation decision", "[ARCHITECTURE-REPRESENTATIONS.md](ARCHITECTURE-REPRESENTATIONS.md)"),
        ("a worked example", "[ARCHITECTURE-EXAMPLES.md](ARCHITECTURE-EXAMPLES.md)"),
        ("current work, questions or item ids", "[IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md) (index: [IMPROVEMENT-WORKLIST-REFERENCE.md](IMPROVEMENT-WORKLIST-REFERENCE.md))"),
        ("a problem to study", "[problem index](DSAExperimentation.Learning/Generated/Problems/README.md)"),
        ("a concept to study", "[concept index](DSAExperimentation.Learning/Generated/README.md)"),
        ("what a library type is built from, or what can take its place", "[the library](DSAExperimentation.Learning/Generated/Library/README.md)"),
        ("how a program one writes by hand follows from the general one", "[folds of a binary tree](DSAExperimentation.Learning/Generated/Derivations/BinaryTreeFolds.md) and [walks along a line](DSAExperimentation.Learning/Generated/Derivations/WalksAlongALine.md)"),
        ("machine-readable graph and concepts", "[knowledge-model.json](DSAExperimentation.Learning/Generated/knowledge-model.json)"),
        ("machine-readable documentation map", "[DOCUMENTATION-INDEX.json](DOCUMENTATION-INDEX.json)"),
    ];

    private static readonly IReadOnlyList<(string Path, string Role)> CodeEntryPoints =
    [
        ("DSAExperimentation/", "The library: Values, Products, Relations, Operations, Transformations, Transitions, Recursion and Domain"),
        ("DSAExperimentation.LeetCode/", "LeetCode notation, answer rules and strategy attributes"),
        ("DSAExperimentation.LeetCode.Solutions/", "One folder per problem with its solution strategies"),
        ("DSAExperimentation.Experiments/", "Declared experiment families and closed configurations"),
        ("DSAExperimentation.Benchmarks/", "BenchmarkDotNet suites and strategy-swap comparisons"),
        ("DSAExperimentation.Learning/", "Learning model, generators and documentation references"),
        ("DSAExperimentation.Tests/", "Library and architecture tests"),
        ("DSAExperimentation.LeetCode.Solutions.Tests/", "Per-problem solution tests and library seams"),
        ("DSAExperimentation.Benchmarks.Tests/", "Benchmark arm agreement and workload reproducibility tests"),
        ("DSAExperimentation.Learning.Tests/", "Learning model, generated freshness and local guard tests"),
        (".github/workflows/ci.yml", "CI build and full test workflow"),
        (".claude/workflows/", "Agent runbooks and workflow definitions"),
    ];

    private static readonly IReadOnlyList<(string File, string Role, string Purpose)> EntryDocuments =
    [
        ("README.md", "Repository front door", "the library idea, problem corpus, layout and try-it commands"),
        ("AGENTS.md", "Agent entry point", "where agents start and which documents hold rules, evidence and work"),
        (DocumentationIndexFile, "Machine-readable document index", "documents, headings, stable sections and work-item ids"),
        ("ARCHITECTURE-REFERENCE.md", "Generated architecture index", "every architecture heading and its companion document"),
        ("ARCHITECTURE.md", "Active rules", "the architectural rules in force, with stable section numbers"),
        ("ARCHITECTURE-RATIONALE.md", "Rationale", "detailed operational notes, migration status and case studies"),
        ("ARCHITECTURE-HISTORY.md", "History", "how the rules changed and the migration decision log"),
        ("ARCHITECTURE-EVIDENCE.md", "Evidence", "measurements, run logs and generated-code inspections"),
        ("ARCHITECTURE-REPRESENTATIONS.md", "Decisions", "the detailed representation-decision rationale"),
        ("ARCHITECTURE-EXAMPLES.md", "Worked examples", "the worked examples linked from the active rules"),
        ("ARCHITECTURE-INVENTORY.md", "Inventory", "the folder and type inventories"),
        ("IMPROVEMENT-WORKLIST-REFERENCE.md", "Generated worklist index", "active, programme and historical worklist headings"),
        ("IMPROVEMENT-WORKLIST.md", "Active ledger", "open work, owner queue, open programmes and recorded objectives"),
        ("IMPROVEMENT-WORKLIST-PROGRAM.md", "Programme records", "detailed programme specifications and decision records"),
        ("IMPROVEMENT-WORKLIST-HISTORY.md", "History", "closed phase ledgers and loop decisions"),
        ("DSAExperimentation.Learning/Generated/README.md", "Learning front door", "concepts grouped by family and study path"),
        ("DSAExperimentation.Learning/Generated/Problems/README.md", "Problem index", "all 1,105 problems grouped by specialization chain"),
        ("DSAExperimentation.Learning/Generated/Evidence/README.md", "Measurement evidence", "experiments, arms, workloads, baseline rows and conditions"),
        ("DSAExperimentation.Learning/Generated/Coverage/README.md", "Coverage table", "declared experiment families and configuration coverage"),
        ("DSAExperimentation.Learning/Generated/Specializations/README.md", "Specialization index", "every specialization record and its implementations"),
        ("DSAExperimentation.Learning/Generated/Specializations/Matrices.md", "Specialization matrices", "representation-by-algorithm experiment matrices"),
        ("DSAExperimentation.Learning/Generated/Study/README.md", "Study views", "study paths, blind lists, keys and progress"),
        ("DSAExperimentation.Learning/Generated/Library/README.md", "The library's structure", "what each type is built from, what can take its place and which special cases are built from the general one"),
        ("DSAExperimentation.Learning/Generated/Derivations/BinaryTreeFolds.md", "From a fold over any graph to the program one writes by hand", "each written-out fold of a binary tree, step by step from the general fold"),
        ("DSAExperimentation.Learning/Generated/Derivations/WalksAlongALine.md", "From the walks of any graph to a loop with two variables", "each written-out sum over the walks along a line, step by step from the general recurrence"),
        ("DSAExperimentation.Learning/Generated/knowledge-model.json", "Machine-readable knowledge model", "concepts, relationships, specializations and invariant assurances for external tools"),
    ];

    internal static IReadOnlyList<(string RelativePath, string Content)> Render(string root)
    {
        var architecture = ArchitectureReference(root);
        var worklist = WorklistReference(root);
        var (documents, index) = RenderDocumentsAndIndex(root, architecture, worklist);

        return
        [
            (DocumentsFile, documents),
            (ArchitectureReferenceFile, architecture),
            (WorklistReferenceFile, worklist),
            (DocumentationIndexFile, index),
        ];
    }

    internal static string DocumentsReference(string root)
    {
        var architecture = ArchitectureReference(root);
        var worklist = WorklistReference(root);
        return RenderDocumentsAndIndex(root, architecture, worklist).Documents;
    }

    private static (string Documents, string Index) RenderDocumentsAndIndex(
        string root,
        string architecture,
        string worklist)
    {
        var generatedLineCounts = GeneratedLineCounts(architecture, worklist);
        generatedLineCounts[DocumentationIndexFile] = 0;
        var draftDocuments = DocumentsReference(root, generatedLineCounts);
        var index = DocumentationIndex(root, architecture, worklist, draftDocuments);
        generatedLineCounts[DocumentationIndexFile] = LineCount(index);
        return (DocumentsReference(root, generatedLineCounts), index);
    }

    private static string DocumentsReference(string root, IReadOnlyDictionary<string, int> generatedLineCounts)
    {
        var text = new StringBuilder();

        AppendHeader(text, "# Documents");
        text.Append("The repository's human and agent navigation map. Start at the document with the role")
            .Append('\n');
        text.Append("you need; the generated indexes join the authored documents without replacing them.")
            .Append('\n').Append('\n');

        AppendDocuments(text, root, EntryDocuments, generatedLineCounts);
        text.Append("## Quick routes").Append('\n').Append('\n');

        foreach (var (topic, route) in QuickRoutes)
        {
            text.Append("- For ").Append(topic).Append(": ").Append(route).Append('.').Append('\n');
        }

        text.Append('\n').Append("## Regeneration commands").Append('\n').Append('\n');

        foreach (var (task, command) in RegenerationCommands)
        {
            text.Append("- ").Append(task).Append(": `").Append(command).Append('`').Append('\n');
        }

        text.Append('\n').Append("## Code and test entry points").Append('\n').Append('\n');

        foreach (var (path, role) in CodeEntryPoints)
        {
            text.Append("- `").Append(path).Append("` — ").Append(role).Append('.').Append('\n');
        }

        text.Append('\n').Append("## Authority").Append('\n').Append('\n');
        text.Append("- Active rules and invariants: [ARCHITECTURE.md](ARCHITECTURE.md).").Append('\n');
        text.Append("- History and rationale: [ARCHITECTURE-HISTORY.md](ARCHITECTURE-HISTORY.md) and [ARCHITECTURE-RATIONALE.md](ARCHITECTURE-RATIONALE.md).")
            .Append('\n');
        text.Append("- Measurements and generated-code evidence: [ARCHITECTURE-EVIDENCE.md](ARCHITECTURE-EVIDENCE.md) and the learning [measurement evidence](DSAExperimentation.Learning/Generated/Evidence/README.md).")
            .Append('\n');
        text.Append("- Representation decisions, worked examples and inventories: [ARCHITECTURE-REPRESENTATIONS.md](ARCHITECTURE-REPRESENTATIONS.md), [ARCHITECTURE-EXAMPLES.md](ARCHITECTURE-EXAMPLES.md) and [ARCHITECTURE-INVENTORY.md](ARCHITECTURE-INVENTORY.md).")
            .Append('\n');
        text.Append("- Active, programme and historical work: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md), [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md) and [IMPROVEMENT-WORKLIST-HISTORY.md](IMPROVEMENT-WORKLIST-HISTORY.md).")
            .Append('\n');
        text.Append("- Generated learning views and the two JSON indexes are projections; refresh them from code and never edit them by hand.")
            .Append('\n').Append('\n');

        text.Append("## Citation and navigation rules").Append('\n').Append('\n');
        text.Append("- Architectural section numbers (`§17.9`, `ARCHITECTURE 21.4`) are stable; ")
            .Append("[ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md) maps each number to every document carrying it.")
            .Append('\n');
        text.Append("- Active rules are in [ARCHITECTURE.md](ARCHITECTURE.md); detailed evidence, history and rationale")
            .Append('\n');
        text.Append("  live in its companions and are linked from each moved heading.")
            .Append('\n');
        text.Append("- Work-item ids (`L1`, `P5.1`, `O11`, ...) stay stable; [IMPROVEMENT-WORKLIST-REFERENCE.md](IMPROVEMENT-WORKLIST-REFERENCE.md)")
            .Append('\n');
        text.Append("  indexes the active, programme and historical headings and active items.")
            .Append('\n');
        text.Append("- Learning views are generated from code by the Learning project; regenerate them with their")
            .Append('\n');
        text.Append("  documented commands rather than editing generated Markdown by hand.")
            .Append('\n');

        return text.ToString();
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
            .Append('\n');
        text.Append("Repository-wide documentation map: [DOCUMENTS.md](DOCUMENTS.md).")
            .Append('\n').Append('\n');

        AppendDocuments(text, root, ArchitectureDocuments);
        AppendSectionMap(text, root);
        text.Append("## Active rules").Append('\n').Append('\n');

        foreach (var (heading, line) in HeadingsIn(root, "ARCHITECTURE.md"))
        {
            AppendHeading(text, "ARCHITECTURE.md", heading, line);
        }

        text.Append('\n').Append("## Detailed companions").Append('\n').Append('\n');

        foreach (var document in ArchitectureDocuments.Where(document => document.File != "ARCHITECTURE.md"))
        {
            text.Append("### ").Append(document.File).Append(" — ").Append(document.Role).Append('\n').Append('\n');

            foreach (var (heading, line) in HeadingsIn(root, document.File))
            {
                AppendHeading(text, document.File, heading, line);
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
            .Append('\n');
        text.Append("An item id may have more than one entry: every bullet carrying it is indexed by file and")
            .Append('\n');
        text.Append("line, because a summary and a detailed record can both restate the same id.")
            .Append('\n');
        text.Append("Repository-wide documentation map: [DOCUMENTS.md](DOCUMENTS.md).")
            .Append('\n').Append('\n');

        AppendDocuments(text, root, WorklistDocuments);
        text.Append("## Active worklist").Append('\n').Append('\n');

        foreach (var (heading, line) in HeadingsIn(root, "IMPROVEMENT-WORKLIST.md"))
        {
            AppendHeading(text, "IMPROVEMENT-WORKLIST.md", heading, line);
        }

        text.Append('\n').Append("## Active item index").Append('\n').Append('\n');

        foreach (var item in ItemsIn(root, "IMPROVEMENT-WORKLIST.md"))
        {
            text.Append("- **").Append(item.Id).Append("** — ").Append(item.Label).Append(" (line ")
                .Append(item.Line).Append(')').Append('\n');
        }

        text.Append('\n').Append("## Programme records").Append('\n').Append('\n');

        foreach (var (heading, line) in HeadingsIn(root, "IMPROVEMENT-WORKLIST-PROGRAM.md"))
        {
            AppendHeading(text, "IMPROVEMENT-WORKLIST-PROGRAM.md", heading, line);
        }

        text.Append('\n').Append("## Programme item index").Append('\n').Append('\n');

        foreach (var item in ItemsIn(root, "IMPROVEMENT-WORKLIST-PROGRAM.md"))
        {
            text.Append("- **").Append(item.Id).Append("** — ").Append(item.Label).Append(" (line ")
                .Append(item.Line).Append(')').Append('\n');
        }

        text.Append('\n').Append("## Closed history").Append('\n').Append('\n');

        foreach (var (heading, line) in HeadingsIn(root, "IMPROVEMENT-WORKLIST-HISTORY.md"))
        {
            AppendHeading(text, "IMPROVEMENT-WORKLIST-HISTORY.md", heading, line);
        }

        text.Append('\n').Append("## Closed item index").Append('\n').Append('\n');

        foreach (var item in ItemsIn(root, "IMPROVEMENT-WORKLIST-HISTORY.md"))
        {
            text.Append("- **").Append(item.Id).Append("** — ").Append(item.Label).Append(" (line ")
                .Append(item.Line).Append(')').Append('\n');
        }

        text.Append('\n').Append("The active ledger: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md).")
            .Append('\n');

        return text.ToString();
    }

    private static void AppendSectionMap(StringBuilder text, string root)
    {
        var entries = new SortedDictionary<string, List<(string File, string Role, string Heading, int Line)>>(SectionOrder);

        foreach (var document in ArchitectureDocuments)
        {
            foreach (var (heading, line) in HeadingsIn(root, document.File))
            {
                var match = SectionNumber.Match(heading);

                if (!match.Success)
                {
                    continue;
                }

                var number = match.Groups["number"].Value;

                if (!entries.TryGetValue(number, out var list))
                {
                    list = [];
                    entries[number] = list;
                }

                list.Add((document.File, document.Role, heading, line));
            }
        }

        text.Append("## Stable section map").Append('\n').Append('\n');
        text.Append("A citation such as `§17.9` may have an active rule and companion entries; every document")
            .Append('\n');
        text.Append("carrying the number is listed under it.").Append('\n').Append('\n');

        foreach (var (number, documents) in entries)
        {
            text.Append("- `").Append(number).Append("` — ");

            text.AppendJoin("; ", documents.Select(document =>
                $"[{document.Heading.Replace("]", "\\]", StringComparison.Ordinal)}]"
                + $"({document.File}#{AnchorOf(document.Heading)}) ({document.Role}, line {document.Line})"));

            text.Append('\n');
        }

        text.Append('\n');
    }

    private static IEnumerable<(string Id, string Label, int Line)> ItemsIn(string root, string file)
    {
        var path = Path.Combine(root, file);

        if (!File.Exists(path))
        {
            yield break;
        }

        var content = File.ReadAllText(path);

        foreach (Match match in WorklistItem.Matches(content))
        {
            var label = LineBreakInLabel.Replace(match.Groups["label"].Value.Trim(), " ");
            var id = WorklistItemId.Match(label);

            if (!id.Success)
            {
                continue;
            }

            var line = content.AsSpan(0, match.Index).Count('\n') + 1;
            yield return (id.Groups["id"].Value, label[id.Length..].TrimStart('.', ' '), line);
        }
    }

    private static void AppendHeader(StringBuilder text, string title)
    {
        text.Append(title).Append('\n').Append('\n');
        text.Append("_Generated by `").Append(RefreshCommand).Append("`; do not edit by hand._")
            .Append('\n').Append('\n');
    }

    private static Dictionary<string, int> GeneratedLineCounts(
        string architecture,
        string worklist) =>
        new(StringComparer.Ordinal)
        {
            [ArchitectureReferenceFile] = LineCount(architecture),
            [WorklistReferenceFile] = LineCount(worklist),
        };

    private static string DocumentationIndex(
        string root,
        string architecture,
        string worklist,
        string? documentsContent = null)
    {
        var generated = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [ArchitectureReferenceFile] = architecture,
            [WorklistReferenceFile] = worklist,
        };
        var documents = new List<DocumentEntry>();
        var sections = new List<SectionEntry>();

        foreach (var document in EntryDocuments.Where(document => document.File != DocumentationIndexFile))
        {
            var content = generated.TryGetValue(document.File, out var generatedContent)
                ? generatedContent
                : File.Exists(Path.Combine(root, document.File))
                    ? File.ReadAllText(Path.Combine(root, document.File))
                    : string.Empty;
            var headings = DocumentHeadings(content);

            documents.Add(new DocumentEntry(
                document.File,
                document.Role,
                document.Purpose,
                [.. headings.Select(heading => new HeadingEntry(heading.Text, heading.Line, heading.Anchor, heading.Section))]));

            if (ArchitectureDocuments.Any(candidate => candidate.File == document.File))
            {
                sections.AddRange(headings
                    .Where(heading => heading.Section is not null)
                    .Select(heading => new SectionEntry(
                        heading.Section!,
                        document.File,
                        document.Role,
                        heading.Text,
                        heading.Line,
                        heading.Anchor)));
            }
        }

        if (documentsContent is not null)
        {
            var documentsHeadings = DocumentHeadings(documentsContent);
            var insertAt = documents.FindIndex(document => document.Path == DocumentationIndexFile);
            documents.Insert(
                insertAt < 0 ? documents.Count : insertAt,
                new DocumentEntry(
                    DocumentsFile,
                    "Human documentation map",
                    "document roles, authority, quick routes, regeneration commands and code entry points",
                    [.. documentsHeadings.Select(heading => new HeadingEntry(
                        heading.Text, heading.Line, heading.Anchor, heading.Section))]));
        }

        var model = new DocumentationIndexModel(
            SchemaVersion: 1,
            Documents: documents,
            Sections: [.. sections.OrderBy(section => section.Section, SectionOrder)
                .ThenBy(section => section.Path, StringComparer.Ordinal)
                .ThenBy(section => section.Line)],
            ActiveItems: [.. ItemsIn(root, "IMPROVEMENT-WORKLIST.md").Select(item => new WorklistItemEntry(
                item.Id, item.Label, "IMPROVEMENT-WORKLIST.md", item.Line))],
            ProgrammeItems: [.. ItemsIn(root, "IMPROVEMENT-WORKLIST-PROGRAM.md").Select(item => new WorklistItemEntry(
                item.Id, item.Label, "IMPROVEMENT-WORKLIST-PROGRAM.md", item.Line))],
            HistoricalItems: [.. ItemsIn(root, "IMPROVEMENT-WORKLIST-HISTORY.md").Select(item => new WorklistItemEntry(
                item.Id, item.Label, "IMPROVEMENT-WORKLIST-HISTORY.md", item.Line))],
            Commands: [.. RegenerationCommands.Select(command => new CommandEntry(command.Task, command.Command))],
            Routes: [.. QuickRoutes.Select(route => new RouteEntry(route.Topic, route.Route))],
            CodeEntryPoints: [.. CodeEntryPoints.Select(entry => new CodeEntryPoint(entry.Path, entry.Role))]);

        return JsonSerializer.Serialize(model, JsonOptions).Replace("\r\n", "\n", StringComparison.Ordinal) + "\n";
    }

    private static IReadOnlyList<(string Text, int Line, string Anchor, string? Section)> DocumentHeadings(string content)
    {
        var headings = new List<(string Text, int Line, string Anchor, string? Section)>();

        foreach (Match match in Heading.Matches(content))
        {
            var text = match.Groups["text"].Value.Trim();

            if (string.IsNullOrWhiteSpace(text))
            {
                continue;
            }

            var line = content.AsSpan(0, match.Index).Count('\n') + 1;
            var number = SectionNumber.Match(text);
            headings.Add((
                text,
                line,
                AnchorOf(text),
                number.Success ? number.Groups["number"].Value : null));
        }

        return headings;
    }

    private sealed record DocumentationIndexModel(
        int SchemaVersion,
        IReadOnlyList<DocumentEntry> Documents,
        IReadOnlyList<SectionEntry> Sections,
        IReadOnlyList<WorklistItemEntry> ActiveItems,
        IReadOnlyList<WorklistItemEntry> ProgrammeItems,
        IReadOnlyList<WorklistItemEntry> HistoricalItems,
        IReadOnlyList<CommandEntry> Commands,
        IReadOnlyList<RouteEntry> Routes,
        IReadOnlyList<CodeEntryPoint> CodeEntryPoints);

    private sealed record DocumentEntry(
        string Path,
        string Role,
        string Purpose,
        IReadOnlyList<HeadingEntry> Headings);

    private sealed record HeadingEntry(string Text, int Line, string Anchor, string? Section);

    private sealed record SectionEntry(
        string Section,
        string Path,
        string Role,
        string Text,
        int Line,
        string Anchor);

    private sealed record WorklistItemEntry(string Id, string Label, string Path, int Line);

    private sealed record CommandEntry(string Task, string Command);

    private sealed record RouteEntry(string Topic, string Route);

    private sealed record CodeEntryPoint(string Path, string Role);

    private static int LineCount(string content) =>
        content.Count(character => character == '\n');

    private static int CompareSectionNumbers(string left, string right)
    {
        var leftParts = left.Split('.');
        var rightParts = right.Split('.');

        for (var index = 0; index < Math.Min(leftParts.Length, rightParts.Length); index++)
        {
            var leftMatch = SectionComponent.Match(leftParts[index]);
            var rightMatch = SectionComponent.Match(rightParts[index]);

            if (!leftMatch.Success || !rightMatch.Success)
            {
                return string.CompareOrdinal(left, right);
            }

            var number = int.Parse(leftMatch.Groups["number"].Value, System.Globalization.CultureInfo.InvariantCulture)
                .CompareTo(int.Parse(rightMatch.Groups["number"].Value, System.Globalization.CultureInfo.InvariantCulture));

            if (number != 0)
            {
                return number;
            }

            var suffix = string.CompareOrdinal(
                leftMatch.Groups["suffix"].Value,
                rightMatch.Groups["suffix"].Value);

            if (suffix != 0)
            {
                return suffix;
            }
        }

        return leftParts.Length.CompareTo(rightParts.Length);
    }

    private static void AppendDocuments(
        StringBuilder text,
        string root,
        IReadOnlyList<(string File, string Role, string Purpose)> documents,
        IReadOnlyDictionary<string, int>? generatedLineCounts = null)
    {
        text.Append("## Documents").Append('\n').Append('\n');

        foreach (var document in documents)
        {
            var path = Path.Combine(root, document.File);
            var lines = generatedLineCounts is not null && generatedLineCounts.TryGetValue(document.File, out var generated)
                ? generated
                : File.Exists(path) ? File.ReadAllLines(path).Length : 0;

            text.Append("- [").Append(document.File).Append("](").Append(document.File).Append(") — ")
                .Append(document.Role).Append(": ").Append(document.Purpose)
                .Append(" (").Append(lines).Append(" lines).").Append('\n');
        }

        text.Append('\n');
    }

    private static IEnumerable<(string Text, int Line)> HeadingsIn(string root, string file)
    {
        var path = Path.Combine(root, file);

        if (!File.Exists(path))
        {
            return [];
        }

        var content = File.ReadAllText(path);

        return Heading.Matches(content)
            .Select(match => (
                Text: match.Groups["text"].Value.Trim(),
                Line: content.AsSpan(0, match.Index).Count('\n') + 1))
            .Where(heading => !string.IsNullOrWhiteSpace(heading.Text));
    }

    private static void AppendHeading(StringBuilder text, string file, string heading, int line)
    {
        text.Append("- [").Append(heading.Replace("]", "\\]", StringComparison.Ordinal)).Append("](")
            .Append(file).Append('#').Append(AnchorOf(heading)).Append(") (line ")
            .Append(line).Append(')').Append('\n');
    }

    // The heading anchor GitHub produces: punctuation is removed, spaces become hyphens, and
    // runs of spaces keep their hyphens, so an em dash between spaces leaves a double hyphen.
    internal static string AnchorOf(string heading)
    {
        var builder = new StringBuilder();

        foreach (var character in heading.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(character) || character is '-' or '_')
            {
                builder.Append(character);
            }
            else if (character == ' ')
            {
                builder.Append('-');
            }
        }

        return builder.ToString();
    }

    internal static void Write(string root)
    {
        foreach (var (relativePath, content) in Render(root))
        {
            File.WriteAllText(Path.Combine(root, relativePath), content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }
    }
}
