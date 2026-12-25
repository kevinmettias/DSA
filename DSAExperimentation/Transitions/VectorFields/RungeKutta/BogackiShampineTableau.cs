namespace DSAExperimentation.Transitions.VectorFields.RungeKutta;

/// <summary>Bogacki and Shampine's method of 1989, of order 3 with one of order 2 inside: for rough answers.</summary>
public readonly struct BogackiShampineTableau : IEmbeddedTableau
{
    /// <inheritdoc/>
    public static int Order => 3;

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Times => [0, 0.5, 0.75, 1];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Shares =>
    [
        0.5,
        0, 0.75,
        2.0 / 9, 1.0 / 3, 4.0 / 9,
    ];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Weights => [2.0 / 9, 1.0 / 3, 4.0 / 9, 0];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> ErrorWeights => [-5.0 / 72, 1.0 / 12, 1.0 / 9, -1.0 / 8];

    /// <inheritdoc/>
    public static bool EndsWhereTheNextBegins => true;
}
