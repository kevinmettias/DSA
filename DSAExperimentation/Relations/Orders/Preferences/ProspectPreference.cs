using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Relations.Orders.Preferences;

// Expected utility adds up utilities weighted by probabilities. Here outcomes are gains and losses from where the chooser
// stands, a loss counts for more than an equal gain, and the weights come from distorted probabilities: the weight of an
// outcome is how much the distorted chance of doing at least as well (for a loss, at least as badly) grows by it. The
// three exponents and the loss aversion equal to 1 give back the expected value.
/// <summary>Cumulative prospect theory: how a chooser values a gamble between gains and losses.</summary>
/// <param name="Curvature">The exponent of the value of a gain or a loss.</param>
/// <param name="LossAversion">How many times more a loss counts than an equal gain.</param>
/// <param name="GainDistortion">The exponent that distorts the probabilities of gains.</param>
/// <param name="LossDistortion">The exponent that distorts the probabilities of losses.</param>
public readonly record struct ProspectPreference(
    double Curvature, double LossAversion, double GainDistortion, double LossDistortion)
{
    /// <summary>The medians that Tversky and Kahneman measured in 1992.</summary>
    public static ProspectPreference Measured => new(0.88, 2.25, 0.61, 0.69);

    /// <summary>The value of a certain gain or loss.</summary>
    /// <param name="outcome">The gain, or the loss as a negative number.</param>
    /// <returns>The value, 0 for no change.</returns>
    public double Value(double outcome) =>
        outcome >= 0.0 ? Math.Pow(outcome, Curvature) : -LossAversion * Math.Pow(-outcome, Curvature);

    /// <summary>The weight of a probability, which is too large for a small one and too small for a large one.</summary>
    /// <param name="probability">The probability.</param>
    /// <param name="distortion">The exponent; 1 leaves the probability as it is.</param>
    /// <returns>The weight, from 0 to 1.</returns>
    public static double Weight(UnitInterval probability, double distortion)
    {
        var against = Math.Pow(probability.Complement, distortion);
        var favour = Math.Pow(probability, distortion);

        return favour / Math.Pow(favour + against, 1.0 / distortion);
    }

    /// <summary>The value of a gamble.</summary>
    /// <param name="gamble">The outcomes with their probabilities, which add up to 1.</param>
    /// <returns>The value; the gamble with the greater one is preferred.</returns>
    public double Evaluate(params (double Outcome, double Probability)[] gamble)
    {
        ArgumentNullException.ThrowIfNull(gamble);
        if (gamble.Any(branch => branch.Probability < 0.0) || Math.Abs(gamble.Sum(branch => branch.Probability) - 1.0) > 1e-9)
        {
            throw new ArgumentException("The probabilities must not be negative and must add up to 1.", nameof(gamble));
        }

        var gains = gamble.Where(branch => branch.Outcome > 0.0).OrderByDescending(branch => branch.Outcome);
        var losses = gamble.Where(branch => branch.Outcome < 0.0).OrderBy(branch => branch.Outcome);

        return FromTheExtreme(gains, GainDistortion) + FromTheExtreme(losses, LossDistortion);
    }

    private double FromTheExtreme(IEnumerable<(double Outcome, double Probability)> branches, double distortion)
    {
        var (total, chance) = (0.0, UnitInterval.Zero);
        foreach (var (outcome, probability) in branches)
        {
            var before = Weight(chance, distortion);
            chance = new UnitInterval(Math.Min(1.0, chance + probability));
            total += (Weight(chance, distortion) - before) * Value(outcome);
        }

        return total;
    }
}
