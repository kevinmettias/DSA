using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Connectivity;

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

    // The undirected-reachability refinement (ARCHITECTURE 21.4): the partition is the one an
    // undirected graph's edges generate, so it is computed offline from the adjacency by one
    // multi-root traversal carrying a shared visited set rather than by issuing merges. DisjointSet
    // and KeyedDisjointSet are the general partition structures; ConnectedComponents is the refined
    // offline computation, exercised by ConnectedComponentsOrderBenchmarks. EdgeUnions does issue the
    // merges, one for each edge, over any disjoint sets.
    public static SpecializationRecord ToReachabilityComponents { get; } = new(
        RelationshipEnd.Concept(typeof(PartitionMaintenance)),
        RelationshipEnd.Concept(typeof(ReachabilityComponents)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(DisjointSet)),
                RelationshipEnd.LibraryType(typeof(KeyedDisjointSet<>)),
            ],
            [
                RelationshipEnd.LibraryType(typeof(ConnectedComponents)),
                RelationshipEnd.LibraryType(typeof(EdgeUnions)),
            ]),
        typeof(ConnectedComponentsOrderBenchmarks),
        SpecializationKind.Refinement);

    // The directed-mutual-reachability refinement (ARCHITECTURE 21.4): the classes are those of
    // mutual reachability in a directed graph, found in one recursive Tarjan pass with discovery
    // indices, low-links and an on-stack set rather than by unioning directed edges. DisjointSet and
    // KeyedDisjointSet remain the general partition structures; StronglyConnectedComponents is the
    // refined computation and LongestCycleInAGraphBenchmarks exercises its Tarjan arm. CycleContraction
    // does build the classes by merging: not along each edge, but around each cycle its walk closes.
    public static SpecializationRecord ToMutualReachabilityComponents { get; } = new(
        RelationshipEnd.Concept(typeof(PartitionMaintenance)),
        RelationshipEnd.Concept(typeof(MutualReachabilityComponents)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(DisjointSet)),
                RelationshipEnd.LibraryType(typeof(KeyedDisjointSet<>)),
            ],
            [
                RelationshipEnd.LibraryType(typeof(StronglyConnectedComponents)),
                RelationshipEnd.LibraryType(typeof(CycleContraction)),
            ]),
        typeof(LongestCycleInAGraphBenchmarks),
        SpecializationKind.Refinement);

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
