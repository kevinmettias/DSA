using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Harness;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Library;

namespace DSAExperimentation.Learning.Model;

// The problems that apply a concept, grouped by the variation each takes of it (ARCHITECTURE 21.4):
// read from the curated reductions, where a strategy's `reduces to` names the concept and its
// variation, so no problem is listed by hand and a variation with no reduction simply has no page
// section. Each strategy's roles (P1.3), verdict counts (P0.3), further required concepts (P1.3) and
// declared domain (P1.8) travel with it; the problem's title, slug and constraints are the catalog's.
// P1.6 reads this same model for its study views rather than deriving the grouping a second time.
internal static class ConceptApplications
{
    // The word a reader sees for a case the strategy's declared domain refuses (ARCHITECTURE 21.5's
    // not-applicable verdict), shared so the page's verdict column and its domain entry spell it once.
    internal const string NotApplicableWord = "not applicable";

    // ARCHITECTURE 21.4's verdict classes, in the order the page writes them, as the words a reader
    // sees; one table so the model and the renderer never spell a class two ways.
    private static readonly IReadOnlyDictionary<CatalogVerdictKind, string> VerdictWords =
        new Dictionary<CatalogVerdictKind, string>
        {
            [CatalogVerdictKind.Judged] = "judged",
            [CatalogVerdictKind.Differential] = "differential",
            [CatalogVerdictKind.ExecutionOnly] = "execution only",
            [CatalogVerdictKind.NotApplicable] = NotApplicableWord,
            [CatalogVerdictKind.Skipped] = "skipped",
            [CatalogVerdictKind.Failed] = "failed",
        };

    internal static IReadOnlyList<VariationApplications> Of(Type conceptType)
    {
        var reductions = ReductionsTo(conceptType);

        return
        [
            .. reductions
                .GroupBy(reduction => reduction.Taken)
                .OrderBy(group => group.Key.Title, StringComparer.Ordinal)
                .Select(group => new VariationApplications(group.Key, ProblemsOf(group))),
        ];
    }

    // The curated strategy reductions to this concept, each with the variation it names. Relationship
    // guarantees a strategy's reduction to a concept carries a variation, so the pattern here is what
    // makes the tuple's variation present rather than an assertion.
    private static IReadOnlyList<(Relationship Relationship, Variation Taken)> ReductionsTo(Type conceptType)
    {
        var reductions = new List<(Relationship Relationship, Variation Taken)>();

        foreach (var relationship in CuratedRelationships.All)
        {
            var isStrategyReduction = relationship.Kind == RelationshipKind.ReducesTo
                && relationship.To.Kind == RelationshipEndKind.Concept
                && relationship.To.Type == conceptType
                && relationship.From.Kind == RelationshipEndKind.Strategy;

            if (isStrategyReduction && relationship.Variation is { } variation)
            {
                reductions.Add((relationship, variation));
            }
        }

        return reductions;
    }

    private static IReadOnlyList<ProblemApplication> ProblemsOf(IGrouping<Variation, (Relationship Relationship, Variation Taken)> group) =>
        [.. group
            .GroupBy(reduction => reduction.Relationship.From.Type)
            .OrderBy(problem => TitleOf(problem.Key), StringComparer.Ordinal)
            .ThenBy(problem => SlugOf(problem.Key), StringComparer.Ordinal)
            .Select(problem => new ProblemApplication(
                TitleOf(problem.Key),
                SlugOf(problem.Key),
                ConstraintsOf(problem.Key),
                StrategiesOf(problem.Key, problem)))];

    private static string TitleOf(Type solution) => LeetCodeCatalog.Question(SlugOf(solution)).Title;

    private static IReadOnlyList<string> ConstraintsOf(Type solution) => LeetCodeCatalog.Question(SlugOf(solution)).Constraints;

    // The problem appears once; each strategy that reduces to the concept through this variation is
    // listed with the roles, verdicts, required concepts and declared domain the code states for it. A
    // strategy end's member is its method, and the strategy factory refuses an end without one.
    private static IReadOnlyList<StrategyApplication> StrategiesOf(
        Type solution,
        IEnumerable<(Relationship Relationship, Variation Taken)> reductions) =>
        [.. reductions
            .Select(reduction => reduction.Relationship.From.Member)
            .OfType<string>()
            .Distinct(StringComparer.Ordinal)
            .OrderBy(method => method, StringComparer.Ordinal)
            .Select(method => new StrategyApplication(
                method,
                StrategyMaking.Of(solution, method).Way,
                StrategySet.RolesOf(solution, method),
                VerdictCountsOf(solution, method),
                RequiredConceptsOf(solution, method),
                DomainIdentityOf(solution, method)))];

    // A problem's LeetCode slug, the identity every generated view names it by.
    internal static string SlugOf(Type solution) => CatalogColumns.QuestionOf(solution).TitleSlug;


    // One strategy of a problem as the pages see it, exposed so the problem index - which reads the
    // curated reductions from the other side - states the same roles, verdicts, required concepts and
    // declared domain instead of deriving them a second time.
    internal static StrategyApplication StrategyOf(Type solution, string method) =>
        new(
            method,
            StrategyMaking.Of(solution, method).Way,
            StrategySet.RolesOf(solution, method),
            VerdictCountsOf(solution, method),
            RequiredConceptsOf(solution, method),
            DomainIdentityOf(solution, method));


    private static IReadOnlyList<(string Kind, int Count)> VerdictCountsOf(Type solution, string method)
    {
        var counts = CatalogVerification.For(solution).CountsOf(method);

        return [.. Enum.GetValues<CatalogVerdictKind>().Select(kind => (VerdictWords[kind], counts.GetValueOrDefault(kind)))];
    }

    private static IReadOnlyList<string> RequiredConceptsOf(Type solution, string method) =>
        [.. CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.Requires
                && relationship.From.Kind == RelationshipEndKind.Strategy
                && relationship.From.Type == solution
                && relationship.From.Member == method
                && relationship.To.Kind == RelationshipEndKind.Concept)
            .Select(relationship => ConceptSet.InstanceOf(relationship.To.Type).Title)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(title => title, StringComparer.Ordinal)];

    // A restricted strategy's declared domain, named by its index identity as the page names every
    // other type; null when the strategy declares none and answers the problem's every input.
    private static string? DomainIdentityOf(Type solution, string method) =>
        StrategySet.DomainOf(solution, method) is { } domain ? TypeIdentity.Of(domain) : null;
}
