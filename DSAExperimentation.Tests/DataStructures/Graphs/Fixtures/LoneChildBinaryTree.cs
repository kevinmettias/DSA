namespace DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

// One small binary tree with both a lone left child and a lone right child, and what each algorithm tier answers
// on it: vertex 4 holds 2 on the left and 6 on the right; 2 holds 0 on the left, 0 holds 1 on the right, 6 holds
// 5 on the left and 5 holds 3 on the right. The orders are read with the left child first or the right child
// first; the in-order reads the slots, so it has no child order.
internal static class LoneChildBinaryTree
{
    public const int Root = 4;

    public static readonly int[] Left = [-1, -1, 0, -1, 2, -1, 5];
    public static readonly int[] Right = [1, -1, -1, -1, 6, 3, -1];

    public static readonly int[] PreOrderLeftFirst = [4, 2, 0, 1, 6, 5, 3];
    public static readonly int[] PreOrderRightFirst = [4, 6, 5, 3, 2, 0, 1];
    public static readonly int[] PostOrderLeftFirst = [1, 0, 2, 3, 5, 6, 4];
    public static readonly int[] PostOrderRightFirst = [3, 5, 6, 1, 0, 2, 4];
    public static readonly int[] InOrder = [0, 1, 2, 4, 5, 3, 6];

    // The height in vertices and the number of vertices, TreeMetrics' convention.
    public static readonly (int Height, int Size) HeightAndSize = (4, 7);
}
