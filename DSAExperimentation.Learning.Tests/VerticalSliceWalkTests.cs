using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The two phase-1 slices walked end to end (ARCHITECTURE 21.4, 21.7, P1.7): one test follows each
// strategy's derived reach and curated reduction to its concept, and the concept back to every slice
// problem under the variation it takes; follows the fold tiers' specialization records to their
// evidence and to the problems they serve; and holds every blind list to its key. It reads the built
// index, the built pages and the built study views, so a break anywhere in the chain from the code to
// the page fails here even where each part's own test passes.
public sealed partial class VerticalSliceWalkTests
{
    private const string MonotonePredicateSearchIdentity = "DSAExperimentation.Algorithms.Sequences.Searching.MonotonePredicateSearch";

    private const string TreeMetricsIdentity = "DSAExperimentation.Algorithms.Graphs.Dags.Trees.Metrics.TreeMetrics";

    private const string TreeFoldIdentity = "DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding.TreeFold";

    private const string KokoSolutionName = "KokoEatingBananasSolution";

    private const string KokoStrategyName = "MinEatingSpeedByPredicateSearch";

    private const string MaxDepthSolutionName = "MaximumDepthOfBinaryTreeSolution";

    private const string MaxDepthStrategyName = "MaxDepthByTreeMetrics";

    private const string LinkPrefix = "- [";

    private const string UrlSeparator = "](";

    private const string MarkdownExtension = ".md";

    private const string KeySuffix = "-key";

    private const string LearningProject = "DSAExperimentation.Learning";

    private const string ConceptsFolder = "Concepts";

