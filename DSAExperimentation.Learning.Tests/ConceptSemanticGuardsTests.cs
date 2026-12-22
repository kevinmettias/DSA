using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// Semantic guard for the major DSA concepts: authored prose must retain the defining mechanisms
// (including the binary-tree refinement/product-fold facts), and concept-to-concept relationships
// must keep their declared mathematical kind rather than being flattened into refinement.
public sealed class ConceptSemanticGuardsTests
{
    [Fact]
    public void MajorConceptDocuments_RetainTheirDefiningMechanisms()
    {
        var conceptsFolder = Path.Combine(TestRepository.Root(), "DSAExperimentation.Learning", "Concepts");
        var anchors = new Dictionary<Type, string[]>
        {
            [typeof(CandidateDominance)] = ["dominate", "MonotonicDeque", "ParetoFrontier"],
            [typeof(SuffixTextIndex)] = ["SuffixArray", "SuffixTree", "SuffixAutomaton"],
            [typeof(PrefixDifference)] = ["inverse", "PrefixSums", "range"],
            [typeof(MemoizedRecurrence)] = ["Memoizer", "DenseMemoizer", "Tabulation"],
            [typeof(RangeAggregation)] = ["monoid", "FenwickTree", "SegmentTree"],
            [typeof(MonotoneBoundarySearch)] = ["monotone", "predicate", "BinarySearch"],
            [typeof(TreeFold)] = ["unique ancestry", "TreeFold"],
            [typeof(DagFold)] = ["acyclic", "DagFold"],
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
        };
        var findings = new List<string>();

        foreach (var (concept, expected) in anchors)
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
}
