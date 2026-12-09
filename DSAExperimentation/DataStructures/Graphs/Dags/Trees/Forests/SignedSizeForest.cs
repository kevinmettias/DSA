using DSAExperimentation.DataStructures.Capabilities.Partitions;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The union-find forest in one array (program S; a dedicated arm of IDisjointSets): a root needs no parent, so its
// slot holds its set's size, negated so the sign tells a root from a child. Union by size and full compression, the
// forest's own algorithms, over half its storage and with a node's weight in the same slot a find has just read.
// UnionFindForest cannot be configured into this: its policies take the parent and weight arrays apart and its
// climb stops where an element is its own parent, and both are the knowledge this arm adds - that only roots carry
// a weight and only children carry a parent. DepthOf reads a tree's height without rewriting it, as the forest's does.
/// <summary>A union-find forest in one array, each root holding its set's negated size.</summary>
public sealed class SignedSizeForest : IDisjointSets
{
    // A root whose set holds only itself.
    private const int SingletonEntry = -1;

    private readonly int[] _entry;

    /// <inheritdoc/>
    public int Count => _entry.Length;

    /// <summary>Creates the forest with every element a root of a set of one.</summary>
    /// <param name="count">The number of elements.</param>
    public SignedSizeForest(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _entry = [.. Enumerable.Repeat(SingletonEntry, count)];
    }

    /// <inheritdoc/>
    public int Find(int element)
    {
        RequireInside(element);
        var root = element;

        while (_entry[root] >= 0)
        {
            root = _entry[root];
        }

        // Stops at the element already pointing at the root, as FullCompression does, so no find stores a link it
        // would leave unchanged.
        for (var next = element; next != root && _entry[next] != root;)
        {
            var above = _entry[next];
            _entry[next] = root;
            next = above;
        }

        return root;
    }

    /// <inheritdoc/>
    public void Union(int first, int second)
    {
        var (kept, joined) = (Find(first), Find(second));

        if (kept == joined)
        {
            return;
        }

        // Sizes are negated, so the larger set's root holds the smaller entry.
        if (_entry[kept] > _entry[joined])
        {
            (kept, joined) = (joined, kept);
        }

        _entry[kept] += _entry[joined];
        _entry[joined] = kept;
    }

    /// <inheritdoc/>
    public bool IsConnected(int first, int second) => Find(first) == Find(second);

    // How many links lie between an element and its root, read without compressing anything.
    internal int DepthOf(int element)
    {
        RequireInside(element);
        var depth = 0;

        for (var current = element; _entry[current] >= 0; current = _entry[current])
        {
            depth++;
        }

        return depth;
    }

    private void RequireInside(int element)
    {
        if ((uint)element >= (uint)_entry.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(element), element, DisjointSetsConstants.OutsideMessage);
        }
    }
}
