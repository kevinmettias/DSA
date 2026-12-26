using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Experiments.Families.Folding;

// Not written by hand: dotnet run --project DSAExperimentation.Learning -- specialize
//
// What is left of the general fold when every choice is made: the shape, the algebra, the semiring, and how a tree is kept.
// Each was worked out by running the general fold at a vertex that is not known. The steps in between are on the page
// DSAExperimentation.Learning/Generated/Derivations/BinaryTreeFolds.md. No sum may leave the type.
/// <summary>Folds of a binary tree, written out for int and for linked nodes.</summary>
internal static class WrittenOutPathSums
{
    /// <summary>The number of vertices.</summary>
    public static int Size(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return 0;
        }

        return 1 + Size(node.Left) + Size(node.Right);
    }

    /// <summary>The number of vertices on the longest path down.</summary>
    public static int Height(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return 0;
        }

        return 1 + Math.Max(Height(node.Left), Height(node.Right));
    }

    /// <summary>The height and the size, in one pass.</summary>
    public static (int Height, int Size) HeightAndSize(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return (0, 0);
        }

        var left = HeightAndSize(node.Left);
        var right = HeightAndSize(node.Right);

        return (1 + Math.Max(left.Height, right.Height), 1 + left.Size + right.Size);
    }

    /// <summary>The number of vertices on the shortest path down to a leaf.</summary>
    public static int NearestLeaf(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return 0;
        }

        if (node.Left is not null)
        {
            if (node.Right is not null)
            {
                return 1 + Math.Min(NearestLeaf(node.Left), NearestLeaf(node.Right));
            }

            return 1 + NearestLeaf(node.Left);
        }

        return 1 + NearestLeaf(node.Right);
    }

    /// <summary>The number of vertices on the longest path down, and on the longest path anywhere.</summary>
    public static (int Downward, int Anywhere) LongestPath(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return (0, 0);
        }

        var left = LongestPath(node.Left);
        var right = LongestPath(node.Right);

        return (1 + Math.Max(left.Downward, right.Downward), Math.Max(1 + left.Downward + right.Downward, Math.Max(left.Anywhere, right.Anywhere)));
    }

    /// <summary>The greatest sum on a path down, and on a path anywhere.</summary>
    public static (int Downward, int Anywhere) GreatestSum(BinaryTreeNode<int>? node)
    {
        if (node is null)
        {
            return (0, int.MinValue);
        }

        var left = GreatestSum(node.Left);
        var right = GreatestSum(node.Right);
        var shared1 = Math.Max(0, left.Downward);

        return (node.Value + Math.Max(shared1, right.Downward), Math.Max(node.Value + shared1 + Math.Max(0, right.Downward), Math.Max(left.Anywhere, right.Anywhere)));
    }
}
