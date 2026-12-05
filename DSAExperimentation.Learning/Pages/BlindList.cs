using System.Text;

using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Pages;

// A blind practice list (ARCHITECTURE 21.7, P1.6): the problems of a family's concepts, deduplicated
// by title slug, in a fixed-seed order, each written as one line carrying only LeetCode's title and
// its URL. The key beside it lists the same problems in the same order with the concept, the
// variation and the family each takes. The order is a fact across processes: it is the ascending
// FNV-1a 64-bit hash of "<seed>:<titleSlug>" over UTF-8 bytes, ties by slug ordinal, never
// HashCode or string.GetHashCode, which are seeded per process.
internal sealed record BlindList(IReadOnlyList<BlindEntry> Entries)
{
    internal const string Seed = "dsa-study";

    private const string NoProblemsMessage = "No problems are recorded for this family yet.";

    private const ulong FnvOffsetBasis = 14695981039346656037;

    private const ulong FnvPrime = 1099511628211;

    internal static BlindList Of(IReadOnlyList<FamilyDefinition> definitions)
    {
        var problems = new Dictionary<string, ProblemApplication>(StringComparer.Ordinal);
        var applications = new Dictionary<string, List<BlindApplication>>(StringComparer.Ordinal);

        foreach (var definition in definitions)
        {
            foreach (var conceptType in definition.StudyOrder)
            {
                Collect(definition, conceptType, problems, applications);
            }
        }

        return new BlindList(Ordered(problems, applications));
    }

    private static void Collect(
        FamilyDefinition definition,
        Type conceptType,
        Dictionary<string, ProblemApplication> problems,
        Dictionary<string, List<BlindApplication>> applications)
    {
        var concept = ConceptSet.InstanceOf(conceptType);
        var familyPath = Path.GetFileName(StudyPages.PathPagePath(definition.Family));

        foreach (var variation in ConceptApplications.Of(conceptType))
        {
            foreach (var problem in variation.Problems)
            {
                problems[problem.TitleSlug] = problem;
                Add(applications, problem.TitleSlug, new BlindApplication(
                    definition.Title,
                    familyPath,
                    conceptType,
                    concept.Title,
                    variation.Variation.Title));
            }
        }
    }

    private static IReadOnlyList<BlindEntry> Ordered(
        Dictionary<string, ProblemApplication> problems,
        Dictionary<string, List<BlindApplication>> applications) =>
        [.. problems.Keys
            .OrderBy(HashOf)
            .ThenBy(slug => slug, StringComparer.Ordinal)
            .Select(slug => new BlindEntry(
                problems[slug].Title,
                slug,
                UrlOf(slug),
                applications[slug]))];

    private static string UrlOf(string titleSlug) => LeetCodeCatalog.Question(titleSlug).Url.AbsoluteUri;

    internal static ulong HashOf(string titleSlug) => Fnv1a64($"{Seed}:{titleSlug}");

    private static ulong Fnv1a64(string text)
    {
        var hash = FnvOffsetBasis;

        foreach (var octet in Encoding.UTF8.GetBytes(text))
        {
            hash ^= octet;
            hash *= FnvPrime;
        }

        return hash;
    }

    internal string Render(string refreshCommand)
    {
        var text = new StringBuilder();

        text.Append("# Blind practice").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, refreshCommand);

        if (Entries.Count == 0)
        {
            text.Append(NoProblemsMessage).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        }

        foreach (var entry in Entries)
        {
            AppendLink(text, entry);
            text.Append(LearningConstants.LineFeed);
        }

        return text.ToString();
    }

    internal string RenderKey(string refreshCommand)
    {
        var text = new StringBuilder();

        text.Append("# Blind practice key").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, refreshCommand);

        if (Entries.Count == 0)
        {
            text.Append(NoProblemsMessage).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        }

        foreach (var entry in Entries)
        {
            AppendLink(text, entry);

            if (entry.Applications.Count > 0)
            {
                var applicationsText = string.Join("; ", entry.Applications.Select(ApplicationText));
                text.Append(" — ").Append(applicationsText);
            }

            // The key is the guided artefact, so it reaches the generated problem page; the blind list
            // beside it must not, or the labels it hides would be one link away.
            text.Append(" · [study page](").Append(ProblemPages.LinkFromConcepts(entry.TitleSlug)).Append(')');
            text.Append(LearningConstants.LineFeed);
        }

        return text.ToString();
    }

    // The key is the guided artefact, so the family and the concept it names link their pages; the
    // blind list beside it carries no applications at all.
    private static string ApplicationText(BlindApplication application) =>
        $"[{application.Family}]({application.FamilyPath})"
        + $" / [{application.Concept}]({ConceptPages.LinkFromGenerated(application.ConceptType)})"
        + $" / {application.Variation}";

    private static void Add(
        Dictionary<string, List<BlindApplication>> applications,
        string titleSlug,
        BlindApplication application)
    {
        if (!applications.TryGetValue(titleSlug, out var list))
        {
            list = [];
            applications[titleSlug] = list;
        }

        if (!list.Contains(application))
        {
            list.Add(application);
        }
    }

    private static void AppendLink(StringBuilder text, BlindEntry entry) =>
        text.Append("- [").Append(entry.Title).Append("](").Append(entry.Url).Append(')');
}

// One problem in a blind list: LeetCode's title and URL, the slug that fixes its order, and every way
// it applies a concept in the list's scope, which only the key writes.
internal sealed record BlindEntry(
    string Title,
    string TitleSlug,
    string Url,
    IReadOnlyList<BlindApplication> Applications);

// One (family, concept, variation) a problem takes in the list's scope, named by title.
internal sealed record BlindApplication(
    string Family,
    string FamilyPath,
    Type ConceptType,
    string Concept,
    string Variation);
