using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.Relations.Maps.Assignments;

/// <summary>A consistent-hash ring with virtual positions and deterministic hashing.</summary>
/// <typeparam name="TNode">The node type.</typeparam>
public sealed class ConsistentHashRing<TNode>
    where TNode : class
{
    private readonly SortedDictionary<uint, TNode> _ring = [];
    private readonly int _virtualNodes;

    /// <summary>Builds a consistent hash ring with virtual nodes per member.</summary>
    /// <param name="virtualNodes">The number of virtual nodes per member, positive.</param>
    public ConsistentHashRing(int virtualNodes = 16)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(virtualNodes);
        _virtualNodes = virtualNodes;
    }

    /// <summary>The number of ring positions.</summary>
    public int PositionCount => _ring.Count;

    /// <summary>Adds a node at its virtual positions.</summary>
    /// <param name="node">The node.</param>
    public void Add(TNode node)
    {
        ArgumentNullException.ThrowIfNull(node);

        for (var index = 0; index < _virtualNodes; index++)
        {
            _ring[StableHash.Of($"{node}#{index}")] = node;
        }
    }

    /// <summary>Removes a node's virtual positions.</summary>
    /// <param name="node">The node.</param>
    public void Remove(TNode node)
    {
        ArgumentNullException.ThrowIfNull(node);

        for (var index = 0; index < _virtualNodes; index++)
        {
            _ring.Remove(StableHash.Of($"{node}#{index}"));
        }
    }

    /// <summary>Returns the node owning a key by clockwise ring lookup.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The owning node, or null when the ring is empty.</returns>
    public TNode? OwnerOf(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (_ring.Count == 0)
        {
            return null;
        }

        var hash = StableHash.Of(key);

        foreach (var pair in _ring)
        {
            if (pair.Key >= hash)
            {
                return pair.Value;
            }
        }

        return _ring.Values.First();
    }
}
