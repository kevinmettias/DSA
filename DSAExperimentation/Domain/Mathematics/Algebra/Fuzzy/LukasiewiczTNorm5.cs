namespace DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

/// <summary>The Łukasiewicz t-norm max(0, a + b - 4) on the five-valued truth lattice.</summary>
public readonly struct LukasiewiczTNorm5 : ITNorm<int>
{
    /// <inheritdoc/>
    public static int Top => 4;

    /// <inheritdoc/>
    public static int Identity => Top;

    /// <inheritdoc/>
    public static int Combine(int left, int right) => Math.Max(0, left + right - 4);
}
