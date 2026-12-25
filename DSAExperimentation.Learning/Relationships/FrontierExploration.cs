using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The frontier-exploration family's curation (ARCHITECTURE 21.4): the one refinement in it, the
// weighted search refining plain exploration once the state carries a cost and the frontier's key
// becomes the least cost found; and the binary heap representing the priority queue as a heap-ordered
// complete tree, so the two are told apart from a refinement and from an alternative.
internal static class FrontierExplorationRelationships
{
    private const string WeightedSearchSource =
        "DSAExperimentation/Algorithms/Graphs/ShortestPaths/ShortestPath.cs";

    private const string CompleteTreeHeapSource =
        "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Complete/Heaps/ICompleteTreeHeap.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(ShortestPathRelaxation), typeof(FrontierExploration), WeightedSearchSource),
        Relationship.Represents(typeof(BinaryHeap), typeof(PriorityQueue), CompleteTreeHeapSource),
    ];
}
