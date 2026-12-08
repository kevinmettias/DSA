namespace DSAExperimentation.DataStructures.Sequences.Arrays;

// The buffer that grows by segments (program B, B3): elements in fixed-size chunks of 2^k, an index split
// into its chunk (the high bits) and its offset (the low k bits). Growth allocates the next chunk and
// moves no element, where GrowableIndexedBuffer doubles one array and copies every element into it - so
// an element stays in the chunk it was written to for the buffer's life, appending is O(1) in the worst
// case rather than amortized, and a large buffer never needs one contiguous block. The price is a shift,
// a mask and a second array read per access, and up to one chunk of slack.
//
// It is IIndexedBuffer's third witness, beside the fixed and the doubling ones, so anything taking a
// buffer as a type argument - DaryHeap, BoundedStack - runs over it unchanged. Copies share the chunks;
// chunks once allocated are kept, so a buffer emptied and refilled allocates nothing more. The default
// value holds no chunks and throws on first use; build one with new().
/// <summary>An indexed buffer that grows by fixed-size chunks, never moving an element it holds.</summary>
/// <typeparam name="Element">The element type stored.</typeparam>
public readonly struct SegmentedIndexedBuffer<Element> : IIndexedBuffer<Element>
{
    // 2^8 elements a chunk unless the caller chooses.
    private const int DefaultChunkBits = 8;

    // A chunk of 2^30 elements is past any array this would sensibly allocate.
    private const int MostChunkBits = 30;

    private readonly SegmentedIndexedBufferStorage<Element> _storage;

    /// <summary>Creates an empty buffer of 256-element chunks.</summary>
    public SegmentedIndexedBuffer()
        : this(DefaultChunkBits)
    {
    }

    /// <summary>Creates an empty buffer whose chunks hold 2^<paramref name="chunkBits"/> elements.</summary>
    /// <param name="chunkBits">The chunk size's base-2 logarithm, from 0 (one element a chunk) to 30.</param>
    /// <exception cref="ArgumentOutOfRangeException">The logarithm is negative or above 30.</exception>
    public SegmentedIndexedBuffer(int chunkBits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(chunkBits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(chunkBits, MostChunkBits);
        _storage = new SegmentedIndexedBufferStorage<Element>(chunkBits);
    }

    /// <inheritdoc/>
    public int Count => _storage.Count;

    // The chunk holding an index, for the tests that check growth moves nothing.
    internal Element[] ChunkAt(int index) => _storage.ChunkAt(index);

    /// <inheritdoc/>
    public Element Get(int index) => _storage.Get(index);

    /// <inheritdoc/>
    public void Set(int index, Element value) => _storage.Set(index, value);

    /// <inheritdoc/>
    public void Add(Element value) => _storage.Add(value);

    /// <inheritdoc/>
    public void RemoveLast() => _storage.RemoveLast();
}
