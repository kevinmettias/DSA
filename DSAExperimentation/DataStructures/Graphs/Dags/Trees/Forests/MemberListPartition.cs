using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Capabilities.Partitions;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The keyed partition with no forest at all (program S; the problem-minimal arm of IKeyedDisjointSets): each key
// names its representative directly and each representative keeps its members' list, and a union moves the
// smaller list into the larger, renaming its members - a find is one lookup, and since a key is moved only into a
// set at least twice its old one's size, it moves O(log n) times in all. Quick-find's trade over keys, with the
// small-to-large rule that keeps its unions from going quadratic.
/// <summary>Disjoint sets over keys, kept as member lists merged smaller into larger.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public sealed class MemberListPartition<TKey> : IKeyedDisjointSets<TKey>
    where TKey : notnull
{
    private readonly Dictionary<TKey, TKey> _representative;
    private readonly Dictionary<TKey, List<TKey>> _members;

    /// <inheritdoc/>
    public int Count => _representative.Count;

    /// <summary>Makes each distinct key a set of its own.</summary>
    /// <param name="keys">The universe; a key given twice is one key.</param>
    public MemberListPartition(IEnumerable<TKey> keys)
    {
        ArgumentNullException.ThrowIfNull(keys);
        _representative = [];
        _members = [];

        foreach (var key in keys)
        {
            if (_representative.TryAdd(key, key))
            {
                _members[key] = [key];
            }
        }
    }

    /// <inheritdoc/>
    public bool HasKey(TKey key) => _representative.ContainsKey(key);

    /// <inheritdoc/>
    public bool TryFind(TKey key, [MaybeNullWhen(false)] out TKey representative) => _representative.TryGetValue(key, out representative);

    /// <inheritdoc/>
    public bool TryUnion(TKey first, TKey second)
    {
        if (!_representative.TryGetValue(first, out var firstRepresentative) || !_representative.TryGetValue(second, out var secondRepresentative))
        {
            return false;
        }

        Merge(firstRepresentative, secondRepresentative);

        return true;
    }

    // The smaller set's members are renamed and appended to the larger's list; one set merged with itself is left.
    private void Merge(TKey firstRepresentative, TKey secondRepresentative)
    {
        if (_representative.Comparer.Equals(firstRepresentative, secondRepresentative))
        {
            return;
        }

        if (_members[firstRepresentative].Count >= _members[secondRepresentative].Count)
        {
            MoveInto(firstRepresentative, secondRepresentative);
        }
        else
        {
            MoveInto(secondRepresentative, firstRepresentative);
        }
    }

    // Renames every member of the moved set and appends them to the kept set's list.
    private void MoveInto(TKey kept, TKey moved)
    {
        var movedMembers = _members[moved];

        foreach (var member in movedMembers)
        {
            _representative[member] = kept;
        }

        _members[kept].AddRange(movedMembers);
        _members.Remove(moved);
    }

    /// <inheritdoc/>
    public bool IsConnected(TKey first, TKey second) =>
        _representative.TryGetValue(first, out var firstRepresentative)
        && _representative.TryGetValue(second, out var secondRepresentative)
        && _representative.Comparer.Equals(firstRepresentative, secondRepresentative);
}
