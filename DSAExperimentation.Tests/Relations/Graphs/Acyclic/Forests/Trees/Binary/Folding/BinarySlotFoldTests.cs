using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;

// The binary slot fold (program S, S5), the tree fold with arity bound to two positions. On random binary
// trees it computes what TreeFold over the binary topology computes for height and size, and what a hand
// recursion computes for a sum; and where TreeFold's compacted children cannot tell a lone left child from
// a lone right one, it can: a position-sensitive serialization of each tree matches the hand-written one.
public sealed partial class BinarySlotFoldTests
{
    private const int Seed = 2026;
    private const int Trees = 300;
    private const int MostNodes = 40;
    private const int DeepTree = 200_000;

    [Fact]
    public void RandomTrees_HeightAndSize_AgreeWithTheTreeFold()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trees; trial++)
        {
            var root = RandomTree(random);

            Assert.Equal(
                TreeFold.Fold<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>, HeightAlgebra<BinaryTreeNode<int>>, int>(root),
                Fold<Height, int>(root));
            Assert.Equal(
                TreeFold.Fold<BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>, SizeAlgebra<BinaryTreeNode<int>>, int>(root),
                Fold<Size, int>(root));
            Assert.Equal(HandSum(root), Fold<Sum, int>(root));
        }
    }

    [Fact]
    public void APositionSensitiveAlgebra_TellsALoneLeftChildFromALoneRightOne()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trees; trial++)
        {
            var root = RandomTree(random);
            Assert.Equal(HandShape(root), Fold<Shape, string>(root));
            Assert.Equal(HandShape(root), FoldOverSlots<Shape, string>(root));
            Assert.Equal(HandShape(root), FoldOverSlotsIteratively<Shape, string>(root));
        }

        var leftOnly = new BinaryTreeNode<int>(1) { Left = new BinaryTreeNode<int>(2) };
        var rightOnly = new BinaryTreeNode<int>(1) { Right = new BinaryTreeNode<int>(2) };
        Assert.NotEqual(Fold<Shape, string>(leftOnly), Fold<Shape, string>(rightOnly));
    }

    // The fold over the slots takes the tree fold's iterative evaluation, which a recursion of its own would not.
    [Fact]
    public void FoldIteratively_ATreeTooDeepForTheCallStack_IsFolded()
    {
        var root = new BinaryTreeNode<int>(0);
        var deepest = root;

        for (var depth = 1; depth < DeepTree; depth++)
        {
            deepest.Right = new BinaryTreeNode<int>(depth);
            deepest = deepest.Right;
        }

        Assert.Equal(DeepTree, FoldOverSlotsIteratively<Size, int>(root));
    }

    private static TResult FoldOverSlots<TAlgebra, TResult>(BinaryTreeNode<int> root)
        where TAlgebra : struct, IBinarySlotFoldAlgebra<BinaryTreeNode<int>, TResult> =>
        SlotTreeFold.Fold<BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, TAlgebra, TResult>(default, root);

    private static TResult FoldOverSlotsIteratively<TAlgebra, TResult>(BinaryTreeNode<int> root)
        where TAlgebra : struct, IBinarySlotFoldAlgebra<BinaryTreeNode<int>, TResult> =>
        SlotTreeFold.FoldIteratively<BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, TAlgebra, TResult>(default, root);

    private static TResult Fold<TAlgebra, TResult>(BinaryTreeNode<int> root)
        where TAlgebra : struct, IBinarySlotFoldAlgebra<BinaryTreeNode<int>, TResult> =>
        BinarySlotFold.Fold<BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>, TAlgebra, TResult>(default, root);

    private static BinaryTreeNode<int> RandomTree(Random random)
    {
        var root = new BinaryTreeNode<int>(random.Next(100));
        var nodes = new List<BinaryTreeNode<int>> { root };

        for (var count = random.Next(MostNodes); count > 0; count--)
        {
            var parent = nodes[random.Next(nodes.Count)];
            var child = new BinaryTreeNode<int>(random.Next(100));

            var leftWhenFree = parent.Right is not null || random.Next(2) == 0;

            if (parent.Left is null && leftWhenFree)
            {
                parent.Left = child;
            }
            else if (parent.Right is null)
            {
                parent.Right = child;
            }
            else
            {
                continue;
            }

            nodes.Add(child);
        }

        return root;
    }

    private static int HandSum(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return 0;
        }

        return node.Value + HandSum(node.Left) + HandSum(node.Right);
    }

    private static string HandShape(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return ".";
        }

        return $"({HandShape(node.Left)} {node.Value} {HandShape(node.Right)})";
    }

    private readonly struct Height : IBinarySlotFoldAlgebra<BinaryTreeNode<int>, int>
    {
        public static int Empty => 0;

        public static int Combine(BinaryTreeNode<int> node, int left, int right) => 1 + Math.Max(left, right);
    }

    private readonly struct Size : IBinarySlotFoldAlgebra<BinaryTreeNode<int>, int>
    {
        public static int Empty => 0;

        public static int Combine(BinaryTreeNode<int> node, int left, int right) => 1 + left + right;
    }

    private readonly struct Sum : IBinarySlotFoldAlgebra<BinaryTreeNode<int>, int>
    {
        public static int Empty => 0;

        public static int Combine(BinaryTreeNode<int> node, int left, int right) => node.Value + left + right;
    }

    private readonly struct Shape : IBinarySlotFoldAlgebra<BinaryTreeNode<int>, string>
    {
        public static string Empty => ".";

        public static string Combine(BinaryTreeNode<int> node, string left, string right) => $"({left} {node.Value} {right})";
    }
}
