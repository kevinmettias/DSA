using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The equivalence-relations family's first specialization (ARCHITECTURE 21.4): the partition an
// undirected graph's edges generate, where two nodes are in one block exactly when a path joins
// them. It refines PartitionMaintenance - the merges are the edges, and the graph's adjacency is the
// only input - and the library computes it offline by one multi-root traversal carrying one shared
// visited set, rather than by issuing unions. It declares no variations.
internal sealed record ReachabilityComponents : Concept
{
    public override string Title => "Connected components";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.EquivalenceRelations];
}
