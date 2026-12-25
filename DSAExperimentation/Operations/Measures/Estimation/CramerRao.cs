using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Operations.Measures.Estimation;

// The score of a parameter is the slope of the logarithm of the chance. Its mean is 0, its covariances are the information, and
// its covariance with any statistic is the slope of that statistic's mean. The part of the statistic that is a combination of
// the scores therefore has the variance gᵀI⁻¹g, where g holds the slopes of the mean, and the rest can only add to it.
/// <summary>The least variance that a statistic can have, given how its mean moves with the parameters.</summary>
public static class CramerRao
{
    /// <summary>The Fisher information of a family of laws at one member.</summary>
    /// <param name="chances">The chance of each outcome at that member.</param>
    /// <param name="slopes">For each parameter, how fast the chance of each outcome changes with it.</param>
    /// <returns>The matrix of the covariances of the scores.</returns>
    public static Rational[][] FisherInformation(IReadOnlyList<Rational> chances, IReadOnlyList<Rational[]> slopes)
    {
        RequireFamily(chances, slopes);

        return [.. slopes.Select(left => slopes.Select(right => FiniteLaw.Sum(chances.Select((chance, outcome) =>
            chance.Sign == 0 ? Rational.Identity : left[outcome] * right[outcome] / chance))).ToArray())];
    }

    /// <summary>The bound for every statistic whose mean moves with the parameters in a given way.</summary>
    /// <param name="information">The Fisher information.</param>
    /// <param name="gradient">For each parameter, how fast the mean changes with it.</param>
    /// <returns>
    /// The least variance, or null when no statistic has such a mean, since the parameters can move so that the law stays the
    /// same and the mean does not.
    /// </returns>
    public static Rational? LeastVariance(IReadOnlyList<Rational[]> information, IReadOnlyList<Rational> gradient) =>
        FieldElimination<Rational, Rational>.Solve(information, gradient, gradient.Count) is { } solution
            ? FiniteLaw.Sum(solution.Zip(gradient, Rational.Multiply))
            : null;

    /// <summary>The slopes of the mean of a statistic.</summary>
    /// <param name="slopes">For each parameter, how fast the chance of each outcome changes with it.</param>
    /// <param name="statistic">The value of the statistic at each outcome.</param>
    /// <returns>For each parameter, how fast the mean changes with it.</returns>
    public static Rational[] GradientOfMean(IReadOnlyList<Rational[]> slopes, IReadOnlyList<Rational> statistic)
    {
        ArgumentNullException.ThrowIfNull(slopes);

        return [.. slopes.Select(slope => FiniteLaw.Sum(slope.Zip(statistic, Rational.Multiply)))];
    }

    // An outcome that never comes here but would come at a member as close as one likes gives an endless information.
    private static void RequireFamily(IReadOnlyList<Rational> chances, IReadOnlyList<Rational[]> slopes)
    {
        FiniteLaw.Require(chances, nameof(chances));
        ArgumentNullException.ThrowIfNull(slopes);

        if (slopes.Any(slope => slope.Length != chances.Count || FiniteLaw.Sum(slope).Sign != 0))
        {
            throw new ArgumentException("Each outcome needs a slope, and the slopes must add up to 0.", nameof(slopes));
        }

        if (slopes.Any(slope => slope.Zip(chances).Any(outcome => outcome.First.Sign != 0 && outcome.Second.Sign == 0)))
        {
            throw new ArgumentException("An outcome without a chance must not gain one.", nameof(slopes));
        }
    }
}
