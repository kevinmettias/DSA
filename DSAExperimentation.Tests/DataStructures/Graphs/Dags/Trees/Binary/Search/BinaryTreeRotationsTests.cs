using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The review's shared search-tree primitive: a rotation changes the subtree's root and must leave the
// in-order sequence unchanged, which is the law every balancing configuration will rely on.
public sealed partial class BinaryTreeRotationsTests
{
    [Fact]
    public void RotateLeft_RightChildBecomesTheRoot_AndTheInOrderSequenceHolds()
    {
        var root = new BinaryTreeNode<int>(2)
        {
            Left = new BinaryTreeNode<int>(1),
            Right = new BinaryTreeNode<int>(3),
        };
        var before = InOrder(root);

        var rotated = BinaryTreeRotations.RotateLeft(root);

        Assert.Equal(3, rotated.Value);
        Assert.Same(root, rotated.Left);
        Assert.Equal(1, root.Left!.Value);
        Assert.Null(root.Right);
        Assert.Equal(before, InOrder(rotated));
    }

    [Fact]
    public void RotateRight_LeftChildBecomesTheRoot_AndTheInOrderSequenceHolds()
    {
        var root = new BinaryTreeNode<int>(2)
        {
            Left = new BinaryTreeNode<int>(1),
            Right = new BinaryTreeNode<int>(3),
        };
        var before = InOrder(root);

        var rotated = BinaryTreeRotations.RotateRight(root);

        Assert.Equal(1, rotated.Value);
        Assert.Same(root, rotated.Right);
        Assert.Equal(3, root.Right!.Value);
        Assert.Null(root.Left);
        Assert.Equal(before, InOrder(rotated));
    }

    [Fact]
    public void RotateLeft_OnAWiderTree_KeepsEveryValueInOrder()
    {
        var root = new BinaryTreeNode<int>(4)
        {
            Left = new BinaryTreeNode<int>(2)
            {
                Left = new BinaryTreeNode<int>(1),
                Right = new BinaryTreeNode<int>(3),
            },
            Right = new BinaryTreeNode<int>(6)
            {
                Left = new BinaryTreeNode<int>(5),
                Right = new BinaryTreeNode<int>(7),
            },
        };
        var before = InOrder(root);

        var rotated = BinaryTreeRotations.RotateLeft(root);

        Assert.Equal(6, rotated.Value);
        Assert.Equal(before, InOrder(rotated));
    }

    [Fact]
    public void RotateLeft_WithoutARightChild_Throws()
        => Assert.Throws<ArgumentException>(() => BinaryTreeRotations.RotateLeft(new BinaryTreeNode<int>(1)));

    [Fact]
    public void RotateRight_WithoutALeftChild_Throws()
        => Assert.Throws<ArgumentException>(() => BinaryTreeRotations.RotateRight(new BinaryTreeNode<int>(1)));

    [Fact]
    public void RotateLeftThenRight_RestoresTheOriginalShape()
    {
        var root = new BinaryTreeNode<int>(2)
        {
            Left = new BinaryTreeNode<int>(1),
            Right = new BinaryTreeNode<int>(3) { Right = new BinaryTreeNode<int>(4) },
        };

        var restored = BinaryTreeRotations.RotateRight(BinaryTreeRotations.RotateLeft(root));

        Assert.Same(root, restored);
        Assert.Equal([1, 2, 3, 4], InOrder(restored));
    }

    private static List<int> InOrder(BinaryTreeNode<int>? node)
    {
        var values = new List<int>();
        Walk(node);
        return values;

        void Walk(BinaryTreeNode<int>? current)
        {
            if (current is null)
            {
                return;
            }

            Walk(current.Left);
            values.Add(current.Value);
            Walk(current.Right);
        }
    }
}
