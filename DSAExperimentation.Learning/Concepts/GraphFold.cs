using DSAExperimentation.Learning.Model;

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
}
