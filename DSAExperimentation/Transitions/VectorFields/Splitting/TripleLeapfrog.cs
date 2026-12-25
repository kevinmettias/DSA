namespace DSAExperimentation.Transitions.VectorFields.Splitting;

// Forest and Ruth (1990), Yoshida (1990): a leap, a longer one back, and a leap, of such lengths that the errors
// of the third power cancel. Any order can be had that way, and each needs a step back.
/// <summary>Three leaps, the middle one backwards, for the fourth order.</summary>
public readonly struct TripleLeapfrog : ISplitting
{
    // 1/(2 - ∛2), and 1 less two of them.
    private const double Outer = 1.3512071919596578;
    private const double Inner = 1 - (2 * Outer);

    /// <inheritdoc/>
    public static int Order => 4;

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Drifts => [Outer / 2, (Outer + Inner) / 2, (Outer + Inner) / 2, Outer / 2];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Kicks => [Outer, Inner, Outer, 0];
}