    private static readonly IReadOnlyDictionary<string, string> SlugsBySolutionName =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["SearchInsertPositionSolution"] = "search-insert-position",
            ["FindFirstAndLastPositionOfElementInSortedArraySolution"] = "find-first-and-last-position-of-element-in-sorted-array",
            ["SqrtXSolution"] = "sqrtx",
            ["FirstBadVersionSolution"] = "first-bad-version",
            ["KokoEatingBananasSolution"] = "koko-eating-bananas",
            ["CapacityToShipPackagesWithinDDaysSolution"] = "capacity-to-ship-packages-within-d-days",
            ["SplitArrayLargestSumSolution"] = "split-array-largest-sum",
            ["MaximumDepthOfBinaryTreeSolution"] = "maximum-depth-of-binary-tree",
            ["BalancedBinaryTreeSolution"] = "balanced-binary-tree",
            ["MinimumDepthOfBinaryTreeSolution"] = "minimum-depth-of-binary-tree",
            ["BinaryTreeMaximumPathSumSolution"] = "binary-tree-maximum-path-sum",
            ["DiameterOfBinaryTreeSolution"] = "diameter-of-binary-tree",
        };

    // The monotone boundary search's seven slice problems, each under the variation it takes; the
    // page groups them exactly this way.
    private static readonly IReadOnlyList<(Variation Variation, IReadOnlyList<string> Slugs)> MonotoneGroups =
    [
        (MonotoneBoundarySearch.ComposedFeasibility, ["split-array-largest-sum"]),
        (
            MonotoneBoundarySearch.ComputedFeasibility,
            ["capacity-to-ship-packages-within-d-days", "koko-eating-bananas"]),
        (
            MonotoneBoundarySearch.ExplicitSortedSequence,
            ["find-first-and-last-position-of-element-in-sorted-array", "search-insert-position"]),
        (MonotoneBoundarySearch.ImplicitNumericRange, ["first-bad-version", "sqrtx"]),
    ];

    private static readonly IReadOnlyList<Type> FoldConceptTypes =
        [typeof(GraphFold), typeof(DagFold), typeof(TreeFold), typeof(BinaryTreeFold)];

    private static readonly IReadOnlyList<string> FoldProblemNames =
    [
        MaxDepthSolutionName,
        "BalancedBinaryTreeSolution",
        "MinimumDepthOfBinaryTreeSolution",
        "BinaryTreeMaximumPathSumSolution",
        "DiameterOfBinaryTreeSolution",
    ];

    private static readonly Lazy<IReadOnlyList<IndexRow>> IndexRows = new(GeneratedIndex.Rows);

    // Whether a blind entry is on the list, which carries only its title and URL, or on the key, which
    // may append what the problem applies.
    private enum BlindEntryKind
    {
        List,
        Key,
    }

    [Fact]
    public void TheTwoSlices_WalkFromTheCodeToThePagesAndBack()
    {
        var walkedProblems = WalkMonotoneBoundarySearch() + WalkFoldProblems();

        AssertMaxDepthReachesTheFolds();
        AssertMaxDepthReducesToTheTreeFold();
        AssertFoldSpecializations();
        WalkEveryBlindListAndItsKey();

        // The two slices cover the twelve slice problems, and the walk reached every one of them.
        Assert.Equal(SliceProblems.All.Count, walkedProblems);
    }

    // LC 875's computed-feasibility strategy reaches MonotonePredicateSearch by its IL and reduces to
    // the concept under the computed-feasibility variation; the concept's page carries the seven
    // problems under the variations they take.
    private static int WalkMonotoneBoundarySearch()
    {
        var koko = Problem(KokoSolutionName);
        var strategy = RelationshipEnd.Strategy(koko, KokoStrategyName);

        AssertDerivedUse(IndexRows.Value, strategy, MonotonePredicateSearchIdentity);

        var reduction = CuratedRelationships.All.Single(relationship =>
            relationship.Kind == RelationshipKind.ReducesTo
            && relationship.From.Identity == strategy.Identity
            && relationship.To.Type == typeof(MonotoneBoundarySearch));

        Assert.Equal(MonotoneBoundarySearch.ComputedFeasibility, reduction.Variation);

        var applications = PageOf(typeof(MonotoneBoundarySearch)).Applications;

        Assert.Equal(MonotoneGroups.Count, applications.Count);

        foreach (var (variation, slugs) in MonotoneGroups)
        {
            var group = applications.Single(group => group.Variation == variation);

            Assert.Equal(slugs, [.. group.Problems.Select(problem => problem.TitleSlug).OrderBy(slug => slug, StringComparer.Ordinal)]);
        }

        return MonotoneGroups.Sum(group => group.Slugs.Count);
    }

    // LC 104's tree-metrics strategy reaches TreeMetrics and TreeFold by its IL.
    private static void AssertMaxDepthReachesTheFolds()
    {
        var strategy = RelationshipEnd.Strategy(Problem(MaxDepthSolutionName), MaxDepthStrategyName);

        AssertDerivedUse(IndexRows.Value, strategy, TreeMetricsIdentity);
        AssertDerivedUse(IndexRows.Value, strategy, TreeFoldIdentity);
    }

    // It reduces to the tree fold under the height-measure variation.
    private static void AssertMaxDepthReducesToTheTreeFold()
    {
        var strategy = RelationshipEnd.Strategy(Problem(MaxDepthSolutionName), MaxDepthStrategyName);
        var reduction = CuratedRelationships.All.Single(relationship =>
            relationship.Kind == RelationshipKind.ReducesTo
            && relationship.From.Identity == strategy.Identity
            && relationship.To.Type == typeof(TreeFold));

        Assert.Equal(TreeFold.HeightMeasure, reduction.Variation);
    }

    // The fold tiers' two specialization records, each named with its benchmark evidence on the page
    // of the concept it specializes.
    private static void AssertFoldSpecializations()
    {
        AssertSpecialization(typeof(GraphFold), typeof(DagFold), typeof(FoldTierBenchmarks));
        AssertSpecialization(typeof(DagFold), typeof(TreeFold), typeof(SkewedFoldTierBenchmarks));
    }

    // Every fold problem appears under its variation on the page of the tier it reduces to.
    private static int WalkFoldProblems()
    {
        foreach (var problemName in FoldProblemNames)
        {
            WalkFoldProblem(Problem(problemName));
        }

        return FoldProblemNames.Count;
    }

    private static void WalkFoldProblem(Type problem)
    {
        var slug = SlugOf(problem);
        var reductions = CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.ReducesTo
                && relationship.From.Type == problem
                && FoldConceptTypes.Contains(relationship.To.Type))
            .ToList();

        Assert.NotEmpty(reductions);

        foreach (var reduction in reductions)
        {
            var group = PageOf(reduction.To.Type).Applications.Single(group => group.Variation == reduction.Variation);

            Assert.Contains(group.Problems, applied => applied.TitleSlug == slug);
        }
    }

    // Every blind list writes the same problems in the same order as its key, and only their titles
    // and URLs.
    private static void WalkEveryBlindListAndItsKey()
    {
        var lists = StudyPageSet.BlindPages().ToList();

        Assert.NotEmpty(lists);

        foreach (var list in lists)
        {
            var listLinks = LinksOf(Committed(list.RelativePath), BlindEntryKind.List);
            var keyLinks = LinksOf(Committed(KeyPathOf(list.RelativePath)), BlindEntryKind.Key);

            Assert.Equal(keyLinks, listLinks);
        }

        Assert.NotEmpty(LinksOf(Committed(StudyPages.AllBlindPagePath), BlindEntryKind.List));
    }

    private static void AssertDerivedUse(IReadOnlyList<IndexRow> rows, RelationshipEnd strategy, string libraryIdentity) =>
        Assert.True(
            rows.Any(row => row.From == strategy.Identity
                && row.Kind == RelationshipKind.Uses
                && row.To == libraryIdentity
                && row.Evidence == EvidenceClass.Derived),
            $"{strategy.Identity} has no derived uses row naming {libraryIdentity}.");

    private static void AssertSpecialization(Type from, Type to, Type evidence)
    {
        var record = ConceptSet.SpecializationRecordsOf(from).Single(candidate =>
            candidate.From.Type == from && candidate.To.Type == to);

        Assert.Equal(evidence, record.Evidence);

        var heading = ConceptDocuments.SpecializationHeading(ConceptSet.InstanceOf(from), ConceptSet.InstanceOf(to));
        var view = PageOf(to).Specializations.Single(candidate => candidate.Record == record);

        Assert.Equal(heading, view.Heading);
    }

    // A blind page's entries, each its title and URL; a list's line carries nothing after the link.
    private static IReadOnlyList<(string Title, string Url)> LinksOf(string content, BlindEntryKind kind)
    {
        var links = new List<(string Title, string Url)>();

        foreach (var line in content.Split('\n'))
        {
            if (!line.StartsWith(LinkPrefix, StringComparison.Ordinal))
            {
                continue;
            }

            var titleEnd = line.IndexOf(UrlSeparator, StringComparison.Ordinal);
            Assert.True(titleEnd > LinkPrefix.Length, $"A blind entry names no link: {line}");

            var urlEnd = line.IndexOf(')', titleEnd);
            Assert.True(urlEnd > titleEnd, $"A blind entry names no URL: {line}");

            if (kind == BlindEntryKind.List)
            {
                Assert.Equal(string.Empty, line[(urlEnd + 1)..]);
            }

            links.Add((line[LinkPrefix.Length..titleEnd], line[(titleEnd + UrlSeparator.Length)..urlEnd]));
        }

        return links;
    }

    // A concept page's model, built the way the page generator builds it: the model, not the text the
    // renderer writes from it (the loop's P1.7 decision).
    private static ConceptPage PageOf(Type conceptType) =>
        ConceptPageBuilder.Build(
            conceptType,
            Path.Combine(TestRepository.FolderOf(LearningProject), ConceptsFolder),
            IndexRows.Value,
            BaselineMeasurements.Read(GeneratedIndex.BaselinePathIn(TestRepository.Root())));

    // A committed generated page's text, with its line feeds normalized.
    private static string Committed(string relativePath) =>
        File.ReadAllText(Path.Combine(TestRepository.Root(), relativePath))
            .Replace("\r\n", "\n", StringComparison.Ordinal);

    private static Type Problem(string simpleName) => SliceProblems.All.Single(type => type.Name == simpleName);

    private static string SlugOf(Type problem) => SlugsBySolutionName[problem.Name];

    private static string KeyPathOf(string listPath) =>
        listPath[..^MarkdownExtension.Length] + KeySuffix + MarkdownExtension;
}
