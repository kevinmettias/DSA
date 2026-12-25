namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

// Off by the square of a panel's width, except for a function that repeats over the whole range: there the
// errors of the panels cancel, and no rule is better.
/// <summary>The two ends, equally: right for lines.</summary>
public readonly struct TrapezoidRule : IQuadratureRule
{
    /// <inheritdoc/>
    public ReadOnlySpan<double> Nodes => [-1, 1];

    /// <inheritdoc/>
    public ReadOnlySpan<double> Weights => [1, 1];
}
