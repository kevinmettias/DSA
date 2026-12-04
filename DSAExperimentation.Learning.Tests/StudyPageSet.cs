using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// One computation of the study pages per test process: the freshness check and the rules over the
// paths and the blind lists read the same result, rather than each rendering the catalog again.
internal static class StudyPageSet
{
    private static readonly Lazy<IReadOnlyList<GeneratedPage>> Rendered = new(StudyPages.Render);

    internal static IReadOnlyList<GeneratedPage> Pages => Rendered.Value;

    internal static GeneratedPage At(string relativePath) =>
        Pages.Single(page => page.RelativePath == relativePath);

    internal static IEnumerable<GeneratedPage> BlindPages() =>
        Pages.Where(page => FileName(page).StartsWith("blind-", StringComparison.Ordinal)
            && !FileName(page).EndsWith("-key.md", StringComparison.Ordinal));

    internal static string FileName(GeneratedPage page) => Path.GetFileName(page.RelativePath);
}
