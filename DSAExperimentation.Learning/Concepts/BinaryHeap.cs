using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The binary heap (ARCHITECTURE 21.4; program S, S15): the priority queue kept as a heap-ordered complete
// binary tree, the order restored by sifting along one root-to-leaf path. The level-order array, where a
// node's relatives are computed by shifts, is its usual realization, not part of the concept. BinaryHeap
// and Heap realize it (Heap with only the order open); its record, on PriorityQueue, states what binding
// the arity removes.
internal sealed record BinaryHeap : Concept
{
    public override string Title => "Binary heap";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.FrontierExploration];
}
