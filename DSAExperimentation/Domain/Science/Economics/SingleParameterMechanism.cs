using DSAExperimentation.Operations.Aggregation;
using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Domain.Science.Economics;

// A bidder has one of finitely many values, and the mechanism fixes only the chance that each value wins. When that
// chance never falls as the value rises, the payments that make truthful reporting best are determined by it, so
// the expected revenue is too: it is the expected virtual value of the winner (Myerson).
/// <summary>A one-bidder mechanism given by the chance that each possible value wins.</summary>
public sealed class SingleParameterMechanism
{
    private const double Tolerance = 1e-9;

    private readonly double[] _values;
    private readonly double[] _probabilities;
    private readonly double[] _winning;

    /// <summary>Creates a mechanism whose winning chance does not fall as the value rises.</summary>
    /// <param name="values">The possible values, strictly increasing and not negative.</param>
    /// <param name="probabilities">The positive probability of each value.</param>
    /// <param name="winning">The chance that each value wins.</param>
    public SingleParameterMechanism(
        IReadOnlyList<double> values, IReadOnlyList<double> probabilities, IReadOnlyList<double> winning)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(probabilities);
        ArgumentNullException.ThrowIfNull(winning);

        if (values.Count == 0 || probabilities.Count != values.Count || winning.Count != values.Count)
        {
            throw new ArgumentException("Each value needs one probability and one winning chance.", nameof(values));
        }

        if (values[0] < 0 || values.Zip(values.Skip(1)).Any(pair => pair.First >= pair.Second))
        {
            throw new ArgumentException("The values must be strictly increasing and not negative.", nameof(values));
        }

        if (probabilities.Any(probability => probability <= 0) || Math.Abs(probabilities.Sum() - 1) > Tolerance)
        {
            throw new ArgumentException("The probabilities must be positive and sum to one.", nameof(probabilities));
        }

        if (winning.Any(chance => chance is < 0 or > 1)
            || winning.Zip(winning.Skip(1)).Any(pair => pair.First > pair.Second))
        {
            throw new ArgumentException(
                "No payments make a mechanism truthful when a higher value wins less often.", nameof(winning));
        }

        _values = [.. values];
        _probabilities = [.. probabilities];
        _winning = [.. winning];
    }

    /// <summary>The largest payments under which every bidder takes part and reports truthfully.</summary>
    /// <returns>The expected payment of each value.</returns>
    public double[] Payments()
    {
        double[] gains = [.. _values.Zip(_values.Skip(1), (value, next) => next - value).Zip(_winning, (gap, chance) => gap * chance)];
        var surplus = new double[_values.Length];
        Scan.Exclusive<FloatingAddition<double>, double>(gains, surplus);

        return [.. _values.Select((value, index) => (value * _winning[index]) - surplus[index])];
    }

    /// <summary>The virtual values: each value less the rent that winning gives to the values above it.</summary>
    /// <returns>The virtual value of each value.</returns>
    public double[] VirtualValues()
    {
        var atLeast = new double[_values.Length + 1];
        Scan.ExclusiveFromRight<FloatingAddition<double>, double>(_probabilities, atLeast);
        var gaps = _values.Zip(_values.Skip(1), (value, next) => next - value).Append(0);

        return [.. gaps.Select((gap, index) => _values[index] - (gap * atLeast[index + 1] / _probabilities[index]))];
    }

    /// <summary>The expected payment of the bidder.</summary>
    /// <returns>The expected revenue.</returns>
    public double ExpectedRevenue() => Payments().Zip(_probabilities, (payment, chance) => payment * chance).Sum();

    /// <summary>The expected virtual value of the winner, which equals the expected revenue.</summary>
    /// <returns>The expected virtual surplus.</returns>
    public double ExpectedVirtualSurplus() =>
        VirtualValues().Select((value, index) => value * _winning[index] * _probabilities[index]).Sum();

    /// <summary>Checks every report of every value: none beats the truth, and the truth never costs.</summary>
    /// <param name="payments">The payment asked for each reported value.</param>
    /// <returns>True when truthful reporting is best and taking part is no loss.</returns>
    public bool IsTruthful(IReadOnlyList<double> payments)
    {
        ArgumentNullException.ThrowIfNull(payments);
        var types = Enumerable.Range(0, _values.Length);
        return types.All(value => Gain(value, value) >= -Tolerance
            && types.All(report => Gain(value, value) >= Gain(value, report) - Tolerance));

        double Gain(int value, int report) => (_values[value] * _winning[report]) - payments[report];
    }
}
