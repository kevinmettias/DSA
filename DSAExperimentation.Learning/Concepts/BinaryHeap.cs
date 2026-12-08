using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The binary heap (ARCHITECTURE 21.4; program S, S15): the priority queue once each position has at most
// two children in a complete tree laid out level by level, so a position's parent and children are
// computed by shifts and the heap order is kept by sifting along one root-to-leaf path. It is the rung a
// hand-written heap occupies; its record, on PriorityQueue, states what the binding removes.
internal sealed record BinaryHeap : Concept
{
    public override string Title => "Binary heap";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.FrontierExploration];
}
