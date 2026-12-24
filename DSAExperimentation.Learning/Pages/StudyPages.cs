using System.Text;

using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Pages;

// The `study` command's output (ARCHITECTURE 21.7, P1.6): for every family with a definition, a
// concept-first path and a blind list with its key, then the all-families blind list and its key, then
// the progress summary and the study plan. Generation returns the pages as data so the freshness test compares them with
// the committed files without touching the tree, and writing them is the command's only side effect.
internal static class StudyPages
{
    internal const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- study";

    internal const string AllLabel = "all";

    private const string StudyFolder = "Study";

    private const string ReadmeFileName = "README.md";

    private const string NoDirectoryMessage = "A generated study page's path under the repository root names no directory.";

    internal static string StudyDirectory =>
        Path.Combine(LearningConstants.LearningFolder, LearningConstants.GeneratedFolder, StudyFolder);

    internal static string ProgressPath => Path.Combine(StudyDirectory, ProgressPage.FileName);

    internal static string ReadmePath => Path.Combine(StudyDirectory, ReadmeFileName);

    internal static string LadderPath => Path.Combine(StudyDirectory, "ladder.md");

    internal static string NextPath => Path.Combine(StudyDirectory, NextPage.FileName);

    internal static string CorpusPath => Path.Combine(StudyDirectory, CorpusPage.FileName);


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
        pages.Add(new GeneratedPage(NextPath, NextPage.Render(root, RefreshCommand)));
        pages.Add(new GeneratedPage(CorpusPath, CorpusPage.Render(RefreshCommand)));
        pages.Add(new GeneratedPage(LadderPath, RenderLadder()));
        pages.Add(new GeneratedPage(ReadmePath, RenderReadme(definitions)));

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

        AppendPractice(text, definition);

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
            text.Append("- [").Append(problem.Title).Append("](").Append(url).Append(") · [study page](")
                .Append(ProblemPages.LinkFromConcepts(problem.TitleSlug)).Append(')')
                .Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static string UrlOf(string titleSlug) => LeetCodeCatalog.Question(titleSlug).Url.AbsoluteUri;

    // The path's last section reaches the family's practice views: the blind list to attempt the
    // problems from their statements alone, and the key to compare what was taken with what each takes.
    private static void AppendPractice(StringBuilder text, FamilyDefinition definition)
    {
        text.Append("## Practice").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("Attempt the family's problems from their statements alone in [the blind list](")
            .Append(FileName(BlindPagePath(definition.Family))).Append("), then compare your answers with [the key](")
            .Append(FileName(BlindKeyPath(definition.Family)))
            .Append("), which names the family, concept and variation each problem takes.")
            .Append(LearningConstants.LineFeed);
    }


    // The study views' own index: the eight modes ARCHITECTURE 21.7 names, each pointed at the artifact
    // that serves it, and every family's path, blind list and key linked. Generated like the pages, so a
    // renamed page or family cannot leave a dead link here.
    private static string RenderReadme(IReadOnlyList<FamilyDefinition> definitions)
    {
        var text = new StringBuilder();

        text.Append("# Study views").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, RefreshCommand);
        text.Append("The study views support the eight modes ARCHITECTURE 21.7 names. Each line below points")
            .Append(LearningConstants.LineFeed);
        text.Append("at the generated artifact that serves it; the concept and problem indexes are one folder")
            .Append(LearningConstants.LineFeed);
        text.Append("up.").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        text.Append("## Modes").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        AppendMode(text, "Concept study", "a concept's twelve authored sections and generated facts: [the concept index](../README.md).");
        AppendMode(text, "Specialization study", "each record of what a concept specializes, whose prose is the specialized concept's document: [the specialization index](../Specializations/README.md).");
        AppendMode(text, "Comparative study", "a concept page's related concepts, the [concept graph](../Relationships/README.md) that states every edge between concepts, and a problem page's strategies with their roles: [the problem index](../Problems/README.md).");
        AppendMode(text, "Guided derivation", "a problem listed with its family, concept and variation: [the all-families key](blind-all-key.md).");
        AppendMode(text, "Blind problem solving", "the problems without their labels: [the all-families list](blind-all.md), and each family's list below.");
        AppendMode(text, "Standalone reconstruction, generalization exercise and transfer assessment", "recorded in the owner's practice log and summarized on [the progress page](progress.md).");
        text.Append(LearningConstants.LineFeed);

        text.Append("## Six-stage learning ladder").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("- [the ladder](ladder.md) maps the six stages from general structure to unseen-problem recognition onto the generated study artifacts.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        text.Append("## What next").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("- [the study plan](next.md) names the concept to study next, from what the practice log shows and what each concept needs, and the days to review the others.")
            .Append(LearningConstants.LineFeed);
        text.Append("- [the exercises over known invariants](corpus.md) ask for a value, the law behind it and the reason for one of its hypotheses, and grade the three apart.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        text.Append("## Families").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        foreach (var definition in definitions)
        {
            text.Append("- [").Append(definition.Title).Append("](").Append(FileName(PathPagePath(definition.Family)))
                .Append(") - [blind](").Append(FileName(BlindPagePath(definition.Family))).Append("), [key](")
                .Append(FileName(BlindKeyPath(definition.Family))).Append(')')
                .Append(LearningConstants.LineFeed);
        }

        return text.ToString();
    }

    private static void AppendMode(StringBuilder text, string mode, string artifact) =>
        text.Append("- ").Append(mode).Append(" - ").Append(artifact).Append(LearningConstants.LineFeed);

    // The six-stage learning interface: each stage points at the generated artifact that serves it,
    // from concept understanding and derivation through reconstruction and unseen-problem transfer.
    private static string RenderLadder()
    {
        var text = new StringBuilder();
        text.Append("# Learning ladder").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, RefreshCommand);
        text.Append("The six-stage interface moves from general structure to recognition on unseen problems.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        AppendMode(text, LadderRung.All[0].Label, "[the concept index](../README.md), each concept page and [the study paths](path-boundary-maintenance.md).");
        AppendMode(text, LadderRung.All[1].Label, "the concept's authored derivation and its [specializations](../Specializations/README.md).");
        AppendMode(text, LadderRung.All[2].Label, "each concept's variations and [the concept graph](../Relationships/README.md).");
        AppendMode(text, LadderRung.All[3].Label, "[the problem index](../Problems/README.md) and [the all-families key](blind-all-key.md).");
        AppendMode(text, LadderRung.All[4].Label, "the owner's practice log and [the progress page](progress.md) (standalone reconstruction and generalization).");
        AppendMode(text, LadderRung.All[5].Label, "[the all-families blind list](blind-all.md) and the transfer measure on [the progress page](progress.md).");
        return text.ToString();
    }

    // The family's path page as linked from the generated root (the concept README sits beside the
    // Study folder), so the README cannot spell a path the writer does not use.
    internal static string LinkFromGeneratedRoot(ConceptFamily family) =>
        $"{StudyFolder}/{FileName(PathPagePath(family))}";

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


    private static string FileName(string relativePath) => Path.GetFileName(relativePath);
}
