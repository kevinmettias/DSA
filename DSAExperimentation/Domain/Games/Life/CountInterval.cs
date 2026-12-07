namespace DSAExperimentation.Domain.Games.Life;

// The live-neighbor counts from Low to High, both included, at which a Larger than Life rule brings a
// cell to life or keeps it alive; when Low passes High the interval holds no count.
/// <summary>An interval of live-neighbor counts, both ends included.</summary>
/// <param name="Low">The smallest count in the interval.</param>
/// <param name="High">The largest count in the interval.</param>
public readonly record struct CountInterval(int Low, int High)
{
    /// <summary>Says whether a count lies in the interval.</summary>
    /// <param name="count">A number of live neighbors.</param>
    /// <returns>Whether it lies from Low to High.</returns>
    public bool Contains(int count) => Low <= count && count <= High;
}
