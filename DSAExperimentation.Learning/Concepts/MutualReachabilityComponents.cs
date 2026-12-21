using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The equivalence-relations family's second specialization (ARCHITECTURE 21.4): the classes of
// mutual reachability in a directed graph - two nodes share a block exactly when each reaches the
// other. It refines PartitionMaintenance with the cycle the direction permits, and the library finds
// the classes in one traversal with Tarjan's low-links, not by issuing unions. It declares no
// variations.
internal sealed record MutualReachabilityComponents : Concept
{
    public override string Title => "Strongly connected components";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.EquivalenceRelations];

    // One Tarjan pass with discovery indices and low-links collapses mutually reachable
    // nodes into components of the condensation.
    public static Variation TarjanPass { get; } = new()
    {
        Concept = typeof(MutualReachabilityComponents),
        Title = "Tarjan pass",
        Change = "one Tarjan pass with discovery indices and low-links collapses mutually reachable nodes into components",
    };
}
