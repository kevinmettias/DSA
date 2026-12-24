using DSAExperimentation.Algorithms.Geometry;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Domain.Mathematics.Measure;

// The probability of an outcome x is w(x)·exp(θ·T(x) − A(θ)), where T lists some numbers about x and A(θ) is what makes the
// probabilities add up to 1. All the rest is in A: its gradient is the mean of T, its second derivatives are the covariances
// of T, which are also the Fisher information, and how far A lies above a tangent is the relative entropy of two members. A is
// convex, so a member is also given by its mean; it has the largest entropy among all distributions with that mean.
/// <summary>The distributions on finitely many outcomes whose logarithm is linear in some statistics, up to a fixed part.</summary>
public sealed class ExponentialFamily
{
    private const int MaxSteps = 200;
    private const double Tolerance = 1e-13;
    private const double Outside = 1e-9;

    private readonly double[][] _statistics;
    private readonly double[] _logWeights;

    /// <summary>The family of some statistics.</summary>
    /// <param name="statistics">For each outcome, the values of the statistics.</param>
    /// <param name="weights">The weight of each outcome, above 0; left out, they are equal.</param>
    public ExponentialFamily(IReadOnlyList<double[]> statistics, IReadOnlyList<double>? weights = null)
    {
        ArgumentNullException.ThrowIfNull(statistics);

        if (statistics.Count == 0 || statistics.Any(row => row.Length != statistics[0].Length))
        {
            throw new ArgumentException("There must be outcomes, all with the same number of statistics.", nameof(statistics));
        }

        if (weights is not null && (weights.Count != statistics.Count || weights.Any(weight => !(weight > 0))))
        {
            throw new ArgumentException("Each outcome needs a weight above 0.", nameof(weights));
        }

        _statistics = [.. statistics];
        _logWeights = [.. weights?.Select(weight => Math.Log(weight)) ?? new double[statistics.Count]];
    }

    /// <summary>A(θ), the logarithm of what the weighted exponentials add up to.</summary>
    /// <param name="parameter">The natural parameter θ, one number for each statistic.</param>
    /// <returns>The value.</returns>
    public double LogPartition(IReadOnlyList<double> parameter)
    {
        var logarithms = Logarithms(parameter);
        var largest = logarithms.Max();
        return largest + Math.Log(logarithms.Sum(logarithm => Math.Exp(logarithm - largest)));
    }

    // Dividing by the sum keeps the probabilities adding up to 1 at any parameter. A(θ) itself is no help there: far out it is so
    // large that rounding loses the part that several outcomes with the same exponent add to it.
    /// <summary>The probabilities of the outcomes.</summary>
    /// <param name="parameter">The natural parameter.</param>
    /// <returns>One probability for each outcome.</returns>
    public double[] Distribution(IReadOnlyList<double> parameter)
    {
        var logarithms = Logarithms(parameter);
        var largest = logarithms.Max();
        double[] sizes = [.. logarithms.Select(logarithm => Math.Exp(logarithm - largest))];
        var total = sizes.Sum();
        return [.. sizes.Select(size => size / total)];
    }

    /// <summary>The mean of each statistic, which is the gradient of A.</summary>
    /// <param name="parameter">The natural parameter.</param>
    /// <returns>The means.</returns>
    public double[] Mean(IReadOnlyList<double> parameter)
    {
        var probabilities = Distribution(parameter);
        return [.. Enumerable.Range(0, _statistics[0].Length).Select(place => probabilities.Zip(_statistics, (probability, row) => probability * row[place]).Sum())];
    }

    /// <summary>The covariances of the statistics, which are the second derivatives of A.</summary>
    /// <param name="parameter">The natural parameter.</param>
    /// <returns>The Fisher information in the natural parameter.</returns>
    public double[,] FisherInformation(IReadOnlyList<double> parameter)
    {
        var (probabilities, mean) = (Distribution(parameter), Mean(parameter));
        var information = new double[mean.Length, mean.Length];

        for (var row = 0; row < mean.Length; row++)
        {
            for (var column = 0; column < mean.Length; column++)
            {
                information[row, column] = probabilities
                    .Zip(_statistics, (probability, values) => probability * (values[row] - mean[row]) * (values[column] - mean[column])).Sum();
            }
        }

        return information;
    }

    /// <summary>How far A lies above its tangent at one member, measured at another: their relative entropy.</summary>
    /// <param name="reference">The natural parameter of the member that the outcomes come from.</param>
    /// <param name="other">The natural parameter of the member that it is compared with.</param>
    /// <returns>The relative entropy with natural logarithms.</returns>
    public double Divergence(IReadOnlyList<double> reference, IReadOnlyList<double> other) => LogPartition(other) - LogPartition(reference)
        - Mean(reference).Select((mean, place) => mean * (other[place] - reference[place])).Sum();

