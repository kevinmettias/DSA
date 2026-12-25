namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// The three choices the three linked meldable heaps are, each a struct with no more state than its rule
// needs (Program Y, proof D). What they have in common is in TreeMeld; what is here is all that separates
// a leftist heap from a skew heap from a randomized one.
/// <summary>Descends right and swaps the children when the left one's rank is the smaller: a leftist heap.</summary>
/// <typeparam name="TElement">The element the nodes hold.</typeparam>
public readonly struct RankedMeld<TElement> : IMeldChoice<RankedMeldNode<TElement>, TElement>
{
    /// <inheritdoc/>
    public static RankedMeldNode<TElement> NodeOf(TElement value) => new(value);

    /// <inheritdoc/>
    public bool DescendsRight() => true;

    // The left spine is never the shorter, which bounds the right spine by the logarithm of the size and
    // makes every merge short in the worst case rather than on average. A missing child has rank 0.
    /// <inheritdoc/>
    public void Repair(RankedMeldNode<TElement> node)
    {
        if (RankOf(node.Left) < RankOf(node.Right))
        {
            (node.Left, node.Right) = (node.Right, node.Left);
        }

        node.Rank = RankOf(node.Right) + 1;
    }

    private static int RankOf(RankedMeldNode<TElement>? node) => node?.Rank ?? 0;
}

/// <summary>Descends right and always swaps the children: a skew heap, which stores no rank.</summary>
/// <typeparam name="TElement">The element the nodes hold.</typeparam>
public readonly struct SwappedMeld<TElement> : IMeldChoice<MeldNode<TElement>, TElement>
{
    /// <inheritdoc/>
    public static MeldNode<TElement> NodeOf(TElement value) => new(value);

    /// <inheritdoc/>
    public bool DescendsRight() => true;

    // The swap is the balance: it is paid for by the potential of the right spines rather than by anything
    // kept in a node, so the merge is short amortized and a single merge may be as long as the heap.
    /// <inheritdoc/>
    public void Repair(MeldNode<TElement> node) => (node.Left, node.Right) = (node.Right, node.Left);
}

/// <summary>Tosses a coin for the child and repairs nothing: a randomized meldable heap.</summary>
/// <typeparam name="TElement">The element the nodes hold.</typeparam>
/// <param name="seed">The coin's starting state; 0 is read as 1, which xorshift requires.</param>
public struct CoinMeld<TElement>(uint seed) : IMeldChoice<MeldNode<TElement>, TElement>
{
    /// <summary>The seed every heap starts from unless its caller names another.</summary>
    public const uint DefaultSeed = 1997;

    // The xorshift generator's shifts (Marsaglia's 13, 17, 5 triple for 32 bits).
    private const int FirstShift = 13;
    private const int SecondShift = 17;
    private const int ThirdShift = 5;

    private uint _state = seed == 0 ? DefaultSeed : seed;

    /// <inheritdoc/>
    public static MeldNode<TElement> NodeOf(TElement value) => new(value);

    // One flip: a 32-bit xorshift step, its lowest bit the side. It costs three shifts and three xors and
    // allocates nothing, where a seeded System.Random is the legacy generator, built per heap and slow to
    // draw from. Every path's expected length is the logarithm of the size whatever the sequence of
    // operations, because the choice is the coin's and not the caller's.
    //
    // The state is settled here and not only where the coin is made, because a struct's field
    // initializers do not run for its default value: a heap built without naming its choice holds a coin
    // of all zeros, and xorshift leaves zero as zero, so every flip of it would land on the same side.
    /// <inheritdoc/>
    public bool DescendsRight()
    {
        if (_state == 0)
        {
            _state = DefaultSeed;
        }

        _state ^= _state << FirstShift;
        _state ^= _state >> SecondShift;
        _state ^= _state << ThirdShift;

        return (_state & 1) != 0;
    }

    /// <inheritdoc/>
    public readonly void Repair(MeldNode<TElement> node)
    {
        // The coin has already balanced the tree; there is nothing to put right.
    }
}
