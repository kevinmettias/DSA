using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The equivalence-relations family's first specialization (ARCHITECTURE 21.4): the partition an
// undirected graph's edges generate, where two nodes are in one block exactly when a path joins
// them. It refines PartitionMaintenance - the merges are the edges, and the graph's adjacency is the
// only input - and the library computes it offline by one multi-root traversal carrying one shared
// visited set, rather than by issuing unions.
internal sealed record ReachabilityComponents : Concept
{
    public override string Title => "Connected components";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.EquivalenceRelations];

    // One multi-root traversal with a shared visited set labels every connected component
    // offline once the adjacency is known.
    public static Variation OfflineTraversal { get; } = new()
    {
        Concept = typeof(ReachabilityComponents),
        Title = "Offline traversal",
        Change = "one multi-root traversal carrying a shared visited set labels every component once the adjacency is fixed",
    };
}