    // The parameter maximizes θ·μ − A(θ), which is concave. Newton's step is halved as long as it does not gain a fair part of
    // what the slope promises, so that a start far away cannot make it jump back and forth. For a mean on the edge the steps would
    // go on for ever, with members that come as close as one likes, so it is refused before.
    /// <summary>The member whose statistics have given means. These are the likeliest parameters for a sample with those averages.</summary>
    /// <param name="mean">The mean of each statistic.</param>
    /// <returns>The natural parameter.</returns>
    /// <exception cref="ArgumentException">
    /// No member has these means, as they are not strictly inside what the outcomes span, or closer to its edge than one part in
    /// 10⁹, or a statistic is a combination of the others, so that many parameters give the same member.
    /// </exception>
    public double[] ParameterOf(IReadOnlyList<double> mean)
    {
        ArgumentNullException.ThrowIfNull(mean);

        if (mean.Count != _statistics[0].Length || !IsStrictlyInside(mean))
        {
            throw new ArgumentException("No member of the family has these means.", nameof(mean));
        }

        var parameter = new double[mean.Count];
        double Gain(double[] at) => at.Zip(mean, (own, wanted) => own * wanted).Sum() - LogPartition(at);

        for (var step = 0; step < MaxSteps; step++)
        {
            double[] slope = [.. mean.Zip(Mean(parameter), (wanted, own) => wanted - own)];

            // Without an answer here, some direction changes the parameter and not the member.
            if (LinearSystem.Solve(FisherInformation(parameter), slope) is not { } direction)
            {
                break;
            }

            if (slope.All(entry => Math.Abs(entry) <= Tolerance * (1 + _statistics.Max(row => row.Max(Math.Abs)))))
            {
                return parameter;
            }

            var (promised, gain, length) = (slope.Zip(direction, (left, right) => left * right).Sum(), Gain(parameter), 1.0);
            double[] Moved() => [.. parameter.Zip(direction, (own, change) => own + (length * change))];

            // Close to the goal the gain is lost in rounding, and the full step is right.
            while (promised > 1e-10 && length > 1e-10 && !(Gain(Moved()) >= gain + (0.25 * length * promised)))
            {
                length /= 2;
            }

            parameter = Moved();
        }

        throw new ArgumentException("No single member of the family has these means.", nameof(mean));
    }

    /// <summary>The largest value of θ·μ − A(θ) over all θ, which is the convex conjugate of A.</summary>
    /// <param name="mean">The mean μ of each statistic.</param>
    /// <returns>The value; with equal weights of 1 it is minus the entropy of the member with these means.</returns>
    public double Conjugate(IReadOnlyList<double> mean)
    {
        var parameter = ParameterOf(mean);
        return parameter.Zip(mean, (own, wanted) => own * wanted).Sum() - LogPartition(parameter);
    }

    // A point is not strictly inside when some direction leads from it to no outcome, but away from at least one. The linear program
    // looks for the direction, with entries between -1 and 1, that adds up the most distance away.
    private bool IsStrictlyInside(IReadOnlyList<double> mean)
    {
        var count = mean.Count;
        double[] sizes = [.. Enumerable.Range(0, count).Select(place => _statistics.Max(row => Math.Abs(row[place] - mean[place]))).Select(size => size > 0 ? size : 1)];
        double[][] ahead = [.. _statistics.Select(row => Signed([.. row.Select((value, place) => (value - mean[place]) / sizes[place])]))];
        double[][] box = [.. Enumerable.Range(0, 2 * count).Select(place => Enumerable.Range(0, 2 * count).Select(own => own == place ? 1.0 : 0.0).ToArray())];

        return SimplexSolver.Maximize(
            [.. ahead, .. box],
            [.. ahead.Select(_ => 0.0), .. box.Select(_ => 1.0)],
            [.. Enumerable.Range(0, 2 * count).Select(place => -ahead.Sum(row => row[place]))]).Objective <= Outside;

        // The program's unknowns are not negative, so a direction is the difference of two.
        static double[] Signed(double[] row) => [.. row, .. row.Select(value => -value)];
    }

    private double[] Logarithms(IReadOnlyList<double> parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);
        return [.. _statistics.Zip(_logWeights, (row, weight) => weight + row.Zip(parameter, (value, own) => value * own).Sum())];
    }
}
