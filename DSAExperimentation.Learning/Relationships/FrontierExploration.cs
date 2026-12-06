using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The frontier-exploration family's curation (ARCHITECTURE 21.4): the one refinement in it, the
// weighted search refining plain exploration once the state carries a cost and the frontier's key
// becomes the least cost found. The source is the engine that states both configurations.
internal static class FrontierExplorationRelationships
{
    private const string WeightedSearchSource =
        "DSAExperimentation/Algorithms/Graphs/ShortestPaths/ShortestPath.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(ShortestPathRelaxation), typeof(FrontierExploration), WeightedSearchSource),
    ];
}
