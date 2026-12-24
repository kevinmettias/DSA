namespace DSAExperimentation.DataStructures.Sequences.Circular;

// A fixed bound: the buffer holds at most Capacity elements and refuses a push beyond them. The bound is kept less one, so
// the default value of the type is the least one, and not a buffer that refuses everything.
/// <summary>The capacity of a buffer that holds at most a fixed number of elements.</summary>
public readonly struct BoundedCapacity : IBufferCapacity
{
    private readonly int _capacityLessOne;

    /// <summary>The most elements the buffer may hold; 1 by default.</summary>
    public int Capacity => _capacityLessOne + 1;

    /// <summary>Creates a bound of <paramref name="capacity"/> elements.</summary>
    /// <param name="capacity">The most elements the buffer may hold, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1.</exception>
    public BoundedCapacity(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        _capacityLessOne = capacity - 1;
    }

    public bool IsFullAt(int count) => count > _capacityLessOne;
}
