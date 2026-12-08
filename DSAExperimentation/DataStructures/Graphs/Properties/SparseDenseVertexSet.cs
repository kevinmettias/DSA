namespace DSAExperimentation.DataStructures.Graphs.Properties;

// The sparse-set representation of a dense vertex set (Briggs and Torczon, 1993; the review of cc92615f,
// item 4): two arrays over the universe's indexes and a count. The members' indexes sit packed in the
// first Count slots of the dense array, in the order they were added; the sparse array holds, for each
// index, where it sits in the dense one. A vertex is a member when its sparse slot points inside the
// packed prefix at a dense slot pointing back at it - so neither array needs clearing, before first use or
// between runs, and stale contents are harmless.
//
// It is one structure that touches the four representation questions together:
// - Buffers: the two arrays may be the caller's (caller-controlled storage); a garbage-filled array works.
// - Views: the members are readable in dense order (Count, MemberAt) without scanning the universe -
//   what DenseVertexSet and the packed set cannot give, since they must look at every slot.
// - Handles: a member's dense position is a stable handle while no member is removed; Remove moves the
//   last member into the hole, so positions are not stable across removal - stated, not hidden.
// - Layout: two ints per vertex of the universe, against DenseVertexSet's byte and the packed set's bit;
//   bought for O(1) Clear without generations and iteration over members only.
//
// Copies share the arrays but not the count: the count is a field of a reference holder, so copies
// threaded through a recursion share it too, as every vertex set's witnesses must.
/// <summary>A dense vertex set kept as a sparse set: O(1) membership, add, remove and clear, and iteration over members only.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TVertices">The dense universe that numbers the vertices.</typeparam>
public readonly struct SparseDenseVertexSet<TVertex, TVertices> : IVertexSet<TVertex>
    where TVertex : notnull
    where TVertices : struct, IDenseVertices<TVertex>
{
    private const string ArrayTooShortMessage = "Each array needs one slot per vertex of the universe.";

    private readonly TVertices _vertices;
    private readonly int[] _dense;
    private readonly int[] _sparse;
    private readonly Counter _count;

    /// <summary>Creates an empty set over a dense universe, allocating its two arrays.</summary>
    /// <param name="vertices">The universe whose indices number the set's slots.</param>
    public SparseDenseVertexSet(TVertices vertices)
        : this(vertices, new int[vertices.Count], new int[vertices.Count])
    {
    }

    /// <summary>
    /// Creates an empty set over a dense universe in two caller-owned arrays, whose contents need not be cleared.
    /// </summary>
    /// <param name="vertices">The universe whose indices number the set's slots.</param>
    /// <param name="dense">Holds the members' indexes, packed; at least one slot per vertex.</param>
    /// <param name="sparse">Holds each index's place in <paramref name="dense"/>; at least one slot per vertex.</param>
    /// <exception cref="ArgumentException">An array has fewer slots than the universe has vertices.</exception>
    public SparseDenseVertexSet(TVertices vertices, int[] dense, int[] sparse)
    {
        ArgumentNullException.ThrowIfNull(dense);
        ArgumentNullException.ThrowIfNull(sparse);

        if (dense.Length < vertices.Count || sparse.Length < vertices.Count)
        {
            throw new ArgumentException(ArrayTooShortMessage);
        }

        _vertices = vertices;
        _dense = dense;
        _sparse = sparse;
        _count = new Counter();
    }

    /// <summary>How many vertices the set holds.</summary>
    public int Count => _count.Value;

    /// <summary>Reads the member at a dense position, in the order members were added (a removal moves the last member into the hole).</summary>
    /// <param name="position">The position, from 0 below <see cref="Count"/>.</param>
    /// <returns>The member there.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="position"/> is not below <see cref="Count"/>.</exception>
    public TVertex MemberAt(int position)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)position, (uint)_count.Value, nameof(position));

        return _vertices.VertexAt(_dense[position]);
    }

    /// <summary>Decides whether a vertex is in the set.</summary>
    /// <param name="vertex">The vertex to look for, a member of the universe.</param>
    /// <returns>true when the vertex is in the set; otherwise false.</returns>
    public bool Contains(TVertex vertex) => IsMember(_vertices.IndexOf(vertex));

    /// <summary>Adds a vertex to the set.</summary>
    /// <param name="vertex">The vertex to add, a member of the universe.</param>
    /// <returns>true when the vertex was added; false when it was already in the set.</returns>
    public bool Add(TVertex vertex)
    {
        var index = _vertices.IndexOf(vertex);

        if (IsMember(index))
        {
            return false;
        }

        var position = _count.Value++;
        _dense[position] = index;
        _sparse[index] = position;
        return true;
    }

    /// <summary>Removes a vertex from the set, moving the last member into its place.</summary>
    /// <param name="vertex">The vertex to remove, a member of the universe.</param>
    /// <returns>true when the vertex was removed; false when it was not in the set.</returns>
    public bool Remove(TVertex vertex)
    {
        var index = _vertices.IndexOf(vertex);

        if (!IsMember(index))
        {
            return false;
        }

        var position = _sparse[index];
        var last = _dense[--_count.Value];
        _dense[position] = last;
        _sparse[last] = position;
        return true;
    }

    /// <summary>Empties the set in O(1): the arrays are left as they are, and their contents stop counting.</summary>
    public void Clear() => _count.Value = 0;

    // A member's sparse slot points inside the packed prefix at a dense slot that points back at it; any
    // other contents, stale or never written, fail one of the two tests.
    private bool IsMember(int index)
    {
        var position = _sparse[index];
        return (uint)position < (uint)_count.Value && _dense[position] == index;
    }

    // The count behind a reference, so copies of the struct share it as they share the arrays.
    private sealed class Counter
    {
        public int Value;
    }
}
