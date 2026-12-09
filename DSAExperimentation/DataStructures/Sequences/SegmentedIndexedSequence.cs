namespace DSAExperimentation.DataStructures.Sequences;

// A mutable random-access sequence in fixed-size segments (program S; the chunked arm of IMutableRandomAccessSequence):
// the elements in blocks of a power-of-two size, an index split by a shift and a mask into its block and its place in
// the block - two array reads where a flat array takes one, in exchange for never needing one contiguous allocation as
// large as the whole sequence. The segments are shared by every copy of this struct, as the contract's aliasing law
// asks.
/// <summary>A mutable random-access sequence stored in fixed-size segments.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public readonly struct SegmentedIndexedSequence<Element> : IMutableRandomAccessSequence<Element>
{
    private const int Shift = 10;
    private const int SegmentSize = 1 << Shift;
    private const int Mask = SegmentSize - 1;

    private readonly Element[][] _segments;

    /// <inheritdoc/>
    public int Length { get; }

    /// <summary>Copies the elements into segments.</summary>
    /// <param name="items">The elements, in index order.</param>
    public SegmentedIndexedSequence(IReadOnlyList<Element> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        Length = items.Count;
        _segments = new Element[(Length + Mask) >> Shift][];

        for (var segment = 0; segment < _segments.Length; segment++)
        {
            var start = segment << Shift;
            var size = Math.Min(SegmentSize, Length - start);
            _segments[segment] = [.. items.Skip(start).Take(size)];
        }
    }

    /// <inheritdoc/>
    public Element Get(int index)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, (uint)Length, nameof(index));

        return _segments[index >> Shift][index & Mask];
    }

    /// <inheritdoc/>
    public void Set(int index, Element value)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, (uint)Length, nameof(index));
        _segments[index >> Shift][index & Mask] = value;
    }
}
