namespace DSAExperimentation.Relations.Joins.Stretches;

// A stretch from place i to place j has j - i steps. In a semiring that extends by adding, that is the product of -i and j.
/// <summary>A stretch is worth its length: with the maximum the longest stretch, with the minimum the shortest.</summary>
public readonly struct LengthInSteps : IStretchWorth<int>
{
    /// <inheritdoc/>
    public int From(int place) => -place;

    /// <inheritdoc/>
    public int To(int place) => place;
}
