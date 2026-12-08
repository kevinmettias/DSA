using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The ordered set (ARCHITECTURE 21.4; program S, S16): a set of distinct values under a total order kept
// through insertions and deletions, answering membership and its least and greatest members by comparison
// along one root-to-leaf path of a search tree. It is the boundary-maintenance family's dynamic sorted
// domain; its contracts are IOrderedSet and its refinements, and its general implementations the search
// trees (BinarySearchTree, AvlTree, Treap, LeftLeaningRedBlackTree, OrderStatisticTreap).
internal sealed record OrderedSet : Concept
{
    public override string Title => "Ordered set";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.BoundaryMaintenance];

    // Each node carries its subtree's size, so the k-th smallest and a value's rank are found along one path.
    public static Variation OrderStatistics { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Order statistics",
        Change = "each node carries its subtree's size, so the k-th smallest value and a value's rank are found along one path",
    };

    // The least and greatest held are read while any member may be inserted or removed.
    public static Variation RollingExtremes { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Rolling extremes",
        Change = "the least and greatest members are read while any member, not only an extreme, may be inserted or removed",
    };

    // The static record (program S, S16): once the set stops changing it can be laid out as a sorted array and
    // searched by bisection, which drops the tree's nodes, links and rebalancing. The closest-nodes experiment
    // is the evidence: it flattens a search tree to its sorted order once and bisects it per query, against a
    // rescan per query; a per-query tree descent is the arm it lacks, which waits for the measurement round.
    public static SpecializationRecord ToLowerBoundSearch { get; } = new(
        RelationshipEnd.Concept(typeof(OrderedSet)),
        RelationshipEnd.Concept(typeof(LowerBoundSearch)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(AvlTree<>)),
                RelationshipEnd.LibraryType(typeof(Treap<>)),
                RelationshipEnd.LibraryType(typeof(LeftLeaningRedBlackTree<>)),
            ],
            [RelationshipEnd.LibraryType(typeof(BinarySearch))]),
        typeof(ClosestNodesQueriesInABinarySearchTreeBenchmarks));
}
