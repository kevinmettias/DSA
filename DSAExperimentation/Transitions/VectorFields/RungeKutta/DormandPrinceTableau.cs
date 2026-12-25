namespace DSAExperimentation.Transitions.VectorFields.RungeKutta;

// The numbers were chosen to make the error of the answer of order 5 small, since that is the one kept, and not
// that of the one of order 4, which only measures it.
/// <summary>Dormand and Prince's method of 1980, of order 5 with one of order 4 inside: the usual choice.</summary>
public readonly struct DormandPrinceTableau : IEmbeddedTableau
{
    /// <inheritdoc/>
    public static int Order => 5;

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Times => [0, 1.0 / 5, 3.0 / 10, 4.0 / 5, 8.0 / 9, 1, 1];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Shares =>
    [
        1.0 / 5,
        3.0 / 40, 9.0 / 40,
        44.0 / 45, -56.0 / 15, 32.0 / 9,
        19372.0 / 6561, -25360.0 / 2187, 64448.0 / 6561, -212.0 / 729,
        9017.0 / 3168, -355.0 / 33, 46732.0 / 5247, 49.0 / 176, -5103.0 / 18656,
        35.0 / 384, 0, 500.0 / 1113, 125.0 / 192, -2187.0 / 6784, 11.0 / 84,
    ];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> Weights => [35.0 / 384, 0, 500.0 / 1113, 125.0 / 192, -2187.0 / 6784, 11.0 / 84, 0];

    /// <inheritdoc/>
    public static ReadOnlySpan<double> ErrorWeights =>
        [71.0 / 57600, 0, -71.0 / 16695, 71.0 / 1920, -17253.0 / 339200, 22.0 / 525, -1.0 / 40];

    /// <inheritdoc/>
    public static bool EndsWhereTheNextBegins => true;
}
