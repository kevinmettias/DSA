namespace DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

/// <summary>The Boolean product t-norm on the two-valued truth lattice 0..1.</summary>
public readonly struct ProductTNorm2 : ITNorm<int>
{
    /// <inheritdoc/>
    public static int Top => 1;

    /// <inheritdoc/>
    public static int Identity => Top;

    /// <inheritdoc/>
    public static int Combine(int left, int right) => left * right;
}
