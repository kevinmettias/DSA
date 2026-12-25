using System.Text.RegularExpressions;

using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

namespace DSAExperimentation.Learning.Tests;

// P1.7: phase 1's two slices are its proof, and each item before this one proves only its own
// statement. This walk follows a slice in both directions over the model the `index` and `pages`
// commands build and the pages they write: a strategy's derived use, its curated reduction, the
// variation it takes, the concept page that lists it, the specialization record that names its
// implementation and the blind list that hides it are six statements about one fact, and a break
// anywhere in that chain fails this one test. A fact the model states is read from the model; only a
// page fact the model has no field for (a list's title-and-URL-only body, its order against its key)
// is read from the written page. It also holds the checks VerticalSliceWalkTests made before the
// two walks were consolidated (O9): the named strategies' derived reach and single reduction, the
// specialization headings, the curation-to-page direction for the fold problems, the blind lists'
// titles, and the twelve-problem count.
public sealed partial class SliceWalkTests
{
    private static readonly Regex PageEntry = new(
        @"^- \[(?<title>.+)\]\((?<url>https://leetcode\.com/problems/(?<slug>[^/]+)/)\)$",
        RegexOptions.CultureInvariant);

    private static readonly Regex EntryLink = new(
        @"^- \[(?<title>.+)\]\((?<url>https://leetcode\.com/problems/(?<slug>[^/]+)/)\)",
        RegexOptions.CultureInvariant);

    // One computation per test process of each source: the index walks every strategy's IL and judges
    // every catalog case, and the concept page reads it, so the walk holds one of each.
    private static readonly Lazy<IReadOnlyList<IndexRow>> Index = new(GeneratedIndex.Rows);

    private static readonly Lazy<IReadOnlyDictionary<Type, ConceptPage>> Pages = new(BuildConceptPages);

    private const string KokoSolutionName = "KokoEatingBananasSolution";

    private const string KokoStrategyName = "MinEatingSpeedByPredicateSearch";

    private const string MaxDepthSolutionName = "MaximumDepthOfBinaryTreeSolution";

    private const string MaxDepthStrategyName = "MaxDepthByTreeMetrics";

    private const int MonotoneVariationGroups = 6;

    private static IReadOnlyList<string> MonotoneSlugs { get; } =
    [
        "capacity-to-ship-packages-within-d-days",
        "find-first-and-last-position-of-element-in-sorted-array",
        "first-bad-version",
        "koko-eating-bananas",
        "search-insert-position",
        "split-array-largest-sum",
        "sqrtx",
    ];

    private static IReadOnlyList<string> SlidingWindowSlugs { get; } =
    [
        "find-all-anagrams-in-a-string",
        "fruit-into-baskets",
        "longest-repeating-character-replacement",
        "longest-substring-without-repeating-characters",
        "minimum-window-substring",
        "permutation-in-string",
        "subarray-product-less-than-k",
    ];

    private static IReadOnlyList<string> FoldSlugs { get; } =
    [
        "balanced-binary-tree",
        "binary-tree-maximum-path-sum",
        "diameter-of-binary-tree",
        "maximum-depth-of-binary-tree",
        "minimum-depth-of-binary-tree",
    ];

    [Fact]
    public void TheTwoSlices_AgreeEndToEnd()
    {
        AssertMonotoneBoundarySlice();
        AssertFoldSlice();
        AssertEveryBlindListMatchesItsKey();

        // The two slices cover the twelve slice problems, and the walk reached every one of them.
        Assert.Equal(SliceProblems.All.Count, MonotoneSlugs.Count + FoldSlugs.Count);
    }

