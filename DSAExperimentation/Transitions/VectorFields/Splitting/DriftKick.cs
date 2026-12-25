namespace DSAExperimentation.Transitions.VectorFields.Splitting;

/// <summary>One drift and one kick.</summary>
public readonly struct DriftKick : ISplitting
{
    /// <inheritdoc/>
    public static int Order => 1;

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Drifts => [1];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Kicks => [1];
}
