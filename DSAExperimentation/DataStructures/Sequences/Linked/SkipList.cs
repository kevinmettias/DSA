using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.DataStructures.Sequences.Linked;

// An ordered set that is not a tree (program S, R5): the members in a sorted linked list, each node also
// standing in a random number of express lanes above it - a node reaches level k + 1 with probability one
// half from level k - so a search runs right along the top lane and drops a lane whenever the next node
// would overshoot, O(log n) expected. It is the realization the ordered-set page names beside the balanced
// search trees: the same contracts, IOrderedSet and IRemovableOrderedSet, and the same contract suite, with
// no rotation, no balance field and no parent, the balance coming from the random heights instead. A
// search tree bounds height by restructuring after each update; a skip list never restructures, and its
// expected bound holds for any order of updates because the heights do not depend on the values.
//
// The order is a comparer object, as the treap's is, and the heights come from the Random the caller
// supplies, so a run is reproducible from its seed.
/// <summary>A sorted set over a linked list with random express lanes, searched in expected O(log n).</summary>
/// <typeparam name="TValue">The member type.</typeparam>
public sealed class SkipList<TValue> : IRemovableOrderedSet<TValue>
{
    // Lanes above the base list; 2^32 members would be needed before a taller tower helped.
    private const int MaxLevel = 32;

    // A tower grows one lane on each flip of a fair coin that comes up heads.
    private const int CoinSides = 2;

    private readonly IComparer<TValue> _comparer;
    private readonly Random _random;

    // The head stands in every lane and holds no member.
    private readonly SkipListNode<TValue> _head = new(default!, MaxLevel);

    // Each lane's last node before the place an update works at, reused by every update.
    private readonly SkipListNode<TValue>[] _before = new SkipListNode<TValue>[MaxLevel];

    // How many lanes hold a member, at least 1 so the base list is always searched.
    private int _levels = 1;

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <summary>Creates an empty set ordered by the member type's default comparer.</summary>
    /// <param name="random">The source of the nodes' heights.</param>
    public SkipList(Random random)
        : this(Comparer<TValue>.Default, random)
    {
    }

    /// <summary>Creates an empty set ordered by a comparer.</summary>
    /// <param name="comparer">The strict total order on the members.</param>
    /// <param name="random">The source of the nodes' heights.</param>
    /// <exception cref="ArgumentNullException"><paramref name="comparer"/> or <paramref name="random"/> is null.</exception>
    public SkipList(IComparer<TValue> comparer, Random random)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        ArgumentNullException.ThrowIfNull(random);
        _comparer = comparer;
        _random = random;
    }

    /// <inheritdoc/>
    public void Insert(TValue value)
    {
        if (FindBefore(value) is not null)
        {
            return;
        }

        Link(new SkipListNode<TValue>(value, RandomHeight()));
        Count++;
    }

    // Splices a new node into every lane it stands in, after the nodes FindBefore left in _before; lanes no
    // member reached before start at the head.
    private void Link(SkipListNode<TValue> node)
    {
        var height = node.Next.Length;

        for (var level = _levels; level < height; level++)
        {
            _before[level] = _head;
        }

        _levels = Math.Max(_levels, height);

        for (var level = 0; level < height; level++)
        {
            node.Next[level] = _before[level].Next[level];
            _before[level].Next[level] = node;
        }
    }

    // A height of 1 plus one more lane for each fair coin that lands heads, at most MaxLevel.
    private int RandomHeight()
    {
        var height = 1;

        while (height < MaxLevel && _random.Next(CoinSides) == 0)
        {
            height++;
        }

        return height;
    }

    /// <inheritdoc/>
    public bool Has(TValue value)
    {
        var node = _head;

        for (var level = _levels - 1; level >= 0; level--)
        {
            node = LastBefore(node, level, value);
        }

        return IsMember(node.Next[0], value);
    }

    /// <inheritdoc/>
    public bool TryDelete(TValue value)
    {
        var found = FindBefore(value);

        if (found is null)
        {
            return false;
        }

        for (var level = 0; level < found.Next.Length; level++)
        {
            _before[level].Next[level] = found.Next[level];
        }

        while (_levels > 1 && _head.Next[_levels - 1] is null)
        {
            _levels--;
        }

        Count--;
        return true;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value)
    {
        var first = _head.Next[0];

        if (first is null)
        {
            // presumption: allow -- value is meaningful only when this returns true, the TryGet contract.
            value = default!;
            return false;
        }

        value = first.Value;
        return true;
    }

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value)
    {
        var node = _head;

        for (var level = _levels - 1; level >= 0; level--)
        {
            while (node.Next[level] is { } next)
            {
                node = next;
            }
        }

        if (node == _head)
        {
            // presumption: allow -- value is meaningful only when this returns true, the TryGet contract.
            value = default!;
            return false;
        }

        value = node.Value;
        return true;
    }

    // Fills _before with each lane's last node before the value and returns the member equal to it, if any.
    private SkipListNode<TValue>? FindBefore(TValue value)
    {
        var node = _head;

        for (var level = _levels - 1; level >= 0; level--)
        {
            node = LastBefore(node, level, value);
            _before[level] = node;
        }

        var next = node.Next[0];
        var isMember = IsMember(next, value);

        return isMember ? next : null;
    }

    // Runs right along one lane from a node while the next node's member is less than the value.
    private SkipListNode<TValue> LastBefore(SkipListNode<TValue> node, int level, TValue value)
    {
        while (node.Next[level] is { } next && _comparer.Compare(next.Value, value) < 0)
        {
            node = next;
        }

        return node;
    }

    // Whether a node is present and holds a member equal to the value under the order.
    private bool IsMember(SkipListNode<TValue>? node, TValue value) => node is not null && _comparer.Compare(node.Value, value) == 0;
}
