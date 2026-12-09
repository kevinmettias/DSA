using DSAExperimentation.DataStructures.Capabilities.Partitions;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The other trade-off (program S; a dedicated arm of IDisjointSets): every element holds its set's label
// directly, so a find is one read and a union relabels every member of one set - O(1) against O(n), the reverse of
// a forest's balance. No tree, no linking, no compression: the partition is the label array.
/// <summary>Disjoint sets held as one label per element, finding in one read and relabelling on union.</summary>
public sealed class QuickFind : IDisjointSets
{
    private readonly int[] _label;

    /// <inheritdoc/>
    public int Count => _label.Length;

    /// <summary>Creates the sets with every element labelled by itself.</summary>
    /// <param name="count">The number of elements.</param>
    public QuickFind(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _label = [.. Enumerable.Range(0, count)];
    }

    /// <inheritdoc/>
    public int Find(int element)
    {
        if ((uint)element >= (uint)_label.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(element), element, DisjointSetsConstants.OutsideMessage);
        }

        return _label[element];
    }

    /// <inheritdoc/>
    public void Union(int first, int second)
    {
        var (kept, replaced) = (Find(first), Find(second));

        if (kept == replaced)
        {
            return;
        }

        for (var element = 0; element < _label.Length; element++)
        {
            if (_label[element] == replaced)
            {
                _label[element] = kept;
            }
        }
    }

    /// <inheritdoc/>
    public bool IsConnected(int first, int second) => Find(first) == Find(second);
}
