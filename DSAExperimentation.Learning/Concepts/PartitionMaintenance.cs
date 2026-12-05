using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The equivalence-relations family's general concept (ARCHITECTURE 21.4, the review's equivalence
// relations): maintaining a partition of elements under merges and answering whether two elements
// share a block. The library's configurations are DisjointSet over caller-assigned dense ids and
// KeyedDisjointSet over arbitrary keys; the forest behind both links by rank and compresses the path
// on every Find, so a merge or a query costs inverse-Ackermann amortized time.
internal sealed record PartitionMaintenance : Concept
{
    public override string Title => "Equivalence partition";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.EquivalenceRelations];

    // The elements are the dense ids the caller assigns, so the forest is an array and both the
    // parent walk and the rank read are an indexed access.
    public static Variation DenseIdentities { get; } = new()
    {
        Concept = typeof(PartitionMaintenance),
        Title = "Dense identities",
        Change = "the elements are the dense ids the caller assigns, so the forest is an array and every walk is an indexed access",
    };

    // The elements are arbitrary keys, mapped to dense ids once, so the forest is reached through a
    // dictionary and the keys' equality is the dictionary's.
    public static Variation KeyedIdentities { get; } = new()
    {
        Concept = typeof(PartitionMaintenance),
        Title = "Keyed identities",
        Change = "the elements are arbitrary keys mapped to dense ids, so the forest is reached through a dictionary",
    };
}
