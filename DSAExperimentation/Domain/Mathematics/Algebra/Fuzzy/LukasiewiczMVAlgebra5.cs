namespace DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

/// <summary>The five-element Łukasiewicz MV-algebra on {0,1,2,3,4} / 4.</summary>
public readonly struct LukasiewiczMVAlgebra5 : IMVAlgebra<int>
{
    /// <inheritdoc/>
    public static int Zero => 0;

    /// <inheritdoc/>
    public static int One => 4;

    /// <inheritdoc/>
    public static int Meet(int left, int right) => Math.Min(left, right);

    /// <inheritdoc/>
    public static int Join(int left, int right) => Math.Max(left, right);

    /// <inheritdoc/>
    public static int Negate(int value) => One - value;

    /// <inheritdoc/>
    public static int StrongJoin(int left, int right) => Math.Min(One, left + right);

    /// <inheritdoc/>
    public static int StrongMeet(int left, int right) => Math.Max(Zero, left + right - One);
}
