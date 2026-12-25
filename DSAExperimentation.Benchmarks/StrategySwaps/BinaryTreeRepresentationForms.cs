using DSAExperimentation.DataStructures;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Builds the one neutral form every representation in BinaryTreeRepresentationBenchmarks is derived
// from (§21.2): node i holds value i, and the shape fixes the slots. Deterministic from its two
// parameters, so the workload is the same in every process.
internal static class BinaryTreeRepresentationForms
{
    private const int Absent = BinaryTreeForm<int>.Absent;

    public static BinaryTreeForm<int> Build(BinaryTreeShape shape, int nodeCount)
    {
        var values = new int[nodeCount];
        var left = new int[nodeCount];
        var right = new int[nodeCount];

        for (var node = 0; node < nodeCount; node++)
        {
            values[node] = node;
            left[node] = LeftOf(shape, node, nodeCount);
            right[node] = RightOf(shape, node, nodeCount);
        }

        return new BinaryTreeForm<int>(values, left, right);
    }

    private static int LeftOf(BinaryTreeShape shape, int node, int nodeCount)
    {
        if (shape == BinaryTreeShape.Skewed)
        {
            return Absent;
        }

        return SlotIfPresent((node * AlgorithmConstants.BranchingFactor) + 1, nodeCount);
    }

    private static int RightOf(BinaryTreeShape shape, int node, int nodeCount)
    {
        if (shape == BinaryTreeShape.Skewed)
        {
            return SlotIfPresent(node + 1, nodeCount);
        }

        return SlotIfPresent((node * AlgorithmConstants.BranchingFactor) + AlgorithmConstants.BranchingFactor, nodeCount);
    }

    private static int SlotIfPresent(int child, int nodeCount)
    {
        if (child >= nodeCount)
        {
            return Absent;
        }

        return child;
    }
}
