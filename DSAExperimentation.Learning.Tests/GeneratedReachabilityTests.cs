using System.Text.RegularExpressions;

using DSAExperimentation.Learning.Library;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The generated views form one navigable web (ARCHITECTURE 21.7's study views): every generated page
// is reachable from the concept index by following relative links alone, so a reader who enters at
// the front door meets the problem index, every family's path, its practice list and key, the
// concept graph and the progress summary without knowing a path. The link-integrity test proves
// each link resolves; this proves the pages form a graph connected from its entrance.
public sealed partial class GeneratedReachabilityTests
{
    private static readonly Regex Link = new(@"\]\((?<href>[^)\s]+)\)", RegexOptions.CultureInvariant);

    private static readonly Lazy<IReadOnlyList<GeneratedPage>> Pages = new(() =>
        [.. ConceptPages.Render(), .. ProblemPages.Render(), .. StudyPages.Render(), .. LibraryPages.Render(TestRepository.Root())]);

    [Fact]
    public void EveryGeneratedPage_IsReachableFromTheConceptIndex()
    {
        var pages = Pages.Value.ToDictionary(page => Normalized(page.RelativePath), page => page.Content, StringComparer.Ordinal);
        var entrance = Normalized(ConceptPages.ReadmePath);
        var seen = new HashSet<string>(StringComparer.Ordinal) { entrance };
        var queue = new Queue<string>();
        queue.Enqueue(entrance);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var href in Link.Matches(pages[current]).Select(match => match.Groups["href"].Value))
            {
                var target = Resolve(current, href);

                if (IsFirstReachTo(target, pages, seen))
                {
                    queue.Enqueue(target);
                }
            }
        }

        var unreachable = pages.Keys.Where(path => !seen.Contains(path)).Order(StringComparer.Ordinal).ToList();

        Assert.True(
            unreachable.Count == 0,
            $"Unreachable from {entrance}: {string.Join(", ", unreachable)}.");
    }

    // The index pages a reader can land on directly - the problem index, the concept graph and the
    // specialization index - each link the front door, so a deep entry has a way home.
    [Fact]
    public void EveryIndexPage_ReachesTheFrontDoor()
    {
        foreach (var indexPage in new[] { ProblemPages.ReadmePath, RelationshipMap.RelativePath, SpecializationIndex.RelativePath, CoveragePage.RelativePath })
        {
            var page = Pages.Value.Single(candidate => candidate.RelativePath == indexPage);

            Assert.Contains("The concept index: [the concept index](../README.md).", page.Content, StringComparison.Ordinal);
        }
    }

    // The repository-relative path a link from the page names, or the empty string for a link that
    // leaves the generated pages (an external address, an anchor, or an authored file beside them).
    private static string Resolve(string pagePath, string href)
    {
        if (IsOffTheGeneratedPages(href))
        {
            return string.Empty;
        }

        var path = href.Split('#')[0];

        if (path.Length == 0)
        {
            return string.Empty;
        }

        var segments = new List<string>();

        foreach (var segment in $"{DirectoryOf(pagePath)}/{path}".Split('/'))
        {
            if (segment is "" or ".")
            {
                continue;
            }

            if (segment == "..")
            {
                if (segments.Count > 0)
                {
                    segments.RemoveAt(segments.Count - 1);
                }

                continue;
            }

            segments.Add(segment);
        }

        return string.Join('/', segments);
    }

    private static bool IsOffTheGeneratedPages(string href) =>
        href.StartsWith("http", StringComparison.Ordinal)
        || href.StartsWith("mailto:", StringComparison.Ordinal)
        || href.StartsWith('#');

    private static string DirectoryOf(string pagePath)
    {
        var lastSeparator = pagePath.LastIndexOf('/');

        if (lastSeparator < 0)
        {
            return string.Empty;
        }

        return pagePath[..lastSeparator];
    }

    // A target is queued the first time it is reached and only when it is one of the generated pages;
    // the reach itself is recorded, so a page reached twice is followed once.
    private static bool IsFirstReachTo(
        string target,
        IReadOnlyDictionary<string, string> pages,
        HashSet<string> seen) =>
        target.Length > 0 && pages.ContainsKey(target) && seen.Add(target);

    private static string Normalized(string relativePath) => relativePath.Replace('\\', '/');
}
