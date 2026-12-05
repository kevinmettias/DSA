using DSAExperimentation.Learning.Model;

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
}
