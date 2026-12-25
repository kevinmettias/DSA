using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.Relations.Maps.Assignments;

/// <summary>A Maglev-style minimal-disruption lookup table built from per-node permutations.</summary>
public sealed class MaglevHasher
{
    private readonly string[] _table;
    private readonly IReadOnlyList<string> _nodes;

    /// <summary>Builds the lookup table for the supplied nodes and table size.</summary>
    /// <param name="nodes">The backend node names.</param>
    /// <param name="tableSize">The prime lookup table size, at least 2.</param>
    public MaglevHasher(IReadOnlyList<string> nodes, int tableSize = 65537)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        if (nodes.Count == 0)
        {
            throw new ArgumentException("At least one node is required.", nameof(nodes));
        }

        if (tableSize < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(tableSize));
        }

        _nodes = [.. nodes.Distinct(StringComparer.Ordinal)];
        _table = new string[tableSize];
        var preferred = new int[_nodes.Count];
        var skips = new int[_nodes.Count];
        for (var index = 0; index < _nodes.Count; index++)
        {
            preferred[index] = (int)(StableHash.Of(_nodes[index]) % (ulong)tableSize);
            skips[index] = (int)(StableHash.Of(_nodes[index] + "#skip") % (ulong)(tableSize - 1)) + 1;
        }

        var filled = 0;
        while (filled < tableSize)
        {
            for (var nodeIndex = 0; nodeIndex < _nodes.Count && filled < tableSize; nodeIndex++)
            {
                while (_table[preferred[nodeIndex]] is not null)
                {
                    preferred[nodeIndex] = (int)(((long)preferred[nodeIndex] + skips[nodeIndex]) % tableSize);
                }

                _table[preferred[nodeIndex]] = _nodes[nodeIndex];
                filled++;
            }
        }
    }

    /// <summary>The lookup table size.</summary>
    public int TableSize => _table.Length;

    /// <summary>The lookup table entries.</summary>
    public IReadOnlyList<string> Table => _table;

    /// <summary>Looks up the owning node for a key.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The selected node.</returns>
    public string Lookup(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return _table[(int)(StableHash.Of(key) % (ulong)_table.Length)];
    }
}
