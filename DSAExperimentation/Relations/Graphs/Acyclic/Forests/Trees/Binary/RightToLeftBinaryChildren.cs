namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// A vertex's children in the dedicated right-to-left binary tree: the right child first, then the left, each
// only when present (-1 is absent), read straight from the two values the tree handed over.
/// <summary>One vertex's children, right child first, in the dedicated right-to-left binary tree.</summary>
/// <param name="left">The left child, or -1.</param>
/// <param name="right">The right child, or -1.</param>
public readonly struct RightToLeftBinaryChildren(int left, int right) : IChildren<int>
{
    /// <inheritdoc/>
    public int Count => (right >= 0 ? 1 : 0) + (left >= 0 ? 1 : 0);

    /// <inheritdoc/>
    public int Get(int index)
    {
        if (right >= 0)
        {
            if (index == 0)
            {
                return right;
            }

            index--;
        }

        if (left >= 0 && index == 0)
        {
            return left;
        }

        throw new ArgumentOutOfRangeException(nameof(index));
    }
}
