using System.Text.RegularExpressions;

using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The blind practice lists (ARCHITECTURE 21.7, P1.6): each entry is exactly LeetCode's title and URL
// and nothing else, the body names no concept, variation, strategy or family, the key lists the same
// problems in the same order with what each takes, and the union across the families is the all list.
// The tests read the committed files, so a hand-added label fails here as well as in the freshness
// check. The order is the fixed-seed FNV-1a hash, so it holds across processes and runs.
public sealed partial class BlindListTests
{
    private static readonly Regex EntryLine = new(
        @"^- \[(?<title>.+)\]\((?<url>https://leetcode\.com/problems/(?<slug>[^/]+)/)\)$",
        RegexOptions.CultureInvariant);

    private static readonly Regex Link = new(
        @"^- \[(?<title>.+?)\]\((?<url>[^)]+)\)",
        RegexOptions.CultureInvariant);

    [Fact]
    public void EveryBlindEntry_IsExactlyTheCatalogsTitleAndUrl()
    {
        foreach (var path in BlindPagePaths())
        {
            foreach (var line in EntryLines(ContentOf(path)))
            {
                var match = EntryLine.Match(line);

                Assert.True(match.Success, $"{path}: '{line}' is not exactly one [title](url) entry.");

                var question = LeetCodeCatalog.Question(match.Groups["slug"].Value);

                Assert.Equal($"- [{question.Title}]({question.Url.AbsoluteUri})", line);
            }
        }
    }

    [Fact]
    public void ABlindPage_NamesNoConceptVariationFamilyOrStrategy()
    {
        var names = NamesOnAPage();

        foreach (var path in BlindPagePaths())
        {
            foreach (var line in ContentOf(path).Split('\n')
                .Where(line => line.Length > 0 && !line.StartsWith("- ", StringComparison.Ordinal)))
            {
                foreach (var name in names)
                {
                    Assert.False(
                        line.Contains(name, StringComparison.Ordinal),
                        $"{path} names '{name}' in its body: {line}");
                }
            }
        }
    }

    [Fact]
    public void EachBlindList_MatchesItsKeysProblemsEntryForEntry()
    {
        foreach (var definition in FamilySet.All())
        {
            Assert.Equal(
                LinksIn(ContentOf(StudyPages.BlindPagePath(definition.Family))),
                LinksIn(ContentOf(StudyPages.BlindKeyPath(definition.Family))));
        }

        Assert.Equal(
            LinksIn(ContentOf(StudyPages.AllBlindPagePath)),
            LinksIn(ContentOf(StudyPages.AllBlindKeyPath)));
    }

    [Fact]
    public void EachKeyEntry_NamesTheFamilyConceptAndVariationTheProblemTakes()
    {
        var line = ContentOf(StudyPages.AllBlindKeyPath)
            .Split('\n')
            .Single(entry => entry.Contains("[Maximum Depth of Binary Tree]", StringComparison.Ordinal));

        Assert.Contains("[Recursive decomposition](path-recursive-decomposition.md) / [Tree fold](../Concepts/TreeFold.md) / Height measure", line);
        Assert.Contains("[Recursive decomposition](path-recursive-decomposition.md) / [Binary-tree fold](../Concepts/BinaryTreeFold.md) / Height measure", line);
    }

    [Fact]
    public void TheAllBlindList_IsTheUnionOfTheFamiliesProblems()
    {
        var familyProblems = FamilySet.All()
            .SelectMany(definition => LinksIn(ContentOf(StudyPages.BlindPagePath(definition.Family))))
            .Select(link => link.Url)
            .ToHashSet(StringComparer.Ordinal);
        var allProblems = LinksIn(ContentOf(StudyPages.AllBlindPagePath))
            .Select(link => link.Url)
            .ToHashSet(StringComparer.Ordinal);

        Assert.Equal(familyProblems, allProblems);
    }

    [Fact]
    public void TheAllBlindList_HoldsEachProblemOnce()
    {
        var urls = LinksIn(ContentOf(StudyPages.AllBlindPagePath)).Select(link => link.Url).ToList();

        Assert.Equal(urls.Distinct(StringComparer.Ordinal).Count(), urls.Count);
    }

    [Fact]
    public void TheAllBlindList_IsOrderedByTheFixedSeedHash()
    {
        var slugs = LinksIn(ContentOf(StudyPages.AllBlindPagePath)).Select(link => SlugOf(link.Url)).ToList();
        var ordered = slugs.OrderBy(BlindList.HashOf).ThenBy(slug => slug, StringComparer.Ordinal).ToList();

        Assert.Equal(ordered, slugs);
    }

    [Fact]
    public void Of_OrdersItsEntriesByTheFixedSeedHash()
    {
        var slugs = BlindList.Of(FamilySet.All()).Entries.Select(entry => entry.TitleSlug).ToList();
        var ordered = slugs.OrderBy(BlindList.HashOf).ThenBy(slug => slug, StringComparer.Ordinal).ToList();

        Assert.Equal(ordered, slugs);
    }

    [Fact]
    public void Render_WritesOneTitleAndUrlLinePerEntry()
    {
        var list = BlindList.Of(FamilySet.All());
        var lines = EntryLines(list.Render("study"));

        Assert.Equal(list.Entries.Count, lines.Count);
        Assert.All(lines, line => Assert.True(EntryLine.IsMatch(line), line));
    }

