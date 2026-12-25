namespace DSAExperimentation.Transitions.VectorFields.RungeKutta;

/// <summary>Euler's method: straight on from where the step begins.</summary>
public readonly struct EulerTableau : IButcherTableau
{
    /// <inheritdoc/>
    public static int Order => 1;

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Times => [0];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Shares => [];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Weights => [1];

    /// <inheritdoc/>
    public static bool EndsWhereTheNextBegins => false;
}
