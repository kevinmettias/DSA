using System.Text.RegularExpressions;

using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The generated index's links: every relative link in a generated page must resolve to another
// generated page or an existing repository document (such as ARCHITECTURE-EVIDENCE.md, which the
// evidence page links for generated-code observations), so navigation cannot rot into a dead link
// when a page or document is renamed. External problem links and anchors are not the index's to check.
public sealed partial class LinkIntegrityTests
{
    private static readonly Regex Link = new(@"\]\((?<target>[^)\s]+)\)", RegexOptions.Compiled);

    private static readonly Lazy<IReadOnlyList<GeneratedPage>> Pages =
        new(() => [.. ConceptPages.Render(), .. ProblemPages.Render(), .. StudyPages.Render()]);

    [Fact]
    public void EveryGeneratedPage_LinksTheRepositoryDocumentationMap()
    {
        var pages = Pages.Value;

        Assert.NotEmpty(pages);
        Assert.All(pages, page => Assert.Contains("[DOCUMENTS.md](", page.Content, StringComparison.Ordinal));
    }

    [Fact]
    public void EveryRelativeLink_ResolvesToAGeneratedPage()
    {
        var pages = Pages.Value;
        var root = TestRepository.Root();
        var paths = pages.Select(page => Normalize(page.RelativePath)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var findings = new List<string>();

        foreach (var page in pages)
        {
            var directory = Path.GetDirectoryName(page.RelativePath) ?? string.Empty;

            foreach (Match match in Link.Matches(page.Content))
            {
                var target = match.Groups["target"].Value.TrimEnd('/');

                if (target.Contains("://", StringComparison.Ordinal) || target.StartsWith('#'))
                {
                    continue;
                }

                var withoutAnchor = target.Split('#')[0];

                if (withoutAnchor.Length == 0)
                {
                    continue;
                }

                var resolved = Resolve(root, directory, withoutAnchor);

                if (!paths.Contains(resolved) && !RepositoryDocumentExists(root, resolved))
                {
                    findings.Add($"{page.RelativePath} links {target}, which is not a generated page or repository document.");
                }
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    private static string Resolve(string root, string directory, string target) =>
        Normalize(Path.GetRelativePath(root, Path.GetFullPath(Path.Combine(root, directory, target))));

    private static bool RepositoryDocumentExists(string root, string resolved) =>
        !resolved.StartsWith("..", StringComparison.Ordinal)
        && resolved.EndsWith(".md", StringComparison.OrdinalIgnoreCase)
        && File.Exists(Path.Combine(root, resolved));

    private static string Normalize(string path) => path.Replace('\\', '/');
}
