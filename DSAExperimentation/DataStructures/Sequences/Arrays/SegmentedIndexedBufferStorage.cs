namespace DSAExperimentation.DataStructures.Sequences.Arrays;

// The chunks behind SegmentedIndexedBuffer, shared by every copy of the buffer: a spine of fixed-size
// chunks, each allocated the first time the buffer reaches it and kept once allocated, so a buffer
// emptied and refilled reuses them. Growing the spine copies chunk references, never elements.
internal sealed class SegmentedIndexedBufferStorage<Element>(int chunkBits)
{
    private Element[][] _chunks = [];
    private int _allocated;

    public int Count { get; private set; }

    public Element Get(int index) => _chunks[index >> chunkBits][index & ((1 << chunkBits) - 1)];

    public void Set(int index, Element value) => _chunks[index >> chunkBits][index & ((1 << chunkBits) - 1)] = value;

    public void Add(Element value)
    {
        var chunk = Count >> chunkBits;

        if (chunk == _allocated)
        {
            AddChunk();
        }

        _chunks[chunk][Count & ((1 << chunkBits) - 1)] = value;
        Count++;
    }

    public void RemoveLast()
    {
        Count--;

        // presumption: allow -- the vacated slot is unreachable until refilled; clearing it only drops a
        // reference for the GC, not a correctness need.
        Set(Count, default!);
    }

    // The chunk holding an index, for the tests that check growth leaves earlier chunks where they were.
    internal Element[] ChunkAt(int index) => _chunks[index >> chunkBits];

    private void AddChunk()
    {
        if (_allocated == _chunks.Length)
        {
            Array.Resize(ref _chunks, Math.Max(1, _chunks.Length * 2));
        }

        _chunks[_allocated++] = new Element[1 << chunkBits];
    }
}
