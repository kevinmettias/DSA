using System.Text.Json;
using System.Text.RegularExpressions;

using DSAExperimentation.Learning.Documentation;

namespace DSAExperimentation.Learning.Tests;

// The generated architecture and worklist references: the active rules and the detailed evidence,
// history, examples, decisions and inventories stay in their separate documents with stable section
// headings, while the references give one navigable index over every heading and document.
public sealed class ReferenceDocumentsTests
{
    private static readonly Regex Heading =
        new(@"^(?<level>#{2,6})[ \t]+(?<text>[^\r\n]+?)[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.CultureInvariant);

    private static readonly Regex Link =
        new(@"(?<!\\)\]\((?<target>[^)\s]+)\)", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly string[] ArchitectureFiles =
    [
        "ARCHITECTURE.md",
        "ARCHITECTURE-RATIONALE.md",
        "ARCHITECTURE-HISTORY.md",
        "ARCHITECTURE-EVIDENCE.md",
        "ARCHITECTURE-REPRESENTATIONS.md",
        "ARCHITECTURE-EXAMPLES.md",
        "ARCHITECTURE-INVENTORY.md",
    ];

    private static readonly string[] WorklistFiles =
    [
        "IMPROVEMENT-WORKLIST.md",
        "IMPROVEMENT-WORKLIST-PROGRAM.md",
        "IMPROVEMENT-WORKLIST-HISTORY.md",
    ];

    [Fact]
    public void References_MatchTheRepository()
    {
        var root = TestRepository.Root();

        foreach (var (relativePath, content) in ReferenceDocuments.Render(root))
        {
            var committed = File.Exists(Path.Combine(root, relativePath))
                ? File.ReadAllText(Path.Combine(root, relativePath))
                : string.Empty;

            Assert.True(
                Normalized(content) == Normalized(committed),
                $"{relativePath} is stale. Refresh it with `{ReferenceDocuments.RefreshCommand}`.");
        }
    }

    [Fact]
    public void ArchitectureReference_IndexesEveryActiveRuleAndCompanionHeading()
    {
        var root = TestRepository.Root();
        var reference = Normalized(ReferenceDocuments.ArchitectureReference(root));

        foreach (var file in ArchitectureFiles)
        {
            Assert.Contains($"]({file})", reference, StringComparison.Ordinal);

            foreach (var heading in HeadingsIn(root, file))
            {
                Assert.Contains(HeadingLink(file, heading), reference, StringComparison.Ordinal);
            }
        }
    }

    [Fact]
    public void WorklistReference_IndexesEveryActiveAndHistoricalHeading()
    {
        var root = TestRepository.Root();
        var reference = Normalized(ReferenceDocuments.WorklistReference(root));

        foreach (var file in WorklistFiles)
        {
            Assert.Contains($"]({file})", reference, StringComparison.Ordinal);

            foreach (var heading in HeadingsIn(root, file))
            {
                Assert.Contains(HeadingLink(file, heading), reference, StringComparison.Ordinal);
            }
        }
    }

    [Fact]
    public void DocumentsReference_CoversEveryRootAndGeneratedEntryPoint()
    {
        var root = TestRepository.Root();
        var documents = Normalized(ReferenceDocuments.DocumentsReference(root));

        foreach (var file in ArchitectureFiles.Concat(WorklistFiles).Concat(["README.md", "AGENTS.md"]))
        {
            Assert.Contains($"]({file})", documents, StringComparison.Ordinal);
        }

        foreach (var generated in new[]
        {
            "DSAExperimentation.Learning/Generated/README.md",
            "DSAExperimentation.Learning/Generated/Problems/README.md",
            "DSAExperimentation.Learning/Generated/Evidence/README.md",
            "DSAExperimentation.Learning/Generated/Coverage/README.md",
            "DSAExperimentation.Learning/Generated/Specializations/README.md",
            "DSAExperimentation.Learning/Generated/Specializations/Matrices.md",
            "DSAExperimentation.Learning/Generated/Study/README.md",
            "DSAExperimentation.Learning/Generated/knowledge-model.json",
        })
        {
            Assert.Contains($"]({generated})", documents, StringComparison.Ordinal);
            Assert.True(File.Exists(Path.Combine(root, generated)), $"{generated} does not exist.");
        }
    }

    [Fact]
    public void ArchitectureReference_MapsEachStableSectionToEveryDocumentCarryingIt()
    {
        var reference = Normalized(ReferenceDocuments.ArchitectureReference(TestRepository.Root()));

        Assert.Contains("`17.9` — ", reference, StringComparison.Ordinal);
        Assert.Contains($"({"ARCHITECTURE.md"}#179-", reference, StringComparison.Ordinal);
        Assert.Contains("(ARCHITECTURE-RATIONALE.md#179-", reference, StringComparison.Ordinal);
        Assert.Contains("`21.23` — ", reference, StringComparison.Ordinal);
        Assert.Contains("(ARCHITECTURE-EVIDENCE.md#2123-", reference, StringComparison.Ordinal);
    }

    // The line break of a label would be that of the checkout, so that the index would be stale on every other system.
    [Fact]
    public void DocumentationIndex_KeepsNoLineBreakInsideAText()
    {
        var index = ReferenceDocuments.Render(TestRepository.Root()).Single(document => document.RelativePath == "DOCUMENTATION-INDEX.json");

        Assert.DoesNotContain("\\n", index.Content, StringComparison.Ordinal);
        Assert.DoesNotContain("\\r", index.Content, StringComparison.Ordinal);
    }

    [Fact]
    public void WorklistReference_IndexesActiveItemIds()
    {
        var reference = Normalized(ReferenceDocuments.WorklistReference(TestRepository.Root()));

        Assert.Contains("## Active item index", reference, StringComparison.Ordinal);
        Assert.Contains("- **L1** — ", reference, StringComparison.Ordinal);
        Assert.Contains("- **O11** — ", reference, StringComparison.Ordinal);
    }

    [Fact]
    public void WorklistReference_IndexesProgrammeItemIds()
    {
        var reference = Normalized(ReferenceDocuments.WorklistReference(TestRepository.Root()));

        Assert.Contains("## Programme item index", reference, StringComparison.Ordinal);
        Assert.Contains("- **P5.3** — ", reference, StringComparison.Ordinal);
        Assert.Contains("An item id may have more than one entry", reference, StringComparison.Ordinal);
    }

    [Fact]
    public void WorklistReference_ListsEveryOccurrenceOfARepeatedItemId()
    {
        var reference = Normalized(ReferenceDocuments.WorklistReference(TestRepository.Root()));

        Assert.True(
            reference.Split("- **V1** — ", StringSplitOptions.None).Length - 1 >= 2,
            "A repeated item id should have one index entry per occurrence.");
    }

    [Fact]
    public void WorklistReference_IndexesHistoricalItemIds()
    {
        var reference = Normalized(ReferenceDocuments.WorklistReference(TestRepository.Root()));

        Assert.Contains("## Closed item index", reference, StringComparison.Ordinal);
        Assert.Contains("- **P0.1** — ", reference, StringComparison.Ordinal);
        Assert.Contains("- **P1.1** — ", reference, StringComparison.Ordinal);
    }

    [Fact]
    public void DocumentationIndex_ExposesDocumentsSectionsAndWorklistItems()
    {
        var root = TestRepository.Root();
        using var document = JsonDocument.Parse(ReferenceDocuments.Render(root)
            .Single(entry => entry.RelativePath == ReferenceDocuments.DocumentationIndexFile).Content);
        var entry = document.RootElement;
        var documents = entry.GetProperty("documents").EnumerateArray().ToList();
        var sections = entry.GetProperty("sections").EnumerateArray().ToList();

        Assert.Contains(documents, candidate => candidate.GetProperty("path").GetString() == "ARCHITECTURE.md");
        Assert.Contains(documents, candidate => candidate.GetProperty("path").GetString() == "README.md");
        Assert.Contains(documents, candidate => candidate.GetProperty("path").GetString() == "DOCUMENTS.md");
        Assert.Contains(sections, section => section.GetProperty("section").GetString() == "17.9"
            && section.GetProperty("path").GetString() == "ARCHITECTURE.md");
        Assert.Contains(sections, section => section.GetProperty("section").GetString() == "17.9"
            && section.GetProperty("path").GetString() == "ARCHITECTURE-RATIONALE.md");
        Assert.Contains(entry.GetProperty("activeItems").EnumerateArray(), item => item.GetProperty("id").GetString() == "L1");
        Assert.Contains(entry.GetProperty("programmeItems").EnumerateArray(), item => item.GetProperty("id").GetString() == "P5.3");
        Assert.Contains(entry.GetProperty("historicalItems").EnumerateArray(), item => item.GetProperty("id").GetString() == "P0.1");
        Assert.Contains(entry.GetProperty("commands").EnumerateArray(), command => command.GetProperty("command").GetString() == ReferenceDocuments.RefreshCommand);
        Assert.Contains(entry.GetProperty("routes").EnumerateArray(), route => route.GetProperty("topic").GetString() == "a rule, law or invariant");
        Assert.Contains(entry.GetProperty("codeEntryPoints").EnumerateArray(), point => point.GetProperty("path").GetString() == "DSAExperimentation.Learning/");
    }

    [Fact]
    public void DocumentsReference_NamesExistingCodeAndTestEntryPoints()
    {
        var root = TestRepository.Root();
        var documents = Normalized(ReferenceDocuments.DocumentsReference(root));

        foreach (var path in new[]
        {
            "DSAExperimentation/",
            "DSAExperimentation.LeetCode/",
            "DSAExperimentation.LeetCode.Solutions/",
            "DSAExperimentation.Experiments/",
            "DSAExperimentation.Benchmarks/",
            "DSAExperimentation.Learning/",
            "DSAExperimentation.Tests/",
            "DSAExperimentation.LeetCode.Solutions.Tests/",
            "DSAExperimentation.Benchmarks.Tests/",
            "DSAExperimentation.Learning.Tests/",
            ".github/workflows/ci.yml",
            ".claude/workflows/",
        })
        {
            Assert.Contains($"`{path}`", documents, StringComparison.Ordinal);
            Assert.True(
                Directory.Exists(Path.Combine(root, path))
                || File.Exists(Path.Combine(root, path)),
                $"{path} does not exist.");
        }
    }

    [Fact]
    public void NavigationDocuments_RelativeLinksResolve()
    {
        var root = TestRepository.Root();
        var files = NavigationFiles(root);
        var findings = new List<string>();

        foreach (var file in files)
        {
            var content = MaskMarkdownCode(File.ReadAllText(Path.Combine(root, file)));
            var directory = Path.GetDirectoryName(Path.Combine(root, file)) ?? root;

            foreach (Match match in Link.Matches(content))
            {
                var target = match.Groups["target"].Value;

                if (target.StartsWith("http://", StringComparison.Ordinal)
                    || target.StartsWith("https://", StringComparison.Ordinal)
                    || target.StartsWith("mailto:", StringComparison.Ordinal)
                    || target.StartsWith('#'))
                {
                    continue;
                }

                var path = target.Split('#')[0];

                if (path.Length == 0)
                {
                    continue;
                }

                var resolved = Path.GetFullPath(Path.Combine(directory, path));

                if (!File.Exists(resolved) && !Directory.Exists(resolved))
                {
                    findings.Add($"{file} links {target}, which does not exist.");
                }
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void NavigationDocuments_AnchoredLinksResolve()
    {
        var root = TestRepository.Root();
        var files = NavigationFiles(root);
        var heading = new Regex(@"^#{1,6}[ \t]+(?<text>[^\r\n]+?)[ \t]*\r?$", RegexOptions.Multiline);
        var anchors = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        var findings = new List<string>();

        foreach (var file in files)
        {
            var content = MaskMarkdownCode(File.ReadAllText(Path.Combine(root, file)));
            var directory = Path.GetDirectoryName(Path.Combine(root, file)) ?? root;

            foreach (Match match in Link.Matches(content))
            {
                var target = match.Groups["target"].Value;

                if (target.StartsWith("http://", StringComparison.Ordinal)
                    || target.StartsWith("https://", StringComparison.Ordinal)
                    || target.StartsWith("mailto:", StringComparison.Ordinal)
                    || target.StartsWith('#'))
                {
                    continue;
                }

                var separator = target.IndexOf('#');

                if (separator < 0)
                {
                    continue;
                }

                var path = target[..separator];
                var anchor = target[(separator + 1)..];

                if (path.Length == 0 || !path.EndsWith(".md", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var resolved = Path.GetFullPath(Path.Combine(directory, path));

                if (!File.Exists(resolved))
                {
                    continue;
                }

                if (!anchors.TryGetValue(resolved, out var available))
                {
                    available = heading.Matches(File.ReadAllText(resolved))
                        .Select(match => ReferenceDocuments.AnchorOf(match.Groups["text"].Value))
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);
                    anchors[resolved] = available;
                }

                if (!available.Contains(anchor))
                {
                    findings.Add($"{file} links {target}, whose anchor does not exist.");
                }
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    // Every authored navigation document at the repository root and under `.claude`, derived rather
    // than hand-listed: a new root document or runbook enters the link and anchor guards without
    // anyone remembering to add it here. Generated pages are covered by LinkIntegrityTests and the
    // nomos markdown-links-resolve rule.
    private static IReadOnlyList<string> NavigationFiles(string root)
    {
        var files = Directory.EnumerateFiles(root, "*.md", SearchOption.TopDirectoryOnly);
        var agentDirectory = Path.Combine(root, ".claude");

        if (Directory.Exists(agentDirectory))
        {
            files = files.Concat(Directory.EnumerateFiles(agentDirectory, "*.md", SearchOption.AllDirectories));
        }

        return
        [
            .. files
                .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/'))
                .OrderBy(path => path, StringComparer.Ordinal)
        ];
    }

    // Markdown examples may spell links inside fenced blocks or inline backticks. Replace code
    // content with spaces so the navigation guard checks only links the renderer treats as links;
    // an inline code span may cross a line, but not a blank line, as in Markdown block parsing.
    private static string MaskMarkdownCode(string content)
    {
        var lines = content.Split('\n');
        var fence = false;
        var fenceMarker = '\0';
        var fenceLength = 0;
        int? inlineCode = null;

        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index];
            var trimmed = line.TrimStart(' ');
            var indented = line.Length - trimmed.Length <= 3;

            if (inlineCode is null && indented && trimmed.Length >= 3 && trimmed[0] is '`' or '~')
            {
                var marker = trimmed[0];
                var length = trimmed.TakeWhile(character => character == marker).Count();

                if (length >= 3 && (marker != '`' || !trimmed[length..].Contains('`', StringComparison.Ordinal)))
                {
                    if (!fence)
                    {
                        fence = true;
                        fenceMarker = marker;
                        fenceLength = length;
                    }
                    else if (marker == fenceMarker && length >= fenceLength)
                    {
                        fence = false;
                    }

                    lines[index] = new string(' ', line.Length);
                    continue;
                }
            }

            if (fence)
            {
                lines[index] = new string(' ', line.Length);
                continue;
            }

            if (string.IsNullOrWhiteSpace(line))
            {
                inlineCode = null;
                lines[index] = new string(' ', line.Length);
                continue;
            }

            var masked = line.ToCharArray();
            var cursor = 0;

            while (cursor < masked.Length)
            {
                if (inlineCode is { } openRun)
                {
                    var close = FindBacktickRun(masked, cursor, openRun);

                    if (close < 0)
                    {
                        Mask(masked, cursor, masked.Length);
                        break;
                    }

                    Mask(masked, cursor, close + openRun);
                    cursor = close + openRun;
                    inlineCode = null;
                    continue;
                }

                if (masked[cursor] != '`')
                {
                    cursor++;
                    continue;
                }

                var run = 0;
                while (cursor + run < masked.Length && masked[cursor + run] == '`')
                {
                    run++;
                }

                var closing = FindBacktickRun(masked, cursor + run, run);

                if (closing < 0)
                {
                    Mask(masked, cursor, masked.Length);
                    inlineCode = run;
                    break;
                }

                Mask(masked, cursor, closing + run);
                cursor = closing + run;
            }

            lines[index] = new string(masked);
        }

        return string.Join('\n', lines);
    }

    private static int FindBacktickRun(char[] line, int start, int run)
    {
        var cursor = start;

        while (cursor < line.Length)
        {
            if (line[cursor] != '`')
            {
                cursor++;
                continue;
            }

            var length = 0;
            while (cursor + length < line.Length && line[cursor + length] == '`')
            {
                length++;
            }

            if (length == run)
            {
                return cursor;
            }

            cursor += length;
        }

        return -1;
    }

    private static void Mask(char[] line, int start, int end)
    {
        for (var index = start; index < end; index++)
        {
            line[index] = ' ';
        }
    }

    [Fact]
    public void ArchitectureReference_OrdersStableSectionsNumerically()
    {
        var reference = Normalized(ReferenceDocuments.ArchitectureReference(TestRepository.Root()));

        Assert.True(
            reference.IndexOf("- `2` — ", StringComparison.Ordinal) < reference.IndexOf("- `10` — ", StringComparison.Ordinal));
        Assert.True(
            reference.IndexOf("- `17.2` — ", StringComparison.Ordinal) < reference.IndexOf("- `17.10` — ", StringComparison.Ordinal));
        Assert.True(
            reference.IndexOf("- `17.6` — ", StringComparison.Ordinal) < reference.IndexOf("- `17.6a` — ", StringComparison.Ordinal));
        Assert.True(
            reference.IndexOf("- `21.9` — ", StringComparison.Ordinal) < reference.IndexOf("- `21.12` — ", StringComparison.Ordinal));
    }

    [Fact]
    public void DocumentsReference_ListsQuickRoutesAndRegenerationCommands()
    {
        var documents = Normalized(ReferenceDocuments.DocumentsReference(TestRepository.Root()));

        Assert.Contains("## Authority", documents, StringComparison.Ordinal);
        Assert.Contains("- Active rules and invariants: [ARCHITECTURE.md](ARCHITECTURE.md).", documents, StringComparison.Ordinal);
        Assert.Contains("## Quick routes", documents, StringComparison.Ordinal);
        Assert.Contains("For a rule, law or invariant: [ARCHITECTURE.md](ARCHITECTURE.md)", documents, StringComparison.Ordinal);
        Assert.Contains("## Regeneration commands", documents, StringComparison.Ordinal);
        Assert.Contains($"- repository documentation references and index: `{ReferenceDocuments.RefreshCommand}`", documents, StringComparison.Ordinal);
        Assert.Contains("- full test suite: `dotnet test DSA.slnx`", documents, StringComparison.Ordinal);
    }

    [Fact]
    public void GeneratedReferences_LinkTheDocumentationMap()
    {
        var root = TestRepository.Root();

        Assert.Contains("[DOCUMENTS.md](DOCUMENTS.md)", Normalized(ReferenceDocuments.ArchitectureReference(root)), StringComparison.Ordinal);
        Assert.Contains("[DOCUMENTS.md](DOCUMENTS.md)", Normalized(ReferenceDocuments.WorklistReference(root)), StringComparison.Ordinal);
    }

    [Fact]
    public void EveryAuthoredNavigationDocument_LinksTheDocumentationMap()
    {
        var root = TestRepository.Root();

        foreach (var file in ArchitectureFiles.Concat(WorklistFiles).Concat(["README.md", "AGENTS.md"]))
        {
            Assert.Contains("[DOCUMENTS.md](DOCUMENTS.md)", Normalized(File.ReadAllText(Path.Combine(root, file))), StringComparison.Ordinal);
        }
    }

    [Fact]
    public void ArchitectureReference_KeepsActiveRulesSeparateFromCompanions()
    {
        var reference = Normalized(ReferenceDocuments.ArchitectureReference(TestRepository.Root()));
        var active = reference.IndexOf("## Active rules", StringComparison.Ordinal);
        var companions = reference.IndexOf("## Detailed companions", StringComparison.Ordinal);

        Assert.True(active >= 0 && companions > active);
        Assert.Contains("states what is in force and keeps every stable section number", reference, StringComparison.Ordinal);
        Assert.Contains("the rationale, history, measurements, decisions, examples and inventories", reference, StringComparison.Ordinal);
    }

    private static IReadOnlyList<string> HeadingsIn(string root, string file) =>
        Heading.Matches(File.ReadAllText(Path.Combine(root, file)))
            .Select(match => match.Groups["text"].Value.Trim())
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .ToList();

    private static string HeadingLink(string file, string heading) =>
        $"- [{heading.Replace("]", "\\]", StringComparison.Ordinal)}]({file}#{ReferenceDocuments.AnchorOf(heading)})";

    private static string Normalized(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
}
