using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// PrimeField reduces after each of its operations, so taking away a multiple would reduce three times. Here the product and
// the sum are reduced together: with m - t in place of -t they add up to at most m(m - 1) + (m - 1) = m² - 1, which fits
// a long for every modulus IModulus allows.
/// <summary>Elimination in the residues 0 to p - 1 modulo a prime p.</summary>
/// <typeparam name="TModulus">The prime.</typeparam>
public readonly struct ResidueArithmetic<TModulus> : IEliminationArithmetic<long>
    where TModulus : struct, IPrimeModulus
{
    /// <inheritdoc/>
    public static long Zero => 0;

    /// <inheritdoc/>
    public static long One => 1;

    /// <inheritdoc/>
    public static bool IsZero(long value) => value == 0;

    /// <inheritdoc/>
    public static long DivisorFrom(long pivot) => ModularInverse.ByFermat<TModulus>(pivot);

    /// <inheritdoc/>
    public static long Divide(long value, long divisor) => value * divisor % TModulus.Value;

    /// <inheritdoc/>
    public static long TakeAway(long value, long times, long other) => (value + ((TModulus.Value - times) * other)) % TModulus.Value;
}
