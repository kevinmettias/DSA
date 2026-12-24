using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

// Writes the walk out as text: Enter opens "(" plus the node's name and depth, and nothing closes it.
// NestingReduceAlgebra's text for an order that raises Enter alone: one string pins the seed, the visit
// order and the depths at once.
internal readonly struct OpenedReduceAlgebra : IReduceAlgebra<TestNode, string>
{
    public static string Seed => "*";

    public static string Enter(string state, TestNode node, int depth) => $"{state}({node.Name}{depth}";
}
