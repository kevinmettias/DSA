namespace DSAExperimentation.Values.Quantities;

// A measured value is not a law and not a definition: the next measurement changes it. The uncertainty travels with the
// value, so a computation that rests on one can say how far its answer is known.
/// <summary>A quantity known from measurement.</summary>
/// <typeparam name="TKind">What was measured.</typeparam>
/// <param name="Quantity">The best value.</param>
/// <param name="RelativeUncertainty">One standard deviation as a share of the value.</param>
public readonly record struct Measured<TKind>(Quantity<TKind, double> Quantity, double RelativeUncertainty)
    where TKind : IQuantityKind
{
    /// <summary>Whether another value lies within a number of standard deviations.</summary>
    /// <param name="other">The other value.</param>
    /// <param name="deviations">How many standard deviations to allow.</param>
    /// <returns>True when the difference could be the uncertainty of this measurement.</returns>
    public bool Allows(Quantity<TKind, double> other, double deviations = 2.0) =>
        Math.Abs((other / Quantity) - 1.0) <= deviations * RelativeUncertainty;
}
