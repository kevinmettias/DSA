using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Recursion.Recurrences;

namespace DSAExperimentation.Learning.Concepts;

// The DAG fold (ARCHITECTURE 21.4): the graph fold once the topology's acyclicity is taken as trusted,
// so cycle detection and the visiting set leave and the memo that evaluates a shared descendant once
// stays. Its library implementation is DagFold; the guarantee it relies on is stated by IDagTopology.
internal sealed record DagFold : Concept
{
    public override string Title => "DAG fold";

    public override IReadOnlyList<ConceptFamily> Families =>
        [ConceptFamily.DependencyEvaluation, ConceptFamily.RecursiveDecomposition];

    // The second fold record (P1.4-W2): the DAG fold specializes to the tree fold once its topology
    // promises unique ancestry, so the memo leaves too. SkewedFoldTierBenchmarks measures the tiers on a
    // deep chain, where the memo's absence shows.
    public static SpecializationRecord ToTreeFold { get; } = new(
        RelationshipEnd.Concept(typeof(DagFold)),
        RelationshipEnd.Concept(typeof(TreeFold)),
        new SpecializationImplementations(
            [RelationshipEnd.LibraryType(typeof(DSAExperimentation.Relations.Graphs.Acyclic.Folding.DagFold))],
            [RelationshipEnd.LibraryType(typeof(DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding.TreeFold))]),
        typeof(SkewedFoldTierBenchmarks),
        SpecializationKind.Refinement);

    // The memoized-recurrence representation (ARCHITECTURE 21.4): mathematically a recurrence's
    // sub-state dependency graph is evaluated like a DAG's nodes, once per state, and the memoized
    // recurrence presents that dependency evaluation through its recurrence interpreter and cache.
    // Of the two the recurrence is the wider: it may choose its next sub-state from an earlier one's
    // answer, while a fold's children are listed before any is valued. So the fold is what can be built
    // from the other, and RecurrenceFold is Memoizer given a fold; DagFold keeps a walk of its own,
    // which is checked against it. ClimbingStairsBenchmarks exercises its MemoizedRecurrence arm.
    public static SpecializationRecord ToMemoizedRecurrence { get; } = new(
        RelationshipEnd.Concept(typeof(DagFold)),
        RelationshipEnd.Concept(typeof(MemoizedRecurrence)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(DSAExperimentation.Relations.Graphs.Acyclic.Folding.DagFold)),
                RelationshipEnd.LibraryType(typeof(RecurrenceFold)),
            ],
            [
                RelationshipEnd.LibraryType(typeof(Memoizer)),
                RelationshipEnd.LibraryType(typeof(DenseMemoizer)),
                RelationshipEnd.LibraryType(typeof(Tabulation)),
                RelationshipEnd.LibraryType(typeof(RollingTabulation)),
            ]),
        typeof(ClimbingStairsBenchmarks),
        SpecializationKind.Representation);
}
