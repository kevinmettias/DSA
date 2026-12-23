using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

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

/// <summary>Matched filtering as a correlation detector.</summary>
public static class MatchedFilter
{
    /// <summary>Correlates a received signal with a template.</summary>
    /// <param name="signal">The received samples.</param>
    /// <param name="template">The template samples.</param>
    /// <returns>The inner product.</returns>
    public static double Correlate(IReadOnlyList<double> signal, IReadOnlyList<double> template)
    {
        ArgumentNullException.ThrowIfNull(signal);
        ArgumentNullException.ThrowIfNull(template);
        if (signal.Count == 0 || signal.Count != template.Count)
        {
            throw new ArgumentException("Signal and template must be nonempty and of equal length.");
        }

        var sum = 0.0;
        for (var index = 0; index < signal.Count; index++)
        {
            sum += signal[index] * template[index];
        }

        return sum;
    }

    /// <summary>Decides whether the correlation exceeds a threshold.</summary>
    /// <param name="signal">The received samples.</param>
    /// <param name="template">The template samples.</param>
    /// <param name="threshold">The detection threshold.</param>
    /// <returns>True when the correlation is at least the threshold.</returns>
    public static bool Detect(IReadOnlyList<double> signal, IReadOnlyList<double> template, double threshold) =>
        Correlate(signal, template) >= threshold;

    /// <summary>The matched-filter output signal-to-noise ratio 2E/N0.</summary>
    /// <param name="signalEnergy">The template energy, nonnegative.</param>
    /// <param name="noisePowerSpectralDensity">The positive noise density N0.</param>
    /// <returns>The output SNR.</returns>
    public static double OutputSnr(double signalEnergy, double noisePowerSpectralDensity)
    {
        if (double.IsNaN(signalEnergy) || signalEnergy < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(signalEnergy));
        }

        if (double.IsNaN(noisePowerSpectralDensity) || noisePowerSpectralDensity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(noisePowerSpectralDensity));
        }

        return 2 * signalEnergy / noisePowerSpectralDensity;
    }
}

/// <summary>Binary hypothesis decisions by ML, MAP and Neyman-Pearson likelihood ratio.</summary>
public static class Detection
{
    /// <summary>Maximum-likelihood decision between two hypotheses.</summary>
    /// <param name="likelihoodZero">The likelihood under hypothesis zero.</param>
    /// <param name="likelihoodOne">The likelihood under hypothesis one.</param>
    /// <returns>One when hypothesis one has the larger likelihood, otherwise zero.</returns>
    public static int MaximumLikelihood(double likelihoodZero, double likelihoodOne)
    {
        ValidateLikelihood(likelihoodZero, nameof(likelihoodZero));
        ValidateLikelihood(likelihoodOne, nameof(likelihoodOne));
        return likelihoodOne >= likelihoodZero ? 1 : 0;
    }

    /// <summary>Maximum-a-posteriori decision between two hypotheses.</summary>
    /// <param name="priorOne">The prior probability of hypothesis one in [0, 1].</param>
    /// <param name="likelihoodZero">The likelihood under hypothesis zero.</param>
    /// <param name="likelihoodOne">The likelihood under hypothesis one.</param>
    /// <returns>One when the posterior of hypothesis one is at least that of zero.</returns>
    public static int MaximumAposteriori(double priorOne, double likelihoodZero, double likelihoodOne)
    {
        if (double.IsNaN(priorOne) || priorOne < 0 || priorOne > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(priorOne));
        }

        ValidateLikelihood(likelihoodZero, nameof(likelihoodZero));
        ValidateLikelihood(likelihoodOne, nameof(likelihoodOne));
        return priorOne * likelihoodOne >= (1 - priorOne) * likelihoodZero ? 1 : 0;
    }

    /// <summary>Neyman-Pearson likelihood-ratio threshold test.</summary>
    /// <param name="likelihoodRatio">The alternative-over-null likelihood ratio.</param>
    /// <param name="threshold">The decision threshold.</param>
    /// <returns>True when the alternative is selected.</returns>
    public static bool NeymanPearson(double likelihoodRatio, double threshold) => likelihoodRatio >= threshold;

    private static void ValidateLikelihood(double likelihood, string name)
    {
        if (double.IsNaN(likelihood) || likelihood < 0)
        {
            throw new ArgumentOutOfRangeException(name);
        }
    }
}

