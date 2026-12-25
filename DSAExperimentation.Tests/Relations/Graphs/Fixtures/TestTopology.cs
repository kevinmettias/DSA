using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Tests.Relations.Graphs.Fixtures;

internal readonly struct TestTopology : ITreeTopology<TestNode, ListChildren<TestNode>>
{
    public static ListChildren<TestNode> GetChildren(TestNode node) => new(node.Children);
}
