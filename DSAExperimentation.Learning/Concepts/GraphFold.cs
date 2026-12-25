using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Learning.Concepts;

// The graph fold (ARCHITECTURE 21.4): computing a value for every node of a structure that may share
// descendants and may hold cycles, combining each node with its children's results and evaluating a
// shared descendant once. It is the most general fold tier; its library implementation is CheckedFold,
// which memoizes each node and reports a cycle instead of looping.
internal sealed record GraphFold : Concept
{
    public override string Title => "Graph fold";

    public override IReadOnlyList<ConceptFamily> Families =>
        [ConceptFamily.DependencyEvaluation, ConceptFamily.RecursiveDecomposition];

    // The first fold record (P1.4-W2): the graph fold specializes to the DAG fold once its topology
    // promises acyclicity, so the cycle check leaves and the memo stays. FoldTierBenchmarks measures the
    // three tiers against each other.
    public static SpecializationRecord ToDagFold { get; } = new(
        RelationshipEnd.Concept(typeof(GraphFold)),
        RelationshipEnd.Concept(typeof(DagFold)),
        new SpecializationImplementations(
            [RelationshipEnd.LibraryType(typeof(CheckedFold))],
            [RelationshipEnd.LibraryType(typeof(DSAExperimentation.Relations.Graphs.Acyclic.Folding.DagFold))]),
        typeof(FoldTierBenchmarks),
        SpecializationKind.Refinement);
}
