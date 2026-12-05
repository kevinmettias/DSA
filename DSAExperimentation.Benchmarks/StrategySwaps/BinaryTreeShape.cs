namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The two trees BinaryTreeRepresentationBenchmarks derives every representation from: the balanced
// one is as shallow as a node count admits, the skewed one as deep, so a cost that grows with depth
// (a recursion's frames, a guard's lookups along one path) shows apart from one that grows with size.
/// <summary>The shape of the binary tree a representation experiment is built from.</summary>
public enum BinaryTreeShape
{
    /// <summary>The complete binary tree in array order: node i's children are 2i + 1 and 2i + 2.</summary>
    Balanced,

    /// <summary>A chain of right children: node i's right child is i + 1.</summary>
    Skewed,
}
