using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// Semantic guard for the major DSA concepts: authored prose must retain the defining mechanisms
// (including the binary-tree refinement/product-fold facts), and concept-to-concept relationships
// must keep their declared mathematical kind rather than being flattened into refinement.
public sealed class ConceptSemanticGuardsTests
{
    private static readonly Dictionary<Type, string[]> ConceptAnchors = new()
    {
        [typeof(CandidateDominance)] = ["dominate", "MonotonicDeque", "ParetoFrontier"],
        [typeof(SuffixTextIndex)] = ["SuffixArray", "SuffixTree", "SuffixAutomaton"],
        [typeof(PrefixDifference)] = ["inverse", "PrefixSums", "range"],
        [typeof(MemoizedRecurrence)] = ["Memoizer", "DenseMemoizer", "Tabulation"],
        [typeof(RangeAggregation)] = ["monoid", "FenwickTree", "SegmentTree"],
        [typeof(MonotoneBoundarySearch)] = ["monotone", "predicate", "BinarySearch"],
        [typeof(TreeFold)] = ["unique ancestry", "TreeFold"],
        [typeof(DagFold)] = ["acyclic", "DagFold"],
        [typeof(MaintainedFold)] = ["RecomputedFold", "stale", "children come before parents"],
        [typeof(GraphFold)] = ["graph", "cycle"],
        [typeof(BacktrackingSearch)] = ["undo", "partial assignment"],
        [typeof(ExactCoverSearch)] = ["exact cover", "AlgorithmX"],
        [typeof(PriorityQueue)] = ["priority", "heap"],
        [typeof(BinaryHeap)] = ["heap"],
        [typeof(FrontierExploration)] = ["frontier", "visited"],
        [typeof(PartitionMaintenance)] = ["partition", "DisjointSet"],
        [typeof(ReachabilityComponents)] = ["connected component"],
        [typeof(MutualReachabilityComponents)] = ["strongly connected"],
        [typeof(PrefixKeyIndex)] = ["trie", "prefix"],
        [typeof(SlidingWindowMaintenance)] = ["window", "SlidingWindowSearch"],
        [typeof(OrderedSet)] = ["ordered", "IOrderedSet"],
        [typeof(AdversarialSearch)] = ["Negamax", "minimax"],
        [typeof(RetrogradeAnalysis)] = ["retrograde", "draw"],
        [typeof(ImpartialGameValue)] = ["Grundy", "nimber"],
        [typeof(ShortestPathRelaxation)] = ["Dijkstra", "relax"],
        [typeof(LowerBoundSearch)] = ["lower bound", "sorted"],
        [typeof(AnswerSearch)] = ["integer range", "predicate"],
        [typeof(BoundedOptimization)] = ["branch-and-bound", "bound"],
        [typeof(AlgebraicLaw)] = ["associat", "identity"],
        [typeof(ConstraintRule)] = ["constraint"],
        [typeof(BinaryTreeFold)] = ["mathematical refinement", "BestPathAnywhere", "pure product fold"],
        [typeof(BisectionSearch)] = ["sorted sequence", "midpoint", "O(log n)"],
        [typeof(BoundedIntegerArithmetic)] = ["divisibility", "digit", "sieve"],
        [typeof(CharacterSequenceScanning)] = ["character sequence", "cursor", "delimiter"],
        [typeof(ComparisonSorting)] = ["sorted", "comparison", "O(n log n)"],
        [typeof(GeometricComputation)] = ["distance", "cross-product", "coordinates"],
        [typeof(GridTraversal)] = ["two-dimensional grid", "row", "column"],
        [typeof(HashBackedLookup)] = ["hash set", "frequency map", "key"],
        [typeof(LinearSequenceScan)] = ["finite sequence", "running state", "scan"],
        [typeof(LinkedListTraversal)] =
            ["linked nodes", "cursors", "links", "rooted functional graph", "unary", "sequence identity", "ITrySuccessor"],
        [typeof(PairCancellation)] = ["cancel", "balance", "candidate"],
        [typeof(PrefixAccumulation)] = ["prefix totals", "balances", "prefix states"],
        [typeof(RandomizedSampling)] = ["uniform", "rejection sampling", "equal probability"],
        [typeof(SortedGreedySelection)] = ["sort candidates", "greedy", "exchange argument"],
        [typeof(SortedTwoPointer)] = ["left and right cursors", "sorted sequence", "pointer"],
        [typeof(StackCollisionResolution)] = ["stack", "collision", "surviving"],
        [typeof(StateMachineSimulation)] = ["state", "transition", "simulation"],
        [typeof(StatefulDataStructure)] = ["backing store", "operations", "state"],
        [typeof(SuffixExtremumGreedy)] = ["suffix", "extremum", "greedy"],
        [typeof(TreePathTraversal)] = ["root-to-node", "binary tree", "path"],
        [typeof(TwoLargestBoundGain)] = ["two largest", "blocking", "gain"],
    };

