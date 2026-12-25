namespace DSAExperimentation.Operations.Measures.Estimation;

/// <summary>Finite weighted package of all finite binary program strings.</summary>
public static class FiniteUniversalSemimeasure
{
    /// <summary>The weight 2^{-(2|p|+1)} assigned to a finite binary program.</summary>
    /// <param name="program">The binary program string.</param>
    /// <returns>The program's weight.</returns>
    public static double ProgramWeight(string program)
    {
        ArgumentNullException.ThrowIfNull(program);
        if (program.Any(symbol => symbol is not ('0' or '1')))
        {
            throw new ArgumentException("Programs must be binary strings.", nameof(program));
        }

        return Math.Pow(2, -((2 * program.Length) + 1));
    }

    /// <summary>The total weight of all binary strings of length at most maxLength.</summary>
    /// <param name="maxLength">The nonnegative maximum length.</param>
    /// <returns>The finite sum 1 − 2^{-(maxLength+1)}.</returns>
    public static double SumUpToLength(int maxLength)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxLength);
        return 1.0 - Math.Pow(2, -(maxLength + 1));
    }
}

/// <summary>Finite periodic-program Solomonoff mixture and next-bit prediction.</summary>
public sealed class FiniteSolomonoffPredictor
{
    private readonly List<bool[]> _programs = [];
    private readonly double[] _weights;

    /// <summary>Creates the finite mixture over periodic programs of period at most maxPeriod.</summary>
    /// <param name="maxPeriod">The largest period, between 1 and 6.</param>
    public FiniteSolomonoffPredictor(int maxPeriod = 3)
    {
        if (maxPeriod < 1 || maxPeriod > 6)
        {
            throw new ArgumentOutOfRangeException(nameof(maxPeriod));
        }

        var totalWeight = 0.0;
        for (var period = 1; period <= maxPeriod; period++)
        {
            for (var pattern = 0; pattern < (1 << period); pattern++)
            {
                var program = new bool[period];
                for (var bit = 0; bit < period; bit++)
                {
                    program[bit] = ((pattern >> bit) & 1) == 1;
                }

                var weight = Math.Pow(2, -period);
                _programs.Add(program);
                totalWeight += weight;
            }
        }

        _weights = new double[_programs.Count];
        var index = 0;
        for (var period = 1; period <= maxPeriod; period++)
        {
            for (var pattern = 0; pattern < (1 << period); pattern++)
            {
                _weights[index++] = Math.Pow(2, -period) / totalWeight;
            }
        }
    }

    /// <summary>Predicts the next bit as the posterior-weighted majority over consistent programs.</summary>
    /// <param name="observations">The observed prefix bits.</param>
    /// <returns>True when the posterior probability of next bit 1 is at least one half.</returns>
    public bool PredictNextBit(IReadOnlyList<bool> observations)
    {
        var (zero, one) = PosteriorCounts(observations);
        return one >= zero;
    }

    /// <summary>Computes posterior mass for next bit 0 and 1 over consistent programs.</summary>
    /// <param name="observations">The observed prefix bits.</param>
    /// <returns>The normalized probabilities of next bit 0 and 1.</returns>
    public (double Zero, double One) Posterior(IReadOnlyList<bool> observations)
    {
        var (zero, one) = PosteriorCounts(observations);
        var total = zero + one;
        return total <= 0 ? (0.5, 0.5) : (zero / total, one / total);
    }

    private (double Zero, double One) PosteriorCounts(IReadOnlyList<bool> observations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        var zero = 0.0;
        var one = 0.0;
        var prefixLength = observations.Count;
        for (var index = 0; index < _programs.Count; index++)
        {
            var program = _programs[index];
            var consistent = true;
            for (var position = 0; position < prefixLength; position++)
            {
                if (observations[position] != program[position % program.Length])
                {
                    consistent = false;
                    break;
                }
            }

            if (!consistent)
            {
                continue;
            }

            if (program[prefixLength % program.Length])
            {
                one += _weights[index];
            }
            else
            {
                zero += _weights[index];
            }
        }

        return (zero, one);
    }
}
