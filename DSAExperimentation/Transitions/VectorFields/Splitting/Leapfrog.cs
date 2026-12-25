namespace DSAExperimentation.Transitions.VectorFields.Splitting;

/// <summary>Half a drift, a kick, and half a drift: the same backwards, which is what gains the second order. Verlet's method.</summary>
public readonly struct Leapfrog : ISplitting
{
    /// <inheritdoc/>
    public static int Order => 2;

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Drifts => [0.5, 0.5];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Kicks => [1, 0];
}
