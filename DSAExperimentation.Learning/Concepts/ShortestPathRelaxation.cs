using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The frontier-exploration family's specialization (ARCHITECTURE 21.4): weight the edges, let each
// state carry the least cost found to it so far, and tighten that cost whenever a cheaper approach
// is found. It adds the guarantee that the first time a state leaves the frontier its cost is final -
// under non-negative weights - and fixes the priority frontier's key to accumulated cost, with
// Dijkstra and A* as its two configurations. It declares no variations: the problems group under the
// general concept's variations once they exist. It also belongs to state-space optimization: the
// same settle-once evaluation of a state graph is DP's optimization stated as a search, the overlap
// ARCHITECTURE 21.4 names for Dijkstra by example.
internal sealed record ShortestPathRelaxation : Concept
{
    public override string Title => "Shortest-path relaxation";

    public override IReadOnlyList<ConceptFamily> Families =>
        [ConceptFamily.FrontierExploration, ConceptFamily.StateSpaceOptimization];

    // Edge extensions never decrease path cost, so the least tentative label popped from the
    // priority frontier is final and can relax its outgoing edges once.
    public static Variation PriorityRelaxation { get; } = new()
    {
        Concept = typeof(ShortestPathRelaxation),
        Title = "Priority relaxation",
        Change = "edge extensions never decrease path cost, so the least tentative label popped from the priority frontier is settled and relaxes its edges",
    };

    // Every ordered pair's shortest path is filled at once by relaxing all distances through
    // intermediate vertices, or by running a single-source engine from every source.
    public static Variation AllPairsRelaxation { get; } = new()
    {
        Concept = typeof(ShortestPathRelaxation),
        Title = "All-pairs relaxation",
        Change = "distance matrices are filled by relaxing through every intermediate vertex or running the single-source relaxer from every source",
    };

    // A monotone farthest-reach pointer composes with itself, so a doubling table of
    // furthest positions after 2^k hops turns each least-hop query into a binary-lifting walk.
    public static Variation JumpTableHops { get; } = new()
    {
        Concept = typeof(ShortestPathRelaxation),
        Title = "Jump-table hops",
        Change = "the farthest reachable position after each hop is precomposed in doubling levels, so a least-hop query climbs the table instead of searching the graph",
    };
}