    [Fact]
    public void RenderKey_NamesTheFamilyConceptAndVariationTheEntryTakes()
    {
        var list = BlindList.Of(FamilySet.All());
        var line = EntryLines(list.RenderKey("study"))
            .Single(entry => entry.Contains("[Maximum Depth of Binary Tree]", StringComparison.Ordinal));

        Assert.Contains("[Recursive decomposition](path-recursive-decomposition.md) / [Tree fold](../Concepts/TreeFold.md) / Height measure", line);
    }

    // A family with no slice problems says so on both pages rather than showing a bare header, and
    // the sentence carries no concept name, so the blind list stays blind.
    [Fact]
    public void AnEmptyList_SaysNoProblemsAreRecorded()
    {
        var list = new BlindList([]);

        Assert.Contains("No problems are recorded for this family yet.", list.Render("study"), StringComparison.Ordinal);
        Assert.Contains("No problems are recorded for this family yet.", list.RenderKey("study"), StringComparison.Ordinal);

        foreach (var definition in FamilySet.All().Where(definition => BlindList.Of([definition]).Entries.Count == 0))
        {
            Assert.Contains(
                "No problems are recorded for this family yet.",
                ContentOf(StudyPages.BlindPagePath(definition.Family)),
                StringComparison.Ordinal);
        }
    }

    [Fact]
    public void HashOf_IsStableForTheSameSlug()
    {
        var first = BlindList.HashOf("koko-eating-bananas");
        var second = BlindList.HashOf("koko-eating-bananas");

        Assert.Equal(first, second);
        Assert.NotEqual(first, BlindList.HashOf("sqrtx"));
    }

    // A key entry is navigable whole: its family link names the family's path and its concept link the
    // concept's page, and a family's key names only that family.
    [Fact]
    public void EveryKeyApplication_LinksTheFamiliesPath()
    {
        var familyLink = new Regex(@"\]\((?<path>path-[a-z-]+\.md)\) / \[", RegexOptions.CultureInvariant);
        var paths = FamilySet.All()
            .Select(definition => Path.GetFileName(StudyPages.PathPagePath(definition.Family)))
            .ToList();

        foreach (var definition in FamilySet.All())
        {
            var expected = Path.GetFileName(StudyPages.PathPagePath(definition.Family));

            foreach (var line in EntryLines(ContentOf(StudyPages.BlindKeyPath(definition.Family))))
            {
                Assert.All(familyLink.Matches(line), match => Assert.Equal(expected, match.Groups["path"].Value));
            }
        }

        foreach (var line in EntryLines(ContentOf(StudyPages.AllBlindKeyPath)))
        {
            Assert.All(familyLink.Matches(line), match => Assert.Contains(match.Groups["path"].Value, paths));
        }
    }

    [Fact]
    public void AKeyEntry_ReachesTheGeneratedProblemPage_TheBlindListDoesNot()
    {
        var keyLine = ContentOf(StudyPages.AllBlindKeyPath)
            .Split('\n')
            .Single(entry => entry.Contains("[Maximum Depth of Binary Tree]", StringComparison.Ordinal));
        var blindLine = ContentOf(StudyPages.AllBlindPagePath)
            .Split('\n')
            .Single(entry => entry.Contains("[Maximum Depth of Binary Tree]", StringComparison.Ordinal));

        Assert.Contains("(../Problems/maximum-depth-of-binary-tree.md)", keyLine, StringComparison.Ordinal);
        Assert.DoesNotContain("study page", blindLine, StringComparison.Ordinal);
    }

    private static IEnumerable<string> BlindPagePaths() =>
        [.. FamilySet.All().Select(definition => StudyPages.BlindPagePath(definition.Family)), StudyPages.AllBlindPagePath];

    private static string ContentOf(string relativePath) => File.ReadAllText(Path.Combine(TestRepository.Root(), relativePath));

    // The repository's checkout rewrites a committed Markdown file's lines to CRLF (core.autocrlf),
    // while the generator writes LF; a line taken from either is the entry without its terminator, so
    // the exact comparison below does not depend on which side of that rewrite produced the file.
    private static IReadOnlyList<string> EntryLines(string content) =>
        [.. content.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Split('\n')
            .Where(line => line.StartsWith("- ", StringComparison.Ordinal))];

    private static IReadOnlyList<(string Title, string Url)> LinksIn(string content) =>
        [.. EntryLines(content).Select(line =>
        {
            var match = Link.Match(line);

            Assert.True(match.Success, $"'{line}' is not a link entry.");

            return (match.Groups["title"].Value, match.Groups["url"].Value);
        })];

    private static string SlugOf(string url) => url.TrimEnd('/')[(url.TrimEnd('/').LastIndexOf('/') + 1)..];

    private static IReadOnlyList<string> NamesOnAPage() =>
        [.. ConceptSet.TypesIn(typeof(Concept).Assembly).Select(type => ConceptSet.InstanceOf(type).Title),
            .. ConceptSet.TypesIn(typeof(Concept).Assembly).SelectMany(ConceptSet.VariationsOf).Select(variation => variation.Title),
            .. FamilySet.All().Select(definition => definition.Title),
            .. Enum.GetValues<ConceptFamily>().Select(family => family.ToString())];
}
