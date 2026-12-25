using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Domain.Science.Laws;

// What is lost in each step is a fixed share of what is left. That is all that radioactive nuclei, a drug in the blood, a
// reaction with one reactant, organic matter in a river, reactants along a pipe and light in a filter have in common, and
// it is enough to give all of them this formula. The rate is for a time in the first four and for a length in the last.
/// <summary>The law of whatever loses the same share of itself in every equal step.</summary>
public static class ExponentialDecay
{
    /// <summary>The share that is left.</summary>
    /// <typeparam name="TKind">What the decay goes on along, such as a duration or a length.</typeparam>
    /// <typeparam name="TRate">The kind of the rate.</typeparam>
    /// <param name="rate">The share lost for each small step, divided by the step.</param>
    /// <param name="extent">How far the decay went on.</param>
    /// <returns>A share from 1 down to 0.</returns>
    public static double Remaining<TKind, TRate>(Quantity<TRate, double> rate, Quantity<TKind, double> extent)
        where TKind : IQuantityKind
        where TRate : IReciprocal<TKind>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rate.Value, nameof(rate));
        ArgumentOutOfRangeException.ThrowIfNegative(extent.Value, nameof(extent));

        return Math.Exp(-QuantityArithmetic.Cancel(rate, extent));
    }

    /// <summary>The rate of something of which half is left after a time.</summary>
    /// <param name="halfLife">The time.</param>
    /// <returns>The rate.</returns>
    public static Quantity<Rate, double> RateOf(Quantity<Duration, double> halfLife)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(halfLife.Value, nameof(halfLife));

        return Math.Log(2.0) / halfLife;
    }

    /// <summary>The time after which half is left.</summary>
    /// <param name="rate">The rate.</param>
    /// <returns>The time.</returns>
    public static Quantity<Duration, double> HalfLife(Quantity<Rate, double> rate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rate.Value, nameof(rate));

        return Math.Log(2.0) / rate;
    }

    // The distance from the level is what decays.
    /// <summary>Where something is that is drawn to a level, faster the further it is away.</summary>
    /// <typeparam name="TKind">What is drawn, such as a temperature or a voltage.</typeparam>
    /// <param name="start">Where it began.</param>
    /// <param name="level">The level.</param>
    /// <param name="remaining">The share of the distance that is left.</param>
    /// <returns>Where it is.</returns>
    public static Quantity<TKind, double> Toward<TKind>(Quantity<TKind, double> start, Quantity<TKind, double> level, double remaining)
        where TKind : IQuantityKind => level + (remaining * (start - level));
}
