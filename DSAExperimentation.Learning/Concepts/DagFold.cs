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
}
