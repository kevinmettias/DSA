namespace DSAExperimentation.Relations.Graphs.Lines;

/// <summary>Steps of given lengths that are all worth the same, wherever they are taken.</summary>
/// <typeparam name="TValue">The weight type.</typeparam>
/// <param name="lengths">The lengths, each at least 1, the shortest first.</param>
/// <param name="weight">What each step is worth.</param>
public readonly struct EquallyWorthSteps<TValue>(int[] lengths, TValue weight) : IListedSteps<TValue>
{
    /// <inheritdoc/>
    public int Count => lengths.Length;

    /// <inheritdoc/>
    public int LengthOf(int step) => lengths[step];

    /// <inheritdoc/>
    public TValue Of(int place, int step) => weight;
}
