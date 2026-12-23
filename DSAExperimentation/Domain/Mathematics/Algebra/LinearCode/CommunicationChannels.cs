namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>Channel transition models for BSC, BEC and AWGN channels.</summary>
public static class CommunicationChannels
{
    /// <summary>Builds the two-by-two binary symmetric channel transition matrix.</summary>
    /// <param name="crossoverProbability">The probability of flipping a bit, in [0, 1].</param>
    /// <returns>The transition matrix from input rows to output columns.</returns>
    public static double[][] BinarySymmetric(double crossoverProbability)
    {
        if (double.IsNaN(crossoverProbability) || crossoverProbability < 0 || crossoverProbability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(crossoverProbability));
        }

        return
        [
            [1 - crossoverProbability, crossoverProbability],
            [crossoverProbability, 1 - crossoverProbability],
        ];
    }

    /// <summary>Builds the two-by-three binary erasure channel transition matrix with erasure last.</summary>
    /// <param name="erasureProbability">The erasure probability, in [0, 1].</param>
    /// <returns>The transition matrix from input rows to output columns (0, 1, erasure).</returns>
    public static double[][] BinaryErasure(double erasureProbability)
    {
        if (double.IsNaN(erasureProbability) || erasureProbability < 0 || erasureProbability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(erasureProbability));
        }

        return
        [
            [1 - erasureProbability, 0, erasureProbability],
            [0, 1 - erasureProbability, erasureProbability],
        ];
    }

    /// <summary>Evaluates the continuous AWGN transition density.</summary>
    /// <param name="input">The transmitted real amplitude.</param>
    /// <param name="output">The received amplitude.</param>
    /// <param name="noiseVariance">The positive Gaussian noise variance.</param>
    /// <returns>The transition density.</returns>
    public static double AwgnDensity(double input, double output, double noiseVariance)
    {
        if (double.IsNaN(noiseVariance) || noiseVariance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(noiseVariance));
        }

        var difference = output - input;
        return Math.Exp(-(difference * difference) / (2 * noiseVariance))
            / Math.Sqrt(2 * Math.PI * noiseVariance);
    }

    /// <summary>Builds a row-stochastic quantization of the AWGN kernel over finite output points.</summary>
    /// <param name="inputs">The transmitted amplitudes.</param>
    /// <param name="outputs">The received quantized levels.</param>
    /// <param name="noiseVariance">The positive Gaussian noise variance.</param>
    /// <returns>The transition matrix with one row per input.</returns>
    public static double[][] AwgnQuantizedTransition(
        IReadOnlyList<double> inputs, IReadOnlyList<double> outputs, double noiseVariance)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(outputs);
        if (inputs.Count == 0 || outputs.Count == 0)
        {
            throw new ArgumentException("Inputs and outputs must be nonempty.");
        }

        var matrix = new double[inputs.Count][];
        for (var row = 0; row < inputs.Count; row++)
        {
            matrix[row] = new double[outputs.Count];
            var total = 0.0;
            for (var column = 0; column < outputs.Count; column++)
            {
                matrix[row][column] = AwgnDensity(inputs[row], outputs[column], noiseVariance);
                total += matrix[row][column];
            }

            for (var column = 0; column < outputs.Count; column++)
            {
                matrix[row][column] /= total;
            }
        }

        return matrix;
    }

    /// <summary>The Shannon capacity of the real AWGN channel in bits per use.</summary>
    /// <param name="linearSignalToNoise">The linear signal-to-noise ratio, nonnegative.</param>
    /// <returns>One half log2(1 + SNR).</returns>
    public static double AwgnCapacity(double linearSignalToNoise)
    {
        if (double.IsNaN(linearSignalToNoise) || linearSignalToNoise < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(linearSignalToNoise));
        }

        return 0.5 * Math.Log2(1 + linearSignalToNoise);
    }

    /// <summary>Checks that a transition matrix is nonnegative and row-stochastic.</summary>
    /// <param name="matrix">The transition matrix.</param>
    /// <returns>True when every entry is nonnegative and each row sums to one.</returns>
    public static bool IsStochastic(IReadOnlyList<double[]> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        if (matrix.Count == 0)
        {
            return false;
        }

        var width = matrix[0].Length;
        if (width == 0 || matrix.Any(row => row.Length != width))
        {
            return false;
        }

        foreach (var row in matrix)
        {
            if (row.Any(entry => entry < 0 || double.IsNaN(entry)))
            {
                return false;
            }

            if (Math.Abs(row.Sum() - 1) > 1e-9)
            {
                return false;
            }
        }

        return true;
    }
}
