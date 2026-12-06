using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The equivalence-relations family's curation (ARCHITECTURE 21.4): the two refinements in it, each
// fixing where the partition's merges come from - an undirected graph's paths, then a directed
// graph's cycles. The sources are the engines that compute each partition.
internal static class EquivalenceRelationsRelationships
{
    private const string ComponentsSource =
        "DSAExperimentation/Algorithms/Graphs/Connectivity/ConnectedComponents.cs";

    private const string MutualReachabilitySource =
        "DSAExperimentation/Algorithms/Graphs/Connectivity/StronglyConnectedComponents.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(ReachabilityComponents), typeof(PartitionMaintenance), ComponentsSource),
        Relationship.Refines(typeof(MutualReachabilityComponents), typeof(PartitionMaintenance), MutualReachabilitySource),
    ];
}
