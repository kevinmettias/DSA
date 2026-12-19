using DSAExperimentation.Algorithms.Search.DynamicProgramming;
using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;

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
            [RelationshipEnd.LibraryType(typeof(DSAExperimentation.Algorithms.Graphs.Dags.Folding.DagFold))],
            [RelationshipEnd.LibraryType(typeof(DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding.TreeFold))]),
        typeof(SkewedFoldTierBenchmarks),
        SpecializationKind.Refinement);

    // The memoized-recurrence composition (ARCHITECTURE 21.4): a recurrence's sub-state dependency
    // graph is a DAG, and memoized evaluation is the DAG fold over it - each reached state combined
    // once from its sub-states' results and remembered - except that the dependencies are discovered
    // from the recurrence's calls rather than an explicit topology witness. DagFold is the general
    // fold; Memoizer and the other recurrence engines are the composed side, and
    // ClimbingStairsBenchmarks exercises its MemoizedRecurrence arm.
    public static SpecializationRecord ToMemoizedRecurrence { get; } = new(
        RelationshipEnd.Concept(typeof(DagFold)),
        RelationshipEnd.Concept(typeof(MemoizedRecurrence)),
        new SpecializationImplementations(
            [RelationshipEnd.LibraryType(typeof(DSAExperimentation.Algorithms.Graphs.Dags.Folding.DagFold))],
            [
                RelationshipEnd.LibraryType(typeof(Memoizer)),
                RelationshipEnd.LibraryType(typeof(DenseMemoizer)),
                RelationshipEnd.LibraryType(typeof(Tabulation)),
                RelationshipEnd.LibraryType(typeof(RollingTabulation)),
            ]),
        typeof(ClimbingStairsBenchmarks),
        SpecializationKind.Composition);
}
