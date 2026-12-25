using DSAExperimentation.Values;

namespace DSAExperimentation.Products.Sequences.Deques;

// The block deque (program S; the chunked arm of IDeque, the layout of C++'s std::deque): items in fixed-size blocks
// reached through a map of block references, the items occupying one contiguous span of positions across the map, so
// either end grows into its neighbouring block and only the map - a block reference per BlockSize items - is ever
// copied, re-centred when an end runs out of room. Every operation is O(1) amortized, no item is moved once placed,
// and an emptied block is let go.
/// <summary>A double-ended queue of items in fixed-size blocks reached through a map.</summary>
/// <typeparam name="Element">The item type.</typeparam>
public sealed class BlockDeque<Element> : IDeque<Element>
{
    private const int BlockSize = 64;
    private const int InitialBlocks = 2;

    private Element[]?[] _map = new Element[InitialBlocks][];
    private int _start = InitialBlocks * BlockSize / AlgorithmConstants.HalvingFactor;

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <inheritdoc/>
    public void PushFront(Element item)
    {
        if (_start == 0)
        {
            Recentre();
        }

        _start--;
        Write(_start, item);
        Count++;
    }

    /// <inheritdoc/>
    public void PushBack(Element item)
    {
        if (_start + Count == _map.Length * BlockSize)
        {
            Recentre();
        }

        Write(_start + Count, item);
        Count++;
    }

    /// <inheritdoc/>
    public bool TryPeekFront(out Element item) => TryRead(_start, out item);

    /// <inheritdoc/>
    public bool TryPeekBack(out Element item) => TryRead(_start + Count - 1, out item);

    /// <inheritdoc/>
    public bool TryPopFront(out Element item)
    {
        if (!TryRead(_start, out item))
        {
            return false;
        }

        Clear(_start, _start + 1);
        _start++;
        Count--;

        return true;
    }

    /// <inheritdoc/>
    public bool TryPopBack(out Element item)
    {
        var back = _start + Count - 1;

        if (!TryRead(back, out item))
        {
            return false;
        }

        Clear(back, back - 1);
        Count--;

        return true;
    }

    // A map twice as large, the used blocks placed in its middle, so both ends have room again.
    private void Recentre()
    {
        var (firstBlock, lastBlock) = (_start / BlockSize, (_start + Math.Max(Count, 1) - 1) / BlockSize);
        var used = lastBlock - firstBlock + 1;
        var map = new Element[]?[_map.Length * AlgorithmConstants.HalvingFactor];
        var newFirst = (map.Length - used) / AlgorithmConstants.HalvingFactor;
        Array.Copy(_map, firstBlock, map, newFirst, used);
        _start += (newFirst - firstBlock) * BlockSize;
        _map = map;
    }

    // Places an item at a position, allocating its block on first use.
    private void Write(int position, Element item)
    {
        var block = _map[position / BlockSize] ??= new Element[BlockSize];
        block[position % BlockSize] = item;
    }

    // The item at a position, when the deque holds one.
    private bool TryRead(int position, out Element item)
    {
        if (Count == 0)
        {
            // presumption: allow -- item is only meaningful when this returns true, the TryGetValue out-parameter
            // contract every deque here mirrors.
            item = default!;

            return false;
        }

        item = _map[position / BlockSize]![position % BlockSize];

        return true;
    }

    // Lets go of a popped item, and of its block when the next item inward lives in another block or none is left.
    private void Clear(int position, int inward)
    {
        var block = position / BlockSize;
        _map[block]![position % BlockSize] = default!;

        if (Count == 1 || inward / BlockSize != block)
        {
            _map[block] = null;
        }
    }
}
