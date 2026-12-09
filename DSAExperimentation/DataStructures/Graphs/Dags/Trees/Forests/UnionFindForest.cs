using DSAExperimentation.DataStructures.Capabilities.Partitions;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The union-find forest with both of its dimensions injected (program S; the composed arm of IDisjointSets): a
// parent array whose roots represent their sets, joined by an ILinkingPolicy and climbed by an
// ICompressionPolicy. DisjointSet hard-codes the standard pair - rank and full compression - and this is where
// the others are compared under the same contract: neither dimension changes an answer, only how tall the trees
// grow and so what a find costs. DepthOf reads a tree's height without rewriting it, so a policy's height bound
// is a test rather than a promise.
/// <summary>A union-find forest whose linking and path compression are policies.</summary>
/// <typeparam name="TLinking">How two roots are joined.</typeparam>
/// <typeparam name="TCompression">How a find rewrites the path it climbs.</typeparam>
public sealed class UnionFindForest<TLinking, TCompression> : IDisjointSets
    where TLinking : struct, ILinkingPolicy
    where TCompression : struct, ICompressionPolicy
{
    private readonly int[] _parent;
    private readonly int[] _weight;

    /// <inheritdoc/>
    public int Count => _parent.Length;

    /// <summary>Creates the forest with every element in a set of its own.</summary>
    /// <param name="count">The number of elements.</param>
    public UnionFindForest(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _parent = [.. Enumerable.Range(0, count)];
        _weight = [.. Enumerable.Repeat(TLinking.InitialWeight, count)];
    }

    /// <inheritdoc/>
    public int Find(int element)
    {
        RequireInside(element);

        return TCompression.FindRoot(_parent, element);
    }

    /// <inheritdoc/>
    public void Union(int first, int second)
    {
        var (firstRoot, secondRoot) = (Find(first), Find(second));

        if (firstRoot != secondRoot)
        {
            TLinking.Link(_parent, _weight, firstRoot, secondRoot);
        }
    }

    /// <inheritdoc/>
    public bool IsConnected(int first, int second) => Find(first) == Find(second);

    // How many links lie between an element and its root, read without compressing anything.
    internal int DepthOf(int element)
    {
        RequireInside(element);
        var depth = 0;

        for (var current = element; _parent[current] != current; current = _parent[current])
        {
            depth++;
        }

        return depth;
    }

    private void RequireInside(int element)
    {
        if ((uint)element >= (uint)_parent.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(element), element, DisjointSetsConstants.OutsideMessage);
        }
    }
}
