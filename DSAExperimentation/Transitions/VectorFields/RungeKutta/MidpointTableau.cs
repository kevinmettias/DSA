namespace DSAExperimentation.Transitions.VectorFields.RungeKutta;

/// <summary>The velocity halfway, for the whole step.</summary>
public readonly struct MidpointTableau : IButcherTableau
{
    /// <inheritdoc/>
    public static int Order => 2;

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Times => [0, 0.5];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Shares => [0.5];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Weights => [0, 1];

    /// <inheritdoc/>
    public static bool EndsWhereTheNextBegins => false;
}
