using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// A reading over linked nodes answers in nodes; every other arm answers in labels. This reads the nodes' values
// back as labels in one pass over the answer, so the linked arm's answer can be held to the baseline's - a linear
// cost the linked arm's row includes and the other rows do not.
internal static class LinkedNodeLabels
{
    public static List<int> Of(List<BinaryTreeNode<int>> nodes)
    {
        var labels = new List<int>(nodes.Count);

        foreach (var node in nodes)
        {
            labels.Add(node.Value);
        }

        return labels;
    }
}
