using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.Algorithms.Networking;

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

/// <summary>Rendezvous (highest-random-weight) hashing over candidate nodes.</summary>
public static class RendezvousHashing
{
    /// <summary>Selects the node with the highest deterministic hash score for the key.</summary>
    /// <param name="key">The key.</param>
    /// <param name="nodes">The candidate nodes.</param>
    /// <returns>The selected node, or null when no nodes are supplied.</returns>
    public static TNode? Select<TNode>(string key, IReadOnlyList<TNode> nodes)
        where TNode : notnull
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(nodes);
        if (nodes.Count == 0)
        {
            return default;
        }

        var bestNode = nodes[0];
        var bestScore = Score(key, bestNode.ToString() ?? string.Empty);
        for (var index = 1; index < nodes.Count; index++)
        {
            var score = Score(key, nodes[index].ToString() ?? string.Empty);
            if (score > bestScore)
            {
                bestScore = score;
                bestNode = nodes[index];
            }
        }

        return bestNode;
    }

    private static ulong Score(string key, string node) =>
        StableHash.Of($"{key}#{node}");
}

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
        var next = new int[_nodes.Count];
        var offsets = new int[_nodes.Count];
        var skips = new int[_nodes.Count];
        for (var index = 0; index < _nodes.Count; index++)
        {
            offsets[index] = (int)(StableHash.Of(_nodes[index]) % (ulong)tableSize);
            skips[index] = (int)(StableHash.Of(_nodes[index] + "#skip") % (ulong)(tableSize - 1)) + 1;
        }

        var filled = 0;
        while (filled < tableSize)
        {
            for (var nodeIndex = 0; nodeIndex < _nodes.Count && filled < tableSize; nodeIndex++)
            {
                var candidate = (offsets[nodeIndex] + (next[nodeIndex] * skips[nodeIndex])) % tableSize;
                while (_table[candidate] is not null)
                {
                    next[nodeIndex]++;
                    candidate = (offsets[nodeIndex] + (next[nodeIndex] * skips[nodeIndex])) % tableSize;
                }

                _table[candidate] = _nodes[nodeIndex];
                next[nodeIndex]++;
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

/// <summary>Selective-repeat sender simulation over an acknowledgment oracle.</summary>
public static class SelectiveRepeat
{
    /// <summary>Simulates selective retransmission of only unacknowledged in-window frames.</summary>
    /// <param name="totalFrames">The number of frames to deliver.</param>
    /// <param name="windowSize">The sender window size.</param>
    /// <param name="acknowledged">Whether a frame attempt arrives.</param>
    /// <returns>The number of transmissions attempted.</returns>
    public static int Simulate(int totalFrames, int windowSize, Func<int, int, bool> acknowledged)
    {
        ArgumentNullException.ThrowIfNull(acknowledged);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(totalFrames);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(windowSize);
        var attempts = new int[totalFrames];
        var received = new bool[totalFrames];
        var baseFrame = 0;
        var transmissions = 0;

        while (baseFrame < totalFrames)
        {
            var upper = Math.Min(totalFrames, baseFrame + windowSize);
            for (var frame = baseFrame; frame < upper; frame++)
            {
                if (received[frame])
                {
                    continue;
                }

                attempts[frame]++;
                transmissions++;
                if (acknowledged(frame, attempts[frame]))
                {
                    received[frame] = true;
                }
            }

            while (baseFrame < totalFrames && received[baseFrame])
            {
                baseFrame++;
            }
        }

        return transmissions;
    }
}

/// <summary>CRC-32 (IEEE reflected polynomial) over bytes and text.</summary>
public static class Crc32
{
    /// <summary>Computes the standard CRC-32 checksum.</summary>
    /// <param name="data">The bytes.</param>
    /// <returns>The unsigned 32-bit checksum.</returns>
    public static uint Compute(ReadOnlySpan<byte> data)
    {
        var crc = 0xFFFFFFFFu;

        foreach (var value in data)
        {
            crc ^= value;

            for (var bit = 0; bit < 8; bit++)
            {
                crc = (crc & 1u) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
            }
        }

        return ~crc;
    }

    /// <summary>Computes CRC-32 over UTF-8 text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The checksum.</returns>
    public static uint Compute(string text) => Compute(System.Text.Encoding.UTF8.GetBytes(text));
}

/// <summary>An IPv4 CIDR block.</summary>
/// <param name="Network">The network address as an unsigned integer.</param>
/// <param name="PrefixLength">The prefix length 0..32.</param>
public readonly record struct CidrBlock(uint Network, int PrefixLength)
{
    /// <summary>Parses dotted IPv4/prefix notation.</summary>
    /// <param name="notation">The CIDR text.</param>
    /// <returns>The block.</returns>
    public static CidrBlock Parse(string notation)
    {
        ArgumentNullException.ThrowIfNull(notation);
        var parts = notation.Split('/');

        if (parts.Length != 2 || !int.TryParse(parts[1], out var prefix) || prefix < 0 || prefix > 32)
        {
            throw new FormatException("Expected IPv4/prefix notation.");
        }

        var address = ParseAddress(parts[0]);
        var mask = prefix == 0 ? 0u : 0xFFFFFFFFu << (32 - prefix);
        return new CidrBlock(address & mask, prefix);
    }

    /// <summary>The subnet mask.</summary>
    public uint Mask => PrefixLength == 0 ? 0u : 0xFFFFFFFFu << (32 - PrefixLength);

    /// <summary>The broadcast address.</summary>
    public uint Broadcast => Network | ~Mask;

    /// <summary>Tests whether an IPv4 address lies in the block.</summary>
    /// <param name="address">The address as an unsigned integer.</param>
    /// <returns>True when contained.</returns>
    public bool Contains(uint address) => (address & Mask) == Network;

    /// <summary>Tests whether a dotted IPv4 address lies in the block.</summary>
    /// <param name="address">The dotted address.</param>
    /// <returns>True when contained.</returns>
    public bool Contains(string address) => Contains(ParseAddress(address));

    /// <summary>Parses dotted IPv4 notation into a 32-bit address.</summary>
    /// <param name="address">The dotted text.</param>
    /// <returns>The address.</returns>
    public static uint ParseAddress(string address)
    {
        ArgumentNullException.ThrowIfNull(address);
        var parts = address.Split('.');

        if (parts.Length != 4)
        {
            throw new FormatException("Expected dotted IPv4 notation.");
        }

        uint result = 0;

        foreach (var part in parts)
        {
            if (!byte.TryParse(part, out var octet))
            {
                throw new FormatException("Invalid IPv4 octet.");
            }

            result = (result << 8) | octet;
        }

        return result;
    }
}

/// <summary>A Go-Back-N sliding-window sender simulator over an acknowledgment oracle.</summary>
public static class SlidingWindow
{
    /// <summary>Simulates reliable delivery with window-bounded transmissions and retransmissions on loss.</summary>
    /// <param name="totalFrames">The number of frames to deliver.</param>
    /// <param name="windowSize">The sender window size.</param>
    /// <param name="acknowledged">Whether a frame arrives on its first transmission.</param>
    /// <returns>The number of transmissions attempted.</returns>
    public static int Simulate(int totalFrames, int windowSize, Func<int, int, bool> acknowledged)
    {
        ArgumentNullException.ThrowIfNull(acknowledged);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(totalFrames);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(windowSize);
        var attempts = new int[totalFrames];
        var baseFrame = 0;
        var nextFrame = 0;
        var transmissions = 0;

        while (baseFrame < totalFrames)
        {
            while (nextFrame < totalFrames && nextFrame < baseFrame + windowSize)
            {
                attempts[nextFrame]++;
                transmissions++;
                nextFrame++;
            }

            if (acknowledged(baseFrame, attempts[baseFrame]))
            {
                baseFrame++;
            }
            else
            {
                nextFrame = baseFrame;
            }
        }

        return transmissions;
    }
}
