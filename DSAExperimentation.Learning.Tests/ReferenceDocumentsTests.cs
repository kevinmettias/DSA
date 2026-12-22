using System.Text.RegularExpressions;

using DSAExperimentation.Learning.Documentation;
using DSAExperimentation.Learning.Evidence;

namespace DSAExperimentation.Learning.Tests;

// The generated architecture and worklist references: the active rules and the detailed evidence,
// history, examples, decisions and inventories stay in their separate documents with stable section
// headings, while the references give one navigable index over every heading and document.
public sealed class ReferenceDocumentsTests
{
    private static readonly Regex Heading =
        new(@"^(?<level>#{2,6})[ \t]+(?<text>[^\r\n]+?)[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.CultureInvariant);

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
        $"- [{heading.Replace("]", "\\]", StringComparison.Ordinal)}]({file}#{EvidenceModel.AnchorOf(heading)})";

    private static string Normalized(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
}
