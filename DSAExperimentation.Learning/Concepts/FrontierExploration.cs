using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using DSAExperimentation.Relations.Graphs.Traversal.BreadthFirst;
using DSAExperimentation.Relations.Graphs.Traversal.DepthFirst;

namespace DSAExperimentation.Learning.Concepts;

// The frontier-exploration family's general concept (ARCHITECTURE 21.4, the review's ordered
// frontier exploration): every reachable state reached once by holding discovered states in a
// frontier and expanding one at a time, the frontier's order being the policy and the visited guard
// keeping a state from being expanded twice. The review lists breadth-first, depth-first and
// best-first search as one structure - the same loop over three frontier orders - and the library
// states it that way: BreadthFirstTraversal, DepthFirstTraversal and ShortestPath share the
// successors relation and differ in the frontier. Which library types realize it is the generated
// index's reading of the code, never a list here.
internal sealed record FrontierExploration : Concept
{
    public override string Title => "Frontier exploration";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.FrontierExploration];

    // The frontier's shortest-path refinement (ARCHITECTURE 21.4): once edges carry costs, the frontier's
    // key becomes the least accumulated cost (plus a consistent estimate for A*), and a state's first
    // settlement is final under non-negative weights. The walkers and GraphSearch, the loop under
    // all of them, are the general side and the ShortestPath engine the refined side; ShortestPathHeuristicBenchmarks is the evidence for the
    // Dijkstra and A* configurations of the refined engine.
    public static SpecializationRecord ToShortestPathRelaxation { get; } = new(
        RelationshipEnd.Concept(typeof(FrontierExploration)),
        RelationshipEnd.Concept(typeof(ShortestPathRelaxation)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(BreadthFirstTraversal)),
                RelationshipEnd.LibraryType(typeof(DepthFirstTraversal)),
                RelationshipEnd.LibraryType(typeof(DepthFirstSearch)),
                RelationshipEnd.LibraryType(typeof(GraphSearch)),
            ],
            [RelationshipEnd.LibraryType(typeof(ShortestPath))]),
        typeof(ShortestPathHeuristicBenchmarks),
        SpecializationKind.Refinement);

    // The frontier is a queue: expanding the oldest discovered state first completes the current
    // layer before the next, so a state's depth at discovery is its shortest edge count.
    public static Variation LevelOrder { get; } = new()
    {
        Concept = typeof(FrontierExploration),
        Title = "Level order",
        Change = "the frontier is a queue, so the whole current layer is expanded before any of the next",
    };

    // The frontier is a stack: expanding the newest discovered state first follows one path to its
    // end before backtracking, the recursion made explicit.
    public static Variation DepthOrder { get; } = new()
    {
        Concept = typeof(FrontierExploration),
        Title = "Depth order",
        Change = "the frontier is a stack, so one path is followed to its end before any sibling is expanded",
    };

    // The frontier is a priority queue: the next state expanded is the one whose key is least, which
    // is Dijkstra's accumulated distance or A*'s distance plus estimate.
    public static Variation PriorityOrder { get; } = new()
    {
        Concept = typeof(FrontierExploration),
        Title = "Priority order",
        Change = "the frontier is a priority queue, so the state with the least key is expanded next",
    };

    // A functional successor graph is walked by two pointers at different speeds instead of a
    // visited set; their meeting detects a cycle and a resynchronizing walk finds its entry.
    public static Variation PointerCycleDetection { get; } = new()
    {
        Concept = typeof(FrontierExploration),
        Title = "Pointer cycle detection",
        Change = "two pointers advance a functional successor walk at different speeds, meeting inside a cycle without a visited set and resynchronizing to find the entry",
    };

    // A deterministic state transition records the first day each state is seen; on a repeat
    // the remaining steps collapse modulo the cycle length and skip directly to the final state.
    public static Variation StateCycleSkip { get; } = new()
    {
        Concept = typeof(FrontierExploration),
        Title = "State cycle skip",
        Change = "a deterministic state walk records when each state was first seen, and a repeated state collapses the remaining steps modulo the cycle length",
    };

    // Reachability over a sequence of jump intervals needs only the furthest index reachable
    // so far, so one scan extends the reachable frontier and stops when a gap is unbridgeable.
    public static Variation FurthestReachBound { get; } = new()
    {
        Concept = typeof(FrontierExploration),
        Title = "Furthest-reach bound",
        Change = "each reachable index extends the furthest reachable position, and the scan succeeds only if the frontier never falls short of the next index",
    };

    // In a directed acyclic graph, vertices with no incoming edges are exactly the minimal
    // set from which every vertex is reachable, identified by marking all edge targets.
    public static Variation SourceVerticesOfDag { get; } = new()
    {
        Concept = typeof(FrontierExploration),
        Title = "Source vertices of a DAG",
        Change = "marking every edge target leaves the zero-indegree vertices, which are exactly the minimal set from which a DAG is fully reachable",
    };
}