/// <summary>Sylvester Hadamard/Walsh codes and CDMA spreading and correlation.</summary>
public static class WalshCodes
{
    /// <summary>Builds a Sylvester Hadamard matrix of a power-of-two order.</summary>
    /// <param name="order">The power-of-two order.</param>
    /// <returns>The order-by-order matrix with rows as Walsh codes.</returns>
    public static int[][] Hadamard(int order)
    {
        if (order <= 0 || (order & (order - 1)) != 0)
        {
            throw new ArgumentException("The Hadamard order must be a positive power of two.", nameof(order));
        }

        var matrix = new int[][] { [1] };
        while (matrix.Length < order)
        {
            var size = matrix.Length;
            var next = new int[size * 2][];
            for (var row = 0; row < size; row++)
            {
                next[row] = [.. matrix[row], .. matrix[row]];
                next[row + size] = [.. matrix[row], .. matrix[row].Select(value => -value)];
            }

            matrix = next;
        }

        return matrix;
    }

    /// <summary>Tests pairwise orthogonality of Walsh rows.</summary>
    /// <param name="matrix">The Hadamard matrix.</param>
    /// <returns>True when distinct rows have zero inner product.</returns>
    public static bool IsOrthogonal(int[][] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        if (matrix.Length == 0)
        {
            return false;
        }

        var width = matrix[0].Length;
        for (var first = 0; first < matrix.Length; first++)
        {
            if (matrix[first].Length != width)
            {
                return false;
            }

            for (var second = first + 1; second < matrix.Length; second++)
            {
                var dot = 0;
                for (var column = 0; column < width; column++)
                {
                    dot += matrix[first][column] * matrix[second][column];
                }

                if (dot != 0)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Spreads a bit sequence for one user using a Walsh code.</summary>
    /// <param name="code">The user's Walsh row of chips.</param>
    /// <param name="bits">Bits in 0 or 1; bit 0 maps to positive chips.</param>
    /// <returns>The concatenated chip sequence.</returns>
    public static int[] Spread(IReadOnlyList<int> code, IReadOnlyList<int> bits)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(bits);
        if (code.Count == 0 || bits.Count == 0)
        {
            throw new ArgumentException("Code and bits must be nonempty.");
        }

        if (bits.Any(bit => bit is not (0 or 1)))
        {
            throw new ArgumentException("Bits must be 0 or 1.", nameof(bits));
        }

        var chips = new int[code.Count * bits.Count];
        for (var bitIndex = 0; bitIndex < bits.Count; bitIndex++)
        {
            var sign = bits[bitIndex] == 0 ? 1 : -1;
            for (var chip = 0; chip < code.Count; chip++)
            {
                chips[(bitIndex * code.Count) + chip] = sign * code[chip];
            }
        }

        return chips;
    }

    /// <summary>Despreads one user's chip stream by block correlation.</summary>
    /// <param name="code">The user's Walsh code.</param>
    /// <param name="chips">The received chip stream.</param>
    /// <returns>The decoded bits.</returns>
    public static int[] Despread(IReadOnlyList<int> code, IReadOnlyList<int> chips)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(chips);
        if (code.Count == 0 || chips.Count == 0 || chips.Count % code.Count != 0)
        {
            throw new ArgumentException("Chip count must be a positive multiple of the code length.");
        }

        var bitCount = chips.Count / code.Count;
        var bits = new int[bitCount];
        for (var bitIndex = 0; bitIndex < bitCount; bitIndex++)
        {
            var correlation = 0;
            for (var chip = 0; chip < code.Count; chip++)
            {
                correlation += code[chip] * chips[(bitIndex * code.Count) + chip];
            }

            bits[bitIndex] = correlation >= 0 ? 0 : 1;
        }

        return bits;
    }
}

/// <summary>Orthogonal frequency-division multiplexing over an FFT.</summary>
public static class Ofdm
{
    /// <summary>Modulates frequency-domain symbols into time samples by the inverse FFT.</summary>
    /// <param name="subcarriers">The complex subcarrier symbols, power-of-two count.</param>
    /// <returns>The time-domain samples.</returns>
    public static Complex[] Modulate(IReadOnlyList<Complex> subcarriers) =>
        FastFourierTransform.Inverse(subcarriers);

    /// <summary>Demodulates time samples back to subcarrier symbols by the FFT.</summary>
    /// <param name="samples">The time-domain samples, power-of-two count.</param>
    /// <returns>The subcarrier symbols.</returns>
    public static Complex[] Demodulate(IReadOnlyList<Complex> samples) =>
        FastFourierTransform.Forward(samples);
}
