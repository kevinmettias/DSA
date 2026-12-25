using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// There are only so many places, and what comes finds fewer of them free the more has come. An enzyme with its substrate,
// a stirred tank with its reactant and a gene with the protein that switches it off all follow this one curve.
/// <summary>The law of whatever fills a limited number of places.</summary>
public static class Saturation
{
    /// <summary>The share of the places that are taken.</summary>
    /// <typeparam name="TKind">The kind of what comes, such as a concentration.</typeparam>
    /// <param name="amount">How much there is.</param>
    /// <param name="half">How much takes half of the places.</param>
    /// <param name="cooperation">How many arrive together. With more than 1 the change from empty to full is steeper.</param>
    /// <returns>A share from 0 up to 1.</returns>
    public static double Share<TKind>(Quantity<TKind, double> amount, Quantity<TKind, double> half, double cooperation = 1.0)
        where TKind : IQuantityKind
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount.Value, nameof(amount));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(half.Value, nameof(half));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cooperation);

        // Divided by the amount, so that an amount that is far over the half does not overflow. Without any, nothing is taken.
        return 1.0 / (1.0 + Math.Pow(half / amount, cooperation));
    }

    /// <summary>How much takes half of the places when something else competes for them.</summary>
    /// <typeparam name="TKind">The kind of what comes.</typeparam>
    /// <typeparam name="TRival">The kind of what competes.</typeparam>
    /// <param name="half">How much takes half without the rival.</param>
    /// <param name="rival">How much of the rival there is.</param>
    /// <param name="rivalHalf">How much of the rival alone takes half.</param>
    /// <returns>The larger amount.</returns>
    public static Quantity<TKind, double> HalfAgainst<TKind, TRival>(
        Quantity<TKind, double> half, Quantity<TRival, double> rival, Quantity<TRival, double> rivalHalf)
        where TKind : IQuantityKind
        where TRival : IQuantityKind
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rivalHalf.Value, nameof(rivalHalf));

        return half * (1.0 + (rival / rivalHalf));
    }
}
