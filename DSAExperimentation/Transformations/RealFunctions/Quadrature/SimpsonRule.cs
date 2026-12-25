namespace DSAExperimentation.Transformations.RealFunctions.Quadrature;

/// <summary>The two ends and four times the middle: right for cubics.</summary>
public readonly struct SimpsonRule : INestedQuadratureRule
{
    /// <inheritdoc/>
    public ReadOnlySpan<double> Nodes => [-1, 0, 1];

    /// <inheritdoc/>
    public ReadOnlySpan<double> Weights => [1.0 / 3, 4.0 / 3, 1.0 / 3];

    /// <inheritdoc/>
    public ReadOnlySpan<double> CoarseWeights => [1, 0, 1];
}
