using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

// Writes the walk out as text: Enter opens "(" plus the node's name and depth, Exit
// closes ")". A non-empty Seed shows where the walk started from, the brackets show
// where every subtree opened and closed. One string pins the seed, the visit order, the
// depths and the Enter/Exit pairing at once. OpenedReduceAlgebra is its Enter alone, for
// a breadth-first walk, which refuses an algebra that needs Exit.
internal readonly struct NestingReduceAlgebra : IReduceAlgebra<TestNode, string>
{
    public static string Seed => "*";

    public static bool NeedsExit => true;

    public static string Enter(string state, TestNode node, int depth) => $"{state}({node.Name}{depth}";

    public static string Exit(string state, TestNode node, int depth) => $"{state})";
}
