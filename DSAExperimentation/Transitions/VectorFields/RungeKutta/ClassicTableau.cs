namespace DSAExperimentation.Transitions.VectorFields.RungeKutta;

/// <summary>Kutta's method of 1901, the one most meant by the name: Simpson's rule for a field.</summary>
public readonly struct ClassicTableau : IButcherTableau
{
    /// <inheritdoc/>
    public static int Order => 4;

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Times => [0, 0.5, 0.5, 1];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Shares =>
    [
        0.5,
        0, 0.5,
        0, 0, 1,
    ];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Weights => [1.0 / 6, 1.0 / 3, 1.0 / 3, 1.0 / 6];

    /// <inheritdoc/>
    public static bool EndsWhereTheNextBegins => false;
}