    [Fact]
    public void MajorConceptDocuments_RetainTheirDefiningMechanisms()
    {
        var conceptsFolder = Path.Combine(TestRepository.Root(), "DSAExperimentation.Learning", "Concepts");
        var findings = new List<string>();

        foreach (var (concept, expected) in ConceptAnchors)
        {
            var path = ConceptDocuments.PathOf(concept, conceptsFolder);
            if (!File.Exists(path))
            {
                findings.Add($"{concept.Name} has no concept document.");
                continue;
            }

            var text = File.ReadAllText(path);
            foreach (var anchor in expected.Where(anchor => !text.Contains(anchor, StringComparison.OrdinalIgnoreCase)))
            {
                findings.Add($"{concept.Name} no longer states `{anchor}`.");
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void EveryConceptDocument_StatesNonEmptyPreconditionsAndInvariants()
    {
        var conceptsFolder = Path.Combine(TestRepository.Root(), "DSAExperimentation.Learning", "Concepts");
        var findings = new List<string>();

        foreach (var concept in ConceptSet.TypesIn(typeof(Concept).Assembly))
        {
            var document = File.ReadAllText(ConceptDocuments.PathOf(concept, conceptsFolder));

            foreach (var title in new[] { "Preconditions", "Invariants" })
            {
                if (string.IsNullOrWhiteSpace(ConceptSections.BodyUnder(document, title)))
                {
                    findings.Add($"{concept.Name} has no authored {title} section.");
                }
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void EveryConcept_HasSemanticAnchors()
    {
        var unguarded = ConceptSet.TypesIn(typeof(Concept).Assembly)
            .Where(concept => !ConceptAnchors.ContainsKey(concept))
            .Select(concept => concept.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

        Assert.True(unguarded.Count == 0, $"Concepts without semantic anchors: {string.Join(", ", unguarded)}.");
    }

    [Fact]
    public void ConceptRelationships_PreserveTheirDeclaredMathematicalKinds()
    {
        var expected = new (Type From, Type To, RelationshipKind Kind)[]
        {
            (typeof(DagFold), typeof(GraphFold), RelationshipKind.Refines),
            (typeof(TreeFold), typeof(DagFold), RelationshipKind.Refines),
            (typeof(BinaryTreeFold), typeof(TreeFold), RelationshipKind.Refines),
            (typeof(SuffixTextIndex), typeof(PrefixKeyIndex), RelationshipKind.Refines),
            (typeof(PrefixDifference), typeof(RangeAggregation), RelationshipKind.Refines),
            (typeof(ExactCoverSearch), typeof(BacktrackingSearch), RelationshipKind.Refines),
            (typeof(LowerBoundSearch), typeof(MonotoneBoundarySearch), RelationshipKind.Refines),
            (typeof(AnswerSearch), typeof(MonotoneBoundarySearch), RelationshipKind.Refines),
            (typeof(RetrogradeAnalysis), typeof(AdversarialSearch), RelationshipKind.Refines),
            (typeof(ImpartialGameValue), typeof(AdversarialSearch), RelationshipKind.Refines),
            (typeof(ReachabilityComponents), typeof(PartitionMaintenance), RelationshipKind.Refines),
            (typeof(MutualReachabilityComponents), typeof(PartitionMaintenance), RelationshipKind.Refines),
            (typeof(ShortestPathRelaxation), typeof(FrontierExploration), RelationshipKind.Refines),
            (typeof(BinaryHeap), typeof(PriorityQueue), RelationshipKind.Represents),
            (typeof(MemoizedRecurrence), typeof(DagFold), RelationshipKind.Represents),
            (typeof(AdversarialSearch), typeof(MemoizedRecurrence), RelationshipKind.Composes),
            (typeof(RangeAggregation), typeof(TreeFold), RelationshipKind.Composes),
            (typeof(MaintainedFold), typeof(RangeAggregation), RelationshipKind.Composes),
            (typeof(MaintainedFold), typeof(DagFold), RelationshipKind.AlternativeTo),
            (typeof(MemoizedRecurrence), typeof(ShortestPathRelaxation), RelationshipKind.AlternativeTo),
            (typeof(MemoizedRecurrence), typeof(BoundedOptimization), RelationshipKind.AlternativeTo),
            (typeof(OrderedSet), typeof(LowerBoundSearch), RelationshipKind.ReducesTo),
        };
        var findings = new List<string>();

        foreach (var (from, to, kind) in expected)
        {
            if (!CuratedRelationships.All.Any(relationship =>
                relationship.From.Kind == RelationshipEndKind.Concept
                && relationship.To.Kind == RelationshipEndKind.Concept
                && relationship.From.Type == from
                && relationship.To.Type == to
                && relationship.Kind == kind))
            {
                findings.Add($"{from.Name} to {to.Name} must be recorded as {kind}.");
            }

            if (kind != RelationshipKind.Refines
                && CuratedRelationships.All.Any(relationship =>
                    relationship.From.Kind == RelationshipEndKind.Concept
                    && relationship.To.Kind == RelationshipEndKind.Concept
                    && relationship.From.Type == from
                    && relationship.To.Type == to
                    && relationship.Kind == RelationshipKind.Refines))
            {
                findings.Add($"{from.Name} to {to.Name} must not be flattened into Refines.");
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void MemoizedRecurrence_DistinguishesRepresentationFromCodeComposition()
    {
        var memoizerPath = Path.Combine(
            TestRepository.Root(),
            "DSAExperimentation",
            "Recursion",
            "Recurrences",
            "Memoizer.cs");
        var memoizerSource = File.ReadAllText(memoizerPath);
        var conceptPath = Path.Combine(
            TestRepository.Root(),
            "DSAExperimentation.Learning",
            "Concepts",
            "MemoizedRecurrence.md");
        var conceptText = File.ReadAllText(conceptPath);

        Assert.Contains("FoldRecurrence states any fold as a recurrence", memoizerSource, StringComparison.Ordinal);
        Assert.Contains("a recurrence may look at one result before it knows which state to ask for next", memoizerSource, StringComparison.Ordinal);
        Assert.DoesNotContain("DagFold.Fold", memoizerSource, StringComparison.Ordinal);
        Assert.Contains("not implementation composition", conceptText, StringComparison.Ordinal);
        Assert.Contains("`RecurrenceFold`", conceptText, StringComparison.Ordinal);
        Assert.Contains("Demand-driven recurrences", conceptText, StringComparison.Ordinal);

        Assert.Contains(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.Represents
                && relationship.From.Type == typeof(MemoizedRecurrence)
                && relationship.To.Type == typeof(DagFold));
        Assert.DoesNotContain(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.Composes
                && relationship.From.Type == typeof(MemoizedRecurrence)
                && relationship.To.Type == typeof(DagFold));
        Assert.DoesNotContain(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.Composes
                && relationship.From.Type == typeof(DagFold)
                && relationship.To.Type == typeof(MemoizedRecurrence));
    }
}