    // The monotone boundary slice: the computed-feasibility strategies whose IL reaches the library's
    // search reduce to the concept through that variation, LC 875's is listed on the concept's page
    // under it, and the page runs back to all seven slice problems under the variation each takes.
    private static void AssertMonotoneBoundarySlice()
    {
        var concept = typeof(MonotoneBoundarySearch);
        var reaching = ReachingReductions(concept, MonotoneBoundarySearch.ComputedFeasibility, typeof(MonotonePredicateSearch));

        Assert.NotEmpty(reaching);
        Assert.All(reaching, reduction => Assert.Equal(EvidenceClass.Declared, reduction.Evidence));

        var kokoStrategy = RelationshipEnd.Strategy(Problem(KokoSolutionName), KokoStrategyName);

        AssertDerivedUse(kokoStrategy, typeof(MonotonePredicateSearch));
        Assert.Equal(MonotoneBoundarySearch.ComputedFeasibility, SingleReduction(kokoStrategy, concept).Variation);
        Assert.Equal(MonotoneVariationGroups, Pages.Value[concept].Applications.Count);

        var koko = Pages.Value[concept].Applications
            .Single(group => group.Variation == MonotoneBoundarySearch.ComputedFeasibility)
            .Problems.Single(problem => problem.TitleSlug == "koko-eating-bananas");

        Assert.Contains(
            koko.Strategies,
            strategy => reaching.Any(reduction => reduction.From.Member == strategy.Name));

        Assert.Equal(
            LinesOf(
                ("search-insert-position", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("find-first-and-last-position-of-element-in-sorted-array", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("find-minimum-time-to-finish-all-jobs", MonotoneBoundarySearch.ComputedFeasibility),
                ("sqrtx", MonotoneBoundarySearch.ImplicitNumericRange),
                ("first-bad-version", MonotoneBoundarySearch.ImplicitNumericRange),
                ("koko-eating-bananas", MonotoneBoundarySearch.ComputedFeasibility),
                ("capacity-to-ship-packages-within-d-days", MonotoneBoundarySearch.ComputedFeasibility),
                ("split-array-largest-sum", MonotoneBoundarySearch.ComposedFeasibility),
                ("minimize-the-maximum-of-two-arrays", MonotoneBoundarySearch.ComputedFeasibility),
                ("nth-magical-number", MonotoneBoundarySearch.ComputedFeasibility),
                ("ugly-number-iii", MonotoneBoundarySearch.ComputedFeasibility),
                ("search-a-2d-matrix", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("search-in-rotated-sorted-array", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("search-in-rotated-sorted-array-ii", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("peak-index-in-a-mountain-array", MonotoneBoundarySearch.UnimodalSlope),
                ("kth-smallest-amount-with-single-denomination-combination", MonotoneBoundarySearch.ComputedFeasibility),
                ("longest-common-prefix", MonotoneBoundarySearch.ComputedFeasibility),
                ("maximize-the-minimum-powered-city", MonotoneBoundarySearch.ComputedFeasibility),
                ("maximum-number-of-tasks-you-can-assign", MonotoneBoundarySearch.ComputedFeasibility),
                ("median-of-two-sorted-arrays", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("minimum-size-subarray-sum", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("online-election", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("random-pick-with-weight", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("search-suggestions-system", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("snapshot-array", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("time-based-key-value-store", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("two-sum-ii-input-array-is-sorted", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("random-point-in-non-overlapping-rectangles", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("queries-on-number-of-points-inside-a-circle", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("number-of-flowers-in-full-bloom", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("minimum-absolute-sum-difference", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("range-frequency-queries", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("longest-increasing-subsequence", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("smallest-unique-subarray", MonotoneBoundarySearch.ComputedFeasibility),
                ("longest-common-subpath", MonotoneBoundarySearch.ComputedFeasibility),
                ("shortest-subarray-to-be-removed-to-make-array-sorted", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("maximum-total-beauty-of-the-gardens", MonotoneBoundarySearch.ComputedFeasibility),
                ("online-majority-element-in-subarray", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("maximum-partition-factor", MonotoneBoundarySearch.ComputedFeasibility),
                ("last-day-where-you-can-still-cross", MonotoneBoundarySearch.ComputedFeasibility),
                ("minimize-the-maximum-edge-weight-of-graph", MonotoneBoundarySearch.ComputedFeasibility),
                ("find-the-longest-valid-obstacle-course-at-each-position", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("count-number-of-rectangles-containing-each-point", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("maximize-spanning-tree-stability-with-upgrades", MonotoneBoundarySearch.ComputedFeasibility),
                ("russian-doll-envelopes", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("find-minimum-in-rotated-sorted-array", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("find-minimum-in-rotated-sorted-array-ii", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("guess-number-higher-or-lower", MonotoneBoundarySearch.ImplicitNumericRange),
                ("search-a-2d-matrix-ii", MonotoneBoundarySearch.MonotoneMatrixStaircase),
                ("find-positive-integer-solution-for-a-given-equation", MonotoneBoundarySearch.MonotoneMatrixStaircase),
                ("house-robber-iv", MonotoneBoundarySearch.ComputedFeasibility),
                ("divide-two-integers", MonotoneBoundarySearch.ImplicitNumericRange),
                ("count-elements-with-at-least-k-greater-values", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("find-in-mountain-array", MonotoneBoundarySearch.UnimodalSlope),
                ("how-many-numbers-are-smaller-than-the-current-number", MonotoneBoundarySearch.ExplicitSortedSequence),
                ("maximize-the-distance-between-points-on-a-square", MonotoneBoundarySearch.ComputedFeasibility)),
            ApplicationLinesOf(concept));

        AssertPageApplicationsAgreeWithTheCuration(concept);
    }

    // The folds slice: LC 104's height strategies reach TreeMetrics and TreeFold, reduce to the tree
    // fold through the height variation, and are listed there; the record beside the concept names
    // the implementation the reach names with its evidence; the refinement chain carries the
    // DAG-fold-to-tree-fold and graph-fold-to-DAG-fold records; and the fold concepts run back to
    // the five slice problems under their variations.
    private static void AssertFoldSlice()
    {
        var treeFold = typeof(DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding.TreeFold);
        var reaching = ReachingReductions(typeof(TreeFold), TreeFold.HeightMeasure, typeof(TreeMetrics));
        var maxDepthStrategy = RelationshipEnd.Strategy(Problem(MaxDepthSolutionName), MaxDepthStrategyName);

        AssertDerivedUse(maxDepthStrategy, typeof(TreeMetrics));
        AssertDerivedUse(maxDepthStrategy, treeFold);
        Assert.Equal(TreeFold.HeightMeasure, SingleReduction(maxDepthStrategy, typeof(TreeFold)).Variation);

        Assert.NotEmpty(reaching);
        Assert.All(
            reaching,
            reduction => Assert.True(
                HasReachTo(reduction.From.Identity, treeFold),
                $"{reduction.From.Identity} reduces to the tree fold through the height variation without reaching TreeFold."));

        var maxDepth = Pages.Value[typeof(TreeFold)].Applications
            .Single(group => group.Variation == TreeFold.HeightMeasure)
            .Problems.Single(problem => problem.TitleSlug == "maximum-depth-of-binary-tree");

        Assert.Contains(maxDepth.Strategies, strategy => reaching.Any(reduction => reduction.From.Member == strategy.Name));

        var treeFoldPage = Pages.Value[typeof(TreeFold)];
        var dagToTree = treeFoldPage.Specializations.Select(view => view.Record)
            .Single(record => record.From.Type == typeof(DagFold) && record.To.Type == typeof(TreeFold));

        Assert.Equal(typeof(SkewedFoldTierBenchmarks), dagToTree.Evidence);
        AssertSpecializationHeading(typeof(DagFold), typeof(TreeFold), dagToTree);
        Assert.Contains(dagToTree.ToImplementations, end => end.Identity == TypeIdentity.Of(treeFold));
        Assert.Contains(
            treeFoldPage.Implementations,
            entry => entry.Identity == TypeIdentity.Of(treeFold) && entry.ReachingStrategies > 0);

        Assert.Contains(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.Refines
                && relationship.From.Type == typeof(TreeFold)
                && relationship.To.Type == typeof(DagFold));
        Assert.Contains(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.Refines
                && relationship.From.Type == typeof(DagFold)
                && relationship.To.Type == typeof(GraphFold));

        var graphToDag = Pages.Value[typeof(DagFold)].Specializations.Select(view => view.Record)
            .Single(record => record.From.Type == typeof(GraphFold) && record.To.Type == typeof(DagFold));

        Assert.Equal(typeof(FoldTierBenchmarks), graphToDag.Evidence);
        AssertSpecializationHeading(typeof(GraphFold), typeof(DagFold), graphToDag);
        Assert.Contains(
            graphToDag.ToImplementations,
            end => end.Identity == TypeIdentity.Of(typeof(DSAExperimentation.Relations.Graphs.Acyclic.Folding.DagFold)));

        Assert.Contains(
            Index.Value,
            row => row.Kind == RelationshipKind.BenchmarkedAgainst
                && row.From.StartsWith($"{TypeIdentity.Of(typeof(SkewedFoldTierBenchmarks))}.", StringComparison.Ordinal));
        Assert.Contains(
            Index.Value,
            row => row.Kind == RelationshipKind.BenchmarkedAgainst
                && row.From.StartsWith($"{TypeIdentity.Of(typeof(FoldTierBenchmarks))}.", StringComparison.Ordinal));

        Assert.Equal(
            LinesOf(
                ("count-ways-to-build-rooms-in-an-ant-colony", TreeFold.SubtreeOrderingCount),
                ("maximum-depth-of-binary-tree", TreeFold.HeightMeasure),
                ("minimum-depth-of-binary-tree", TreeFold.LevelOrderFirstLeaf),
                ("diameter-of-binary-tree", TreeFold.DiameterMeasure),
                ("number-of-ways-to-reorder-array-to-get-same-bst", TreeFold.SubtreeOrderingCount),
                ("longest-path-with-different-adjacent-characters", TreeFold.LabelFilteredDiameter),
                ("maximum-good-subtree-score", TreeFold.DigitDisjointSubtreeScore),
                ("minimum-edge-toggles-on-a-tree", TreeFold.BottomUpParityToggles),
                ("kth-smallest-path-xor-sum", TreeFold.RootPathXorProjection),
                ("cycle-length-queries-in-a-tree", TreeFold.HeapParentIndexWalk),
                ("smallest-missing-genetic-value-in-each-subtree", TreeFold.SubtreeMissingValue),
                ("number-of-ways-to-reconstruct-a-tree", TreeFold.AncestorRelationValidation),
                ("kth-ancestor-of-a-tree-node", TreeFold.BinaryLiftingAncestor),
                ("find-the-k-th-character-in-string-game-ii", TreeFold.ImplicitDoublingTrace),
                ("k-th-symbol-in-grammar", TreeFold.ImplicitDoublingTrace),
                ("find-kth-bit-in-nth-binary-string", TreeFold.ImplicitMirrorBisection),
                ("find-the-k-th-character-in-string-game-i", TreeFold.ImplicitDoublingTrace),
                ("special-binary-string", TreeFold.BalancedStringSubtreeRewrite),
                ("score-of-parentheses", TreeFold.BalancedScopeFold),
                ("decode-string", TreeFold.NestedScopeExpansion),
                ("parsing-a-boolean-expression", TreeFold.ExpressionScopeFold),
                ("basic-calculator", TreeFold.ExpressionScopeFold),
                ("evaluate-reverse-polish-notation", TreeFold.PostfixStackFold),
                ("parse-lisp-expression", TreeFold.LexicalScopeFold),
                ("reverse-substrings-between-each-pair-of-parentheses", TreeFold.NestedScopeReversal),
                ("logical-or-of-two-binary-grids-represented-as-quad-trees", TreeFold.QuadrantRecursion),
                ("fill-a-special-grid", TreeFold.QuadrantRecursion),
                ("basic-calculator-iv", TreeFold.ExpressionScopeFold),
                ("valid-parentheses", TreeFold.NestedScopeValidation)),
            ApplicationLinesOf(typeof(TreeFold)));
        Assert.Equal(
            LinesOf(
                ("maximum-depth-of-binary-tree", BinaryTreeFold.HeightMeasure),
                ("balanced-binary-tree", BinaryTreeFold.BalancedVerdict),
                ("minimum-depth-of-binary-tree", BinaryTreeFold.ShortestLeaf),
                ("binary-tree-maximum-path-sum", BinaryTreeFold.BentPathExtremum),
                ("diameter-of-binary-tree", BinaryTreeFold.DiameterMeasure),
                ("house-robber-iii", BinaryTreeFold.IncludeExcludeOptimum),
                ("smallest-subtree-with-all-the-deepest-nodes", BinaryTreeFold.DeepestLeavesSubtree),
                ("maximum-sum-bst-in-binary-tree", BinaryTreeFold.BstSubtreeExtremum),
                ("same-tree", BinaryTreeFold.StructuralEquality),
                ("subtree-of-another-tree", BinaryTreeFold.StructuralEquality),
                ("flatten-binary-tree-to-linked-list", BinaryTreeFold.ShapeRewrite),
                ("invert-binary-tree", BinaryTreeFold.ShapeRewrite),
                ("lowest-common-ancestor-of-a-binary-tree", BinaryTreeFold.BranchingAncestor),
                ("count-good-nodes-in-binary-tree", BinaryTreeFold.RootPathSummary),
                ("linked-list-in-binary-tree", BinaryTreeFold.RootPathSummary),
                ("path-sum-iii", BinaryTreeFold.RootPathSummary),
                ("kth-smallest-element-in-a-bst", BinaryTreeFold.BstOrderBounds),
                ("lowest-common-ancestor-of-a-binary-search-tree", BinaryTreeFold.BstOrderBounds),
                ("range-sum-of-bst", BinaryTreeFold.BstOrderBounds),
                ("search-in-a-binary-search-tree", BinaryTreeFold.BstOrderBounds),
                ("validate-binary-search-tree", BinaryTreeFold.BstOrderBounds),
                ("binary-tree-level-order-traversal", BinaryTreeFold.LevelProjection),
                ("binary-tree-level-order-traversal-ii", BinaryTreeFold.LevelProjection),
                ("binary-tree-right-side-view", BinaryTreeFold.LevelProjection),
                ("populating-next-right-pointers-in-each-node", BinaryTreeFold.LevelProjection),
                ("populating-next-right-pointers-in-each-node-ii", BinaryTreeFold.LevelProjection),
                ("all-elements-in-two-binary-search-trees", BinaryTreeFold.InOrderProjection),
                ("binary-search-tree-iterator", BinaryTreeFold.InOrderProjection),
                ("convert-bst-to-greater-tree", BinaryTreeFold.InOrderProjection),
                ("find-mode-in-binary-search-tree", BinaryTreeFold.InOrderProjection),
                ("minimum-absolute-difference-in-bst", BinaryTreeFold.InOrderProjection),
                ("recover-binary-search-tree", BinaryTreeFold.InOrderProjection),
                ("delete-node-in-a-bst", BinaryTreeFold.BstOrderedRewrite),
                ("increasing-order-search-tree", BinaryTreeFold.BstOrderedRewrite),
                ("insert-into-a-binary-search-tree", BinaryTreeFold.BstOrderedRewrite),
                ("trim-a-binary-search-tree", BinaryTreeFold.BstOrderedRewrite),
                ("find-elements-in-a-contaminated-binary-tree", BinaryTreeFold.TopDownDerivation),
                ("balance-a-binary-search-tree", BinaryTreeFold.TraversalReconstruction),
                ("construct-binary-search-tree-from-preorder-traversal", BinaryTreeFold.TraversalReconstruction),
                ("construct-binary-tree-from-inorder-and-postorder-traversal", BinaryTreeFold.TraversalReconstruction),
                ("construct-binary-tree-from-preorder-and-inorder-traversal", BinaryTreeFold.TraversalReconstruction),
                ("construct-binary-tree-from-preorder-and-postorder-traversal", BinaryTreeFold.TraversalReconstruction),
                ("convert-sorted-array-to-binary-search-tree", BinaryTreeFold.TraversalReconstruction),
                ("convert-sorted-list-to-binary-search-tree", BinaryTreeFold.TraversalReconstruction),
                ("serialize-and-deserialize-binary-tree", BinaryTreeFold.SerializationRoundTrip),
                ("serialize-and-deserialize-bst", BinaryTreeFold.SerializationRoundTrip),
                ("two-sum-iv-input-is-a-bst", BinaryTreeFold.ComplementLookup),
                ("merge-bsts-to-create-single-bst", BinaryTreeFold.LeafMergeUnion)),
            ApplicationLinesOf(typeof(BinaryTreeFold)));
        Assert.Empty(Pages.Value[typeof(DagFold)].Applications);
        Assert.Empty(Pages.Value[typeof(GraphFold)].Applications);

        var foldSlugs = new[] { typeof(GraphFold), typeof(DagFold), typeof(TreeFold), typeof(BinaryTreeFold) }
            .SelectMany(concept => Pages.Value[concept].Applications.SelectMany(group => group.Problems))
            .Select(problem => problem.TitleSlug)
            .Where(FoldSlugs.Contains)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.Equal(FoldSlugs, foldSlugs);

        AssertPageApplicationsAgreeWithTheCuration(typeof(TreeFold));
        AssertPageApplicationsAgreeWithTheCuration(typeof(BinaryTreeFold));
        AssertFoldCurationReachesThePages();
    }

    // The other direction of the fold slice: every curated reduction of a fold slice problem to a fold
    // concept appears on that concept's page under its variation.
    private static void AssertFoldCurationReachesThePages()
    {
        var foldConcepts = new[] { typeof(GraphFold), typeof(DagFold), typeof(TreeFold), typeof(BinaryTreeFold) };
        var foldProblems = SliceProblems.All.Where(problem => FoldSlugs.Contains(SlugOfProblem(problem), StringComparer.Ordinal)).ToList();

        Assert.Equal(FoldSlugs.Count, foldProblems.Count);

        foreach (var problem in foldProblems)
        {
            var reductions = CuratedRelationships.All
                .Where(relationship => relationship.Kind == RelationshipKind.ReducesTo
                    && relationship.From.Type == problem
                    && foldConcepts.Contains(relationship.To.Type))
                .ToList();

            Assert.NotEmpty(reductions);

            foreach (var reduction in reductions)
            {
                var group = Pages.Value[reduction.To.Type!].Applications.Single(candidate => candidate.Variation == reduction.Variation);

                Assert.Contains(group.Problems, applied => applied.TitleSlug == SlugOfProblem(problem));
            }
        }
    }

    // Every blind list and its key (ARCHITECTURE 21.7): the list's problems are the key's, in the
    // same order, and the list carries only LeetCode's title and URL while nothing labels it. The
    // family lists, read from the written pages, are exactly the slice problems each family covers,
    // and the all list is their union.
    private static void AssertEveryBlindListMatchesItsKey()
    {
        var pairs = FamilySet.All()
            .Select(definition => (List: StudyPages.BlindPagePath(definition.Family), Key: StudyPages.BlindKeyPath(definition.Family)))
            .Append((List: StudyPages.AllBlindPagePath, Key: StudyPages.AllBlindKeyPath))
            .ToList();

        foreach (var (listPath, keyPath) in pairs)
        {
            var listed = EntryLines(ContentOf(listPath));
            var keyed = EntryLines(ContentOf(keyPath));

            Assert.Equal(listed.Select(SlugOf).ToList(), keyed.Select(SlugOf).ToList());
            Assert.Equal(listed.Select(TitleOf).ToList(), keyed.Select(TitleOf).ToList());
            Assert.All(listed, line => Assert.True(PageEntry.IsMatch(line), $"{listPath}: '{line}' is more than a title and a URL."));
            Assert.All(keyed, line => Assert.True(EntryLink.IsMatch(line), $"{keyPath}: '{line}' is not a problem link."));
        }

        Assert.All(
            StudyPageSet.BlindPages(),
            page => Assert.Contains(pairs, pair => pair.List == page.RelativePath));
        Assert.NotEmpty(EntryLines(ContentOf(StudyPages.AllBlindPagePath)));

        var curatedFoldSlugs = FoldSlugs
            .Append("house-robber-iii")
            .Append("count-ways-to-build-rooms-in-an-ant-colony")
            .Append("number-of-ways-to-reorder-array-to-get-same-bst")
            .Append("longest-path-with-different-adjacent-characters")
            .Append("maximum-good-subtree-score")
            .Append("minimum-edge-toggles-on-a-tree")
            .Append("smallest-subtree-with-all-the-deepest-nodes")
            .Append("maximum-sum-bst-in-binary-tree")
            .Append("same-tree")
            .Append("subtree-of-another-tree")
            .Append("invert-binary-tree")
            .Append("flatten-binary-tree-to-linked-list")
            .Append("lowest-common-ancestor-of-a-binary-tree")
            .Append("count-good-nodes-in-binary-tree")
            .Append("path-sum-iii")
            .Append("validate-binary-search-tree")
            .Append("kth-smallest-element-in-a-bst")
            .Append("lowest-common-ancestor-of-a-binary-search-tree")
            .Append("binary-tree-level-order-traversal")
            .Append("binary-tree-right-side-view")
            .Append("binary-tree-level-order-traversal-ii")
            .Append("minimum-absolute-difference-in-bst")
            .Append("range-sum-of-bst")
            .Append("search-in-a-binary-search-tree")
            .Append("insert-into-a-binary-search-tree")
            .Append("trim-a-binary-search-tree")
            .Append("convert-bst-to-greater-tree")
            .Append("all-elements-in-two-binary-search-trees")
            .Append("find-mode-in-binary-search-tree")
            .Append("find-elements-in-a-contaminated-binary-tree")
            .Append("convert-sorted-array-to-binary-search-tree")
            .Append("construct-binary-tree-from-preorder-and-inorder-traversal")
            .Append("populating-next-right-pointers-in-each-node")
            .Append("populating-next-right-pointers-in-each-node-ii")
            .Append("serialize-and-deserialize-binary-tree")
            .Append("serialize-and-deserialize-bst")
            .Append("delete-node-in-a-bst")
            .Append("recover-binary-search-tree")
            .Append("construct-binary-tree-from-inorder-and-postorder-traversal")
            .Append("construct-binary-tree-from-preorder-and-postorder-traversal")
            .Append("construct-binary-search-tree-from-preorder-traversal")
            .Append("balance-a-binary-search-tree")
            .Append("convert-sorted-list-to-binary-search-tree")
            .Append("binary-search-tree-iterator")
            .Append("increasing-order-search-tree")
            .Append("linked-list-in-binary-tree")
            .Append("two-sum-iv-input-is-a-bst")
            .Append("kth-smallest-path-xor-sum")
            .Append("cycle-length-queries-in-a-tree")
            .Append("smallest-missing-genetic-value-in-each-subtree")
            .Append("number-of-ways-to-reconstruct-a-tree")
            .Append("kth-ancestor-of-a-tree-node")
            .Append("merge-bsts-to-create-single-bst")
            .Append("find-the-k-th-character-in-string-game-ii")
            .Append("k-th-symbol-in-grammar")
            .Append("find-kth-bit-in-nth-binary-string")
            .Append("find-the-k-th-character-in-string-game-i")
            .Append("special-binary-string")
            .Append("score-of-parentheses")
            .Append("decode-string")
            .Append("parsing-a-boolean-expression")
            .Append("basic-calculator")
            .Append("evaluate-reverse-polish-notation")
            .Append("parse-lisp-expression")
            .Append("reverse-substrings-between-each-pair-of-parentheses")
            .Append("logical-or-of-two-binary-grids-represented-as-quad-trees")
            .Append("fill-a-special-grid")
            .Append("basic-calculator-iv")
            .Append("valid-parentheses")
            .Order(StringComparer.Ordinal)
            .ToList();
        var curatedSlugs = CuratedProblems.All
            .Select(SlugOfProblem)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.Equal(
            MonotoneSlugs.Concat(SlidingWindowSlugs)
                .Append("finding-mk-average")
                .Append("find-minimum-time-to-finish-all-jobs")
                .Append("minimize-the-maximum-of-two-arrays")
                .Append("nth-magical-number")
                .Append("peak-index-in-a-mountain-array")
                .Append("search-a-2d-matrix")
                .Append("search-in-rotated-sorted-array")
                .Append("search-in-rotated-sorted-array-ii")
                .Append("ugly-number-iii")
                .Append("best-time-to-buy-and-sell-stock-using-strategy")
                .Append("find-consecutive-integers-from-a-data-stream")
                .Append("minimum-absolute-difference-between-elements-with-constraint")
                .Append("kth-smallest-amount-with-single-denomination-combination")
                .Append("longest-common-prefix")
                .Append("maximize-the-minimum-powered-city")
                .Append("maximum-number-of-tasks-you-can-assign")
                .Append("median-of-two-sorted-arrays")
                .Append("minimum-size-subarray-sum")
                .Append("online-election")
                .Append("random-pick-with-weight")
                .Append("search-suggestions-system")
                .Append("snapshot-array")
                .Append("time-based-key-value-store")
                .Append("two-sum-ii-input-array-is-sorted")
                .Append("random-point-in-non-overlapping-rectangles")
                .Append("queries-on-number-of-points-inside-a-circle")
                .Append("number-of-flowers-in-full-bloom")
                .Append("minimum-absolute-sum-difference")
                .Append("range-frequency-queries")
                .Append("longest-increasing-subsequence")
                .Append("smallest-unique-subarray")
                .Append("longest-common-subpath")
                .Append("shortest-subarray-to-be-removed-to-make-array-sorted")
                .Append("maximum-total-beauty-of-the-gardens")
                .Append("online-majority-element-in-subarray")
                .Append("find-servers-that-handled-most-number-of-requests")
                .Append("closest-nodes-queries-in-a-binary-search-tree")
                .Append("count-integers-in-intervals")
                .Append("data-stream-as-disjoint-intervals")
                .Append("design-movie-rental-system")
                .Append("design-skiplist")
                .Append("implement-router")
                .Append("insert-interval")
                .Append("max-sum-of-rectangle-no-larger-than-k")
                .Append("merge-intervals")
                .Append("my-calendar-i")
                .Append("my-calendar-ii")
                .Append("range-module")
                .Append("contains-duplicate-iii")
                .Append("maximum-subarray-xor-with-bounded-range")
                .Append("number-of-people-aware-of-a-secret")
                .Append("minimum-number-of-k-consecutive-bit-flips")
                .Append("minimum-operations-to-make-binary-array-elements-equal-to-one-i")
                .Append("count-non-decreasing-subarrays-after-k-operations")
                .Append("maximum-number-of-visible-points")
                .Append("check-if-a-string-contains-all-binary-codes-of-size-k")
                .Append("repeated-dna-sequences")
                .Append("find-substring-with-given-hash-value")
                .Append("count-subarrays-with-cost-less-than-or-equal-to-k")
                .Append("number-of-recent-calls")
                .Append("longest-consecutive-sequence")
                .Append("minimum-operations-to-equalize-subarrays")
                .Append("shortest-distance-after-road-addition-queries-ii")
                .Append("maximum-partition-factor")
                .Append("lru-cache")
                .Append("lfu-cache")
                .Append("exam-room")
                .Append("all-oone-data-structure")
                .Append("last-day-where-you-can-still-cross")
                .Append("minimum-number-of-operations-to-make-all-array-elements-equal-to-1")
                .Append("minimize-the-maximum-edge-weight-of-graph")
                .Append("permutations-iv")
                .Append("find-the-longest-valid-obstacle-course-at-each-position")
                .Append("count-number-of-rectangles-containing-each-point")
                .Append("maximize-spanning-tree-stability-with-upgrades")
                .Append("closest-room")
                .Append("count-subarrays-with-even-odd-ratio-i")
                .Append("count-subarrays-with-majority-element-i")
                .Append("hand-of-straights")
                .Append("russian-doll-envelopes")
                .Append("find-minimum-in-rotated-sorted-array")
                .Append("find-minimum-in-rotated-sorted-array-ii")
                .Append("guess-number-higher-or-lower")
                .Append("queue-reconstruction-by-height")
                .Append("search-a-2d-matrix-ii")
                .Append("find-positive-integer-solution-for-a-given-equation")
                .Append("house-robber-iv")
                .Append("divide-two-integers")
                .Append("count-elements-with-at-least-k-greater-values")
                .Append("find-in-mountain-array")
                .Append("how-many-numbers-are-smaller-than-the-current-number")
                .Append("maximize-the-distance-between-points-on-a-square")
                .Append("fruits-into-baskets-ii")
                .Append("longest-balanced-subarray-i")
                .Append("subarrays-distinct-element-sum-of-squares-i")
                .Append("maximize-subarray-gcd-score")
                .Append("contains-duplicate-ii")
                .Append("longest-uploaded-prefix")
                .Append("design-an-ordered-stream")
                .Append("partition-string")
                .Order(StringComparer.Ordinal)
                .ToList(),
            SlugsIn(StudyPages.BlindPagePath(ConceptFamily.BoundaryMaintenance)));
        Assert.Equal(curatedFoldSlugs, SlugsIn(StudyPages.BlindPagePath(ConceptFamily.RecursiveDecomposition)));
        Assert.Empty(SlugsIn(StudyPages.BlindPagePath(ConceptFamily.DependencyEvaluation)));
        Assert.Equal(curatedSlugs, SlugsIn(StudyPages.AllBlindPagePath));
    }

    // Each listed strategy is a curated reduction to the concept through the variation the page
    // groups it under, and the problem's strategy name resolves to the one slice solution declaring it.
    private static void AssertPageApplicationsAgreeWithTheCuration(Type concept)
    {
        foreach (var group in Pages.Value[concept].Applications)
        {
            foreach (var problem in group.Problems)
            {
                foreach (var strategy in problem.Strategies)
                {
                    var solution = CuratedProblems.All.Single(candidate =>
                        SlugOfProblem(candidate) == problem.TitleSlug);

                    Assert.Contains(strategy.Name, StrategySet.NamesIn(solution), StringComparer.Ordinal);
                    Assert.Contains(
                        CuratedRelationships.All,
                        relationship => relationship.Kind == RelationshipKind.ReducesTo
                            && relationship.From.Kind == RelationshipEndKind.Strategy
                            && relationship.From.Type == solution
                            && relationship.From.Member == strategy.Name
                            && relationship.To.Type == concept
                            && relationship.Variation == group.Variation);
                }
            }
        }
    }

    // The curated reductions to a concept through one variation whose strategy's own IL reaches the
    // named library type: the "from the strategy" end of a walk, read from the two model sources.
    private static IReadOnlyList<Relationship> ReachingReductions(Type concept, Variation variation, Type libraryType) =>
        [.. ReductionsTo(concept)
            .Where(reduction => reduction.Variation == variation && HasReachTo(reduction.From.Identity, libraryType))];

    private static bool HasReachTo(string strategyIdentity, Type libraryType) =>
        Index.Value.Any(row => row.Kind == RelationshipKind.Uses
            && row.From == strategyIdentity
            && row.To == TypeIdentity.Of(libraryType));

    private static IReadOnlyList<Relationship> ReductionsTo(Type concept) =>
        [.. CuratedRelationships.All.Where(relationship => relationship.Kind == RelationshipKind.ReducesTo
            && relationship.From.Kind == RelationshipEndKind.Strategy
            && relationship.To.Type == concept)];

    private static IReadOnlyList<string> ApplicationLinesOf(Type concept) =>
        [.. Pages.Value[concept].Applications
            .SelectMany(group => group.Problems.Select(problem => $"{problem.TitleSlug} / {group.Variation.Title}"))
            .Order(StringComparer.Ordinal)];

    private static IReadOnlyList<string> LinesOf(params (string Slug, Variation Variation)[] pairs) =>
        [.. pairs.Select(pair => $"{pair.Slug} / {pair.Variation.Title}").Order(StringComparer.Ordinal)];

    private static IReadOnlyDictionary<Type, ConceptPage> BuildConceptPages()
    {
        var conceptsDirectory = Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), "Concepts");
        var measurements = BaselineMeasurements.Read(GeneratedIndex.BaselinePathIn(TestRepository.Root()));

        return new[]
        {
            typeof(MonotoneBoundarySearch),
            typeof(GraphFold),
            typeof(DagFold),
            typeof(TreeFold),
            typeof(BinaryTreeFold),
        }.ToDictionary(concept => concept, concept => ConceptPageBuilder.Build(concept, conceptsDirectory, Index.Value, measurements));
    }

    private static IReadOnlyList<string> SlugsIn(string relativePath) =>
        [.. EntryLines(ContentOf(relativePath)).Select(SlugOf).Order(StringComparer.Ordinal)];

    private static string ContentOf(string relativePath) =>
        File.ReadAllText(Path.Combine(TestRepository.Root(), relativePath));

    private static IReadOnlyList<string> EntryLines(string content) =>
        [.. content.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Split('\n')
            .Where(line => line.StartsWith("- ", StringComparison.Ordinal))];

    private static Type Problem(string simpleName) => SliceProblems.All.Single(type => type.Name == simpleName);

    // A slice problem's LeetCode slug, read from the catalog question its solution names.
    private static string SlugOfProblem(Type problem) => ConceptApplications.SlugOf(problem);

    // A strategy's one curated reduction to a concept.
    private static Relationship SingleReduction(RelationshipEnd strategy, Type concept) =>
        CuratedRelationships.All.Single(relationship => relationship.Kind == RelationshipKind.ReducesTo
            && relationship.From.Identity == strategy.Identity
            && relationship.To.Type == concept);

    // The strategy's own IL reaches the library type: a uses row of Derived evidence.
    private static void AssertDerivedUse(RelationshipEnd strategy, Type libraryType) =>
        Assert.True(
            Index.Value.Any(row => row.From == strategy.Identity
                && row.Kind == RelationshipKind.Uses
                && row.To == TypeIdentity.Of(libraryType)
                && row.Evidence == EvidenceClass.Derived),
            $"{strategy.Identity} has no derived uses row naming {TypeIdentity.Of(libraryType)}.");

    // A specialization record is shown on its specialized concept's page under the heading the concept
    // documents give it.
    private static void AssertSpecializationHeading(Type from, Type to, SpecializationRecord record)
    {
        var heading = ConceptDocuments.SpecializationHeading(ConceptSet.InstanceOf(from), ConceptSet.InstanceOf(to));
        var view = Pages.Value[to].Specializations.Single(candidate => candidate.Record == record);

        Assert.Equal(heading, view.Heading);
    }

    private static string TitleOf(string line)
    {
        var match = EntryLink.Match(line);

        Assert.True(match.Success, $"'{line}' is not a problem link.");

        return match.Groups["title"].Value;
    }

    private static string SlugOf(string line)
    {
        var match = EntryLink.Match(line);

        Assert.True(match.Success, $"'{line}' is not a problem link.");

        return match.Groups["slug"].Value;
    }
}
