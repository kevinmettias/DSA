using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search.Composed;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary.Search.Composed;

// What the policy and rotator tests read back from a shape (program S, R6): its in-order values, to state an order
// compactly.
internal static class ComposedTreeFixtures
{
    internal static List<int> InOrder(SearchTreeNode<int, int>? node)
    {
        var values = new List<int>();
        Collect(node, values);
        return values;
    }

    private static void Collect(SearchTreeNode<int, int>? node, List<int> values)
    {
        if (node is null)
        {
            return;
        }

        Collect(node.Left, values);
        values.Add(node.Value);
        Collect(node.Right, values);
    }
}
