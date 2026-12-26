using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

using DSAExperimentation.Learning.Export;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Library;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Documentation;

// The generated map of the repository's documents. The rules in force are in ARCHITECTURE.md, and the companions carry
// its section numbers for the reasons, the measurements and the examples; the worklist holds open work only. What is
// finished is in git, and the map says at which commit. No line number is written, because every edit of a document
// would make the map stale.
internal static class ReferenceDocuments
{
    internal const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- docs";

    internal const string DocumentsFile = "DOCUMENTS.md";

    internal const string ArchitectureReferenceFile = "ARCHITECTURE-REFERENCE.md";

    internal const string DocumentationIndexFile = "DOCUMENTATION-INDEX.json";

    private const string WorklistFile = "IMPROVEMENT-WORKLIST.md";

    // The last commit that had the retired files in its tree.
    private const string ArchiveCommit = "2a4723893";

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
        ("ARCHITECTURE-RATIONALE.md", "Rationale", "operational notes and case studies behind the rules"),
        ("ARCHITECTURE-EVIDENCE.md", "Evidence", "measurements, run logs and generated-code inspections"),
        ("ARCHITECTURE-REPRESENTATIONS.md", "Decisions", "the detailed representation-decision rationale"),
        ("ARCHITECTURE-EXAMPLES.md", "Worked examples", "the worked examples linked from the active rules"),
    ];

    private static readonly IReadOnlyList<(string File, string Content)> ArchivedFiles =
    [
        ("ARCHITECTURE-HISTORY.md", "how the rules changed, and the log of the migration"),
        ("ARCHITECTURE-INVENTORY.md", "the list of folders and types that was kept by hand"),
        ("IMPROVEMENT-WORKLIST-HISTORY.md", "phases 0 to 4 and the decisions of the loop"),
        ("IMPROVEMENT-WORKLIST-PROGRAM.md", "phase 5, the arity research, Programs B and S to W, and Program Y's batches 1, 2 and 4"),
        ("IMPROVEMENT-WORKLIST.md", "Program X, the owner's answers, and the finished items of the ledger"),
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
        ("a rule, law or invariant", "[ARCHITECTURE.md](ARCHITECTURE.md) (which document carries a number: [ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md))"),
        ("why a rule exists", "[ARCHITECTURE-RATIONALE.md](ARCHITECTURE-RATIONALE.md), and for how it changed the [archive](#archive)"),
        ("measurements or generated-code evidence", "[ARCHITECTURE-EVIDENCE.md](ARCHITECTURE-EVIDENCE.md) and [measurement evidence](DSAExperimentation.Learning/Generated/Evidence/README.md)"),
        ("a representation decision", "[ARCHITECTURE-REPRESENTATIONS.md](ARCHITECTURE-REPRESENTATIONS.md)"),
        ("a worked example", "[ARCHITECTURE-EXAMPLES.md](ARCHITECTURE-EXAMPLES.md)"),
        ("open work and questions for the owner", "[IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md), and the programme in progress in [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md)"),
        ("a nomos rule that DSA asked for", "[NOMOS-REQUESTS.md](NOMOS-REQUESTS.md)"),
        ("what the coverage guard checks", "[COVERAGE-OBJECTIVES.md](COVERAGE-OBJECTIVES.md)"),
        ("finished work, or an id the worklist does not have", "the [archive](#archive)"),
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
        ("ARCHITECTURE-REFERENCE.md", "Generated section map", "which documents carry each section number"),
        ("ARCHITECTURE.md", "Active rules", "the architectural rules in force, with stable section numbers"),
        ("ARCHITECTURE-RATIONALE.md", "Rationale", "operational notes and case studies behind the rules"),
        ("ARCHITECTURE-EVIDENCE.md", "Evidence", "measurements, run logs and generated-code inspections"),
        ("ARCHITECTURE-REPRESENTATIONS.md", "Decisions", "the detailed representation-decision rationale"),
        ("ARCHITECTURE-EXAMPLES.md", "Worked examples", "the worked examples linked from the active rules"),
        ("IMPROVEMENT-WORKLIST.md", "Open work", "what is open, what waits for a measurement and what waits for the owner"),
        ("IMPROVEMENT-WORKLIST-PROGRAM.md", "Programme in progress", "the design, the decisions and the open parts of Program Y"),
        ("NOMOS-REQUESTS.md", "Requests to nomos", "the checks and repairs DSA asks nomos for, N1 to N172"),
        ("COVERAGE-OBJECTIVES.md", "Coverage goals", "the objectives the field-coverage guard reads"),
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
        var documents = DocumentsReference();

        return
        [
            (DocumentsFile, documents),
            (ArchitectureReferenceFile, architecture),
            (DocumentationIndexFile, DocumentationIndex(root, architecture, documents)),
        ];
    }

    internal static string DocumentsReference()
    {
        var text = new StringBuilder();

        AppendHeader(text, "# Documents");
        text.Append("The repository's human and agent navigation map. Start at the document with the role")
            .Append('\n');
        text.Append("you need; the generated indexes join the authored documents without replacing them.")
            .Append('\n').Append('\n');

        AppendDocuments(text, EntryDocuments);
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
        text.Append("- Rationale: [ARCHITECTURE-RATIONALE.md](ARCHITECTURE-RATIONALE.md).").Append('\n');
        text.Append("- Measurements and generated-code evidence: [ARCHITECTURE-EVIDENCE.md](ARCHITECTURE-EVIDENCE.md) and the learning [measurement evidence](DSAExperimentation.Learning/Generated/Evidence/README.md).")
            .Append('\n');
        text.Append("- Representation decisions and worked examples: [ARCHITECTURE-REPRESENTATIONS.md](ARCHITECTURE-REPRESENTATIONS.md) and [ARCHITECTURE-EXAMPLES.md](ARCHITECTURE-EXAMPLES.md).")
            .Append('\n');
        text.Append("- Open work: [IMPROVEMENT-WORKLIST.md](IMPROVEMENT-WORKLIST.md) and [IMPROVEMENT-WORKLIST-PROGRAM.md](IMPROVEMENT-WORKLIST-PROGRAM.md).")
            .Append('\n');
        text.Append("- Generated learning views and the two JSON indexes are projections; refresh them from code and never edit them by hand.")
            .Append('\n').Append('\n');

        text.Append("## Citation and navigation rules").Append('\n').Append('\n');
        text.Append("- Architectural section numbers (`§17.9`, `ARCHITECTURE 21.4`) are stable; ")
            .Append("[ARCHITECTURE-REFERENCE.md](ARCHITECTURE-REFERENCE.md) maps each number to every document carrying it.")
            .Append('\n');
        text.Append("- An item of the worklist is deleted when it is finished. Its id is not used again, so that a comment that cites it")
            .Append('\n');
        text.Append("  still finds its record in the archive.")
            .Append('\n');
        text.Append("- Learning views are generated from code by the Learning project; regenerate them with their")
            .Append('\n');
        text.Append("  documented commands rather than editing generated Markdown by hand.")
            .Append('\n').Append('\n');

        AppendArchive(text);
        return text.ToString();
    }

    private static void AppendArchive(StringBuilder text)
    {
        text.Append("## Archive").Append('\n').Append('\n');
        text.Append("What is finished is not kept beside what is open. It is in git, at `").Append(ArchiveCommit)
            .Append("`, the last commit that had it:").Append('\n').Append('\n');

        foreach (var (file, content) in ArchivedFiles)
        {
            text.Append("- `").Append(file).Append("` — ").Append(content).Append('.').Append('\n');
        }

        text.Append('\n').Append("To find an id or a word there, then to read around it:").Append('\n').Append('\n');
        text.Append("```bash").Append('\n');
        text.Append("git grep -n \"P2\\.7\" ").Append(ArchiveCommit).Append(" -- \"*.md\"").Append('\n');
        text.Append("git show ").Append(ArchiveCommit).Append(":ARCHITECTURE-HISTORY.md | sed -n '100,160p'").Append('\n');
        text.Append("```").Append('\n');
    }

    internal static string ArchitectureReference(string root)
    {
        var text = new StringBuilder();

        AppendHeader(text, "# Architecture reference");
        text.Append("Which documents carry a section number. [ARCHITECTURE.md](ARCHITECTURE.md) states what is in force and keeps every")
            .Append('\n');
        text.Append("number; the companions hold the reasons, the measurements, the decisions and the examples under the same numbers.")
            .Append('\n');
        text.Append("Repository-wide documentation map: [DOCUMENTS.md](DOCUMENTS.md).")
            .Append('\n').Append('\n');

        AppendDocuments(text, ArchitectureDocuments);
        AppendSectionMap(text, root);
        return text.ToString();
    }

    private static void AppendSectionMap(StringBuilder text, string root)
    {
        var entries = new SortedDictionary<string, List<(string File, string Role, string Heading)>>(SectionOrder);

        foreach (var document in ArchitectureDocuments)
        {
            foreach (var heading in HeadingsIn(root, document.File))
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

                list.Add((document.File, document.Role, heading));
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
                + $"({document.File}#{AnchorOf(document.Heading)}) ({document.Role})"));

            text.Append('\n');
        }
    }

    private static IEnumerable<(string Id, string Label)> OpenItems(string root)
    {
        var path = Path.Combine(root, WorklistFile);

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

            yield return (id.Groups["id"].Value, label[id.Length..].TrimStart('.', ' '));
        }
    }

    private static void AppendHeader(StringBuilder text, string title)
    {
        text.Append(title).Append('\n').Append('\n');
        text.Append("_Generated by `").Append(RefreshCommand).Append("`; do not edit by hand._")
            .Append('\n').Append('\n');
    }

    private static string DocumentationIndex(string root, string architecture, string documentsContent)
    {
        var generated = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [ArchitectureReferenceFile] = architecture,
        };
        var documents = new List<DocumentEntry>();

        foreach (var document in EntryDocuments.Where(document => document.File != DocumentationIndexFile))
        {
            var content = generated.TryGetValue(document.File, out var generatedContent)
                ? generatedContent
                : File.Exists(Path.Combine(root, document.File))
                    ? File.ReadAllText(Path.Combine(root, document.File))
                    : string.Empty;

            documents.Add(new DocumentEntry(document.File, document.Role, document.Purpose, DocumentHeadings(content)));
        }

        documents.Add(new DocumentEntry(
            DocumentsFile,
            "Human documentation map",
            "document roles, authority, quick routes, regeneration commands, code entry points and the archive",
            DocumentHeadings(documentsContent)));

        var model = new DocumentationIndexModel(
            SchemaVersion: 2,
            Documents: documents,
            OpenItems: [.. OpenItems(root).Select(item => new WorklistItemEntry(item.Id, item.Label))],
            Commands: [.. RegenerationCommands.Select(command => new CommandEntry(command.Task, command.Command))],
            Routes: [.. QuickRoutes.Select(route => new RouteEntry(route.Topic, route.Route))],
            CodeEntryPoints: [.. CodeEntryPoints.Select(entry => new CodeEntryPoint(entry.Path, entry.Role))]);

        return JsonSerializer.Serialize(model, JsonOptions).Replace("\r\n", "\n", StringComparison.Ordinal) + "\n";
    }

    private static IReadOnlyList<HeadingEntry> DocumentHeadings(string content) =>
    [
        .. Heading.Matches(content)
            .Select(match => match.Groups["text"].Value.Trim())
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .Select(text => new HeadingEntry(text, AnchorOf(text), NumberOf(text))),
    ];

    private static string? NumberOf(string heading)
    {
        var number = SectionNumber.Match(heading);
        return number.Success ? number.Groups["number"].Value : null;
    }

    private sealed record DocumentationIndexModel(
        int SchemaVersion,
        IReadOnlyList<DocumentEntry> Documents,
        IReadOnlyList<WorklistItemEntry> OpenItems,
        IReadOnlyList<CommandEntry> Commands,
        IReadOnlyList<RouteEntry> Routes,
        IReadOnlyList<CodeEntryPoint> CodeEntryPoints);

    private sealed record DocumentEntry(
        string Path,
        string Role,
        string Purpose,
        IReadOnlyList<HeadingEntry> Headings);

    private sealed record HeadingEntry(string Text, string Anchor, string? Section);

    private sealed record WorklistItemEntry(string Id, string Label);

    private sealed record CommandEntry(string Task, string Command);

    private sealed record RouteEntry(string Topic, string Route);

    private sealed record CodeEntryPoint(string Path, string Role);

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
        IReadOnlyList<(string File, string Role, string Purpose)> documents)
    {
        text.Append("## Documents").Append('\n').Append('\n');

        foreach (var document in documents)
        {
            text.Append("- [").Append(document.File).Append("](").Append(document.File).Append(") — ")
                .Append(document.Role).Append(": ").Append(document.Purpose).Append('.').Append('\n');
        }

        text.Append('\n');
    }

    private static IEnumerable<string> HeadingsIn(string root, string file)
    {
        var path = Path.Combine(root, file);
        return File.Exists(path) ? DocumentHeadings(File.ReadAllText(path)).Select(heading => heading.Text) : [];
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
