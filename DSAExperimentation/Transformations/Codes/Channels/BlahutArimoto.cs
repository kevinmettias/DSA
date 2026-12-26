using DSAExperimentation.Operations.Measures.Entropy;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transformations.Codes.Channels;

/// <summary>How much a channel can carry.</summary>
/// <param name="LowerBound">What the input distribution below reaches, in bits per use. The capacity is not smaller.</param>
/// <param name="UpperBound">What no input distribution can exceed, in bits per use.</param>
/// <param name="Input">The probability of each input.</param>
public sealed record ChannelCapacity(double LowerBound, double UpperBound, double[] Input);

/// <summary>A point on the curve of the least rate that allows a distortion.</summary>
/// <param name="Distortion">The mean distortion.</param>
/// <param name="Rate">The least rate for it, in bits per symbol.</param>
/// <param name="Reproduction">For each source symbol, the probability of each symbol that stands for it.</param>
public sealed record RateDistortionPoint(double Distortion, double Rate, double[][] Reproduction);

// What an output tells about an input x is the relative entropy between the outputs that x causes and those that all inputs cause
// together. The capacity is reached when this is the same for all inputs in use and not larger for the others. So the largest one
// is always an upper bound, and inputs that tell more than others are made more likely until the bounds meet (Arimoto 1972,
// Blahut 1972). For a source it is the other way round: a reproduction is used more, the better it stands for what occurs.
/// <summary>The capacity of any finite channel, and the rate a finite source needs for a given distortion.</summary>
public static class BlahutArimoto
{
    private const int MaxSteps = 1_000_000;

    /// <summary>Finds the capacity of a channel without memory.</summary>
    /// <param name="channel">For each input, the probability of each output.</param>
    /// <param name="precision">How far apart the bounds may be in the end, in bits.</param>
    /// <returns>The bounds and the input distribution that reaches the lower one.</returns>
    public static ChannelCapacity Capacity(IReadOnlyList<double[]> channel, double precision = 1e-9)
    {
        if (!CommunicationChannels.IsStochastic(channel))
        {
            throw new ArgumentException("Each input needs probabilities of the outputs that add up to 1.", nameof(channel));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(precision);
        var input = Enumerable.Repeat(1.0 / channel.Count, channel.Count).ToArray();

        for (var step = 1; ; step++)
        {
            double[] output = [.. Enumerable.Range(0, channel[0].Length).Select(symbol => input.Zip(channel, (weight, row) => weight * row[symbol]).Sum())];
            double[] told = [.. channel.Select(row => row.Zip(output, (own, all) => own > 0 ? own * Math.Log2(own / all) : 0).Sum())];
            var largest = told.Max();
            double[] weights = [.. input.Zip(told, (weight, bits) => weight * Math.Pow(2, bits - largest))];
            var total = weights.Sum();
            var reached = input.Zip(told, (weight, bits) => weight * bits).Sum();

            if (largest - reached <= precision || step == MaxSteps)
            {
                return new ChannelCapacity(Math.Max(0, reached), Math.Max(0, largest), input);
            }

            input = [.. weights.Select(weight => weight / total)];
        }
    }

    /// <summary>Finds the point of a source's rate-distortion curve with a given slope.</summary>
    /// <param name="source">The probability of each source symbol.</param>
    /// <param name="distortion">For each source symbol, how bad each symbol is that may stand for it.</param>
    /// <param name="slope">By how many bits the rate falls for one unit more of distortion, not negative.</param>
    /// <param name="precision">How far above the curve the point may lie, in bits.</param>
    /// <returns>The point, with the random choice of symbols that reaches it.</returns>
    public static RateDistortionPoint RateDistortion(
        IReadOnlyList<double> source, IReadOnlyList<double[]> distortion, double slope, double precision = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(distortion);
        ArgumentOutOfRangeException.ThrowIfNegative(slope);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(precision);

        if (!CommunicationChannels.IsStochastic([[.. source]]) || distortion.Count != source.Count
            || distortion[0].Length == 0 || distortion.Any(row => row.Length != distortion[0].Length))
        {
            throw new ArgumentException("There must be probabilities that add up to 1, and a distortion for each pair of symbols.", nameof(distortion));
        }

        // Only differences to the best choice matter, and measured from it no weight is too small for a double in all its row.
        double[][] fits = [.. distortion.Select(row => row.Select(bad => Math.Pow(2, slope * (row.Min() - bad))).ToArray())];
        var used = Enumerable.Repeat(1.0 / fits[0].Length, fits[0].Length).ToArray();

        for (var step = 1; ; step++)
        {
            // What each source's fits are worth under the shares in use: one weighted step read
            // backwards over the fits as a relation from sources to symbols (WeightedStep, proof B).
            var totals = WeightedStep<AgainstEdges>.OfEveryPair<FloatingPlusTimes<double>, double, JaggedWeights<double>>(
                new(fits, used.Length), used);
            double[] change = [.. Enumerable.Range(0, used.Length).Select(symbol => Enumerable.Range(0, source.Count).Sum(from => source[from] * fits[from][symbol] / totals[from]))];
            double[] next = [.. used.Zip(change, (share, factor) => share * factor)];

            // The curve's tangent lies below the point by at most this much.
            var excess = Math.Log2(change.Max()) - next.Zip(change, (share, factor) => share > 0 ? share * Math.Log2(factor) : 0).Sum();

            if (excess <= precision || step == MaxSteps)
            {
                double[][] reproduction = [.. fits.Select((row, from) => row.Zip(used, (fit, share) => fit * share / totals[from]).ToArray())];
                var joint = new double[source.Count, used.Length];
                var mean = 0.0;

                for (var from = 0; from < source.Count; from++)
                {
                    for (var symbol = 0; symbol < used.Length; symbol++)
                    {
                        joint[from, symbol] = source[from] * reproduction[from][symbol];
                        mean += joint[from, symbol] * distortion[from][symbol];
                    }
                }

                return new RateDistortionPoint(mean, InformationMeasures.MutualInformation(joint), reproduction);
            }

            used = next;
        }
    }
}
