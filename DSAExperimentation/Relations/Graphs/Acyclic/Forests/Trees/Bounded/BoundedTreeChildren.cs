namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;

// A vertex's children in a bounded tree, in position order with empty positions skipped - the tree's own
// order, which an injected IChildOrder may reverse. Counting and indexing each scan the vertex's Degree
// positions, the cost of keeping the arity open.
/// <summary>One vertex's children in a bounded tree, by position, empty positions skipped.</summary>
/// <typeparam name="TArity">The number of child positions per vertex.</typeparam>
/// <param name="tree">The tree.</param>
/// <param name="vertex">The vertex.</param>
public readonly struct BoundedTreeChildren<TArity>(BoundedTree<TArity> tree, int vertex) : IChildren<int>
    where TArity : struct, IArity
{
    /// <inheritdoc/>
    public int Count
    {
        get
        {
            var count = 0;

            for (var position = 0; position < TArity.Degree; position++)
            {
                if (tree.ChildAt(vertex, position) >= 0)
                {
                    count++;
                }
            }

            return count;
        }
    }

    /// <inheritdoc/>
    public int Get(int index)
    {
        for (var position = 0; position < TArity.Degree; position++)
        {
            var child = tree.ChildAt(vertex, position);

            if (child >= 0 && index-- == 0)
            {
                return child;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(index));
    }
}
