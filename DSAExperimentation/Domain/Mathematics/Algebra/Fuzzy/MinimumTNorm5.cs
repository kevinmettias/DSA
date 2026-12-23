namespace DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

/// <summary>The minimum t-norm on the five-valued truth lattice 0..4.</summary>
public readonly struct MinimumTNorm5 : ITNorm<int>
{
    /// <inheritdoc/>
    public static int Top => 4;

    /// <inheritdoc/>
    public static int Identity => Top;

    /// <inheritdoc/>
    public static int Combine(int left, int right) => Math.Min(left, right);
}
