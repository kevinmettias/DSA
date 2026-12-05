using System.Text;

using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Pages;

// The `study` command's output (ARCHITECTURE 21.7, P1.6): for every family with a definition, a
// concept-first path and a blind list with its key, then the all-families blind list and its key, then
// the progress summary. Generation returns the pages as data so the freshness test compares them with
// the committed files without touching the tree, and writing them is the command's only side effect.
internal static class StudyPages
{
    internal const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- study";

    internal const string AllLabel = "all";

    private const string StudyFolder = "Study";

    private const string NoDirectoryMessage = "A generated study page's path under the repository root names no directory.";

    internal static string StudyDirectory =>
        Path.Combine(LearningConstants.LearningFolder, LearningConstants.GeneratedFolder, StudyFolder);

    internal static string ProgressPath => Path.Combine(StudyDirectory, ProgressPage.FileName);

    internal static string AllBlindPagePath => Path.Combine(StudyDirectory, $"blind-{AllLabel}.md");

    internal static string AllBlindKeyPath => Path.Combine(StudyDirectory, $"blind-{AllLabel}-key.md");

    internal static IReadOnlyList<GeneratedPage> Render()
    {
        var root = Repository.Root();
        var familiesDirectory = Path.Combine(root, LearningConstants.LearningFolder, FamilyDocuments.FolderName);
        var definitions = FamilySet.All().OrderBy(definition => definition.Family).ToList();
        var pages = new List<GeneratedPage>();

        foreach (var definition in definitions)
        {
            pages.Add(new GeneratedPage(PathPagePath(definition.Family), RenderPath(definition, familiesDirectory)));

            var familyList = BlindList.Of([definition]);
            pages.Add(new GeneratedPage(BlindPagePath(definition.Family), familyList.Render(RefreshCommand)));
            pages.Add(new GeneratedPage(BlindKeyPath(definition.Family), familyList.RenderKey(RefreshCommand)));
        }

        var allList = BlindList.Of(definitions);
        pages.Add(new GeneratedPage(AllBlindPagePath, allList.Render(RefreshCommand)));
        pages.Add(new GeneratedPage(AllBlindKeyPath, allList.RenderKey(RefreshCommand)));
        pages.Add(new GeneratedPage(ProgressPath, ProgressPage.Render(root, RefreshCommand)));

        return pages;
    }

    // A family's study path: its authored definition, then its concepts in StudyOrder, each with the
    // variations ConceptSet declares and the problems the page model already groups by variation.
    private static string RenderPath(FamilyDefinition definition, string familiesDirectory)
    {
        var text = new StringBuilder();

        text.Append("# Study path: ").Append(definition.Title).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, RefreshCommand);

        var document = FamilyDocuments.DocumentOf(definition, familiesDirectory);
        var normalized = document.Replace("\r\n", "\n", StringComparison.Ordinal);
        var definitionText = normalized.Trim();
        text.Append(definitionText).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        foreach (var conceptType in definition.StudyOrder)
        {
            AppendConcept(text, conceptType);
        }

        return text.ToString();
    }

    private static void AppendConcept(StringBuilder text, Type conceptType)
    {
        var concept = ConceptSet.InstanceOf(conceptType);
        var variations = ConceptSet.VariationsOf(conceptType);
        var applications = ConceptApplications.Of(conceptType);

        text.Append("## [").Append(concept.Title).Append("](").Append(ConceptPages.LinkFromGenerated(conceptType))
            .Append(')').Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        if (variations.Count == 0)
        {
            text.Append("- no variations declared").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
            return;
        }

        foreach (var variation in variations)
        {
            AppendVariation(text, variation, applications);
        }
    }

    private static void AppendVariation(
        StringBuilder text,
        Variation variation,
        IReadOnlyList<VariationApplications> applications)
    {
        text.Append("### ").Append(variation.Title).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        var problems = applications.FirstOrDefault(group => group.Variation == variation)?.Problems
            ?? (IReadOnlyList<ProblemApplication>)[];

        if (problems.Count == 0)
        {
            text.Append("- none").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
            return;
        }

        foreach (var problem in problems)
        {
            var url = UrlOf(problem.TitleSlug);
            text.Append("- [").Append(problem.Title).Append("](").Append(url).Append(')')
                .Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static string UrlOf(string titleSlug) => LeetCodeCatalog.Question(titleSlug).Url.AbsoluteUri;

    internal static string PathPagePath(ConceptFamily family) =>
        Path.Combine(StudyDirectory, $"path-{FamilyNames.KebabCase(family)}.md");

    internal static string BlindPagePath(ConceptFamily family) =>
        Path.Combine(StudyDirectory, $"blind-{FamilyNames.KebabCase(family)}.md");

    internal static string BlindKeyPath(ConceptFamily family) =>
        Path.Combine(StudyDirectory, $"blind-{FamilyNames.KebabCase(family)}-key.md");

    internal static void Write(string root, IReadOnlyList<GeneratedPage> pages)
    {
        var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        foreach (var page in pages)
        {
            var path = Path.Combine(root, page.RelativePath);
            var directory = Path.GetDirectoryName(path)
                ?? throw new InvalidOperationException(NoDirectoryMessage);

            Directory.CreateDirectory(directory);
            File.WriteAllText(path, page.Content, encoding);
        }
    }
}
