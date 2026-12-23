using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>A systematic binary BCH [15, 7, 5] code correcting up to two errors.</summary>
public static class Bch15Code
{
    private const int MessageLimit = 128;
    private const int CodewordLimit = 32768;
    private const int Generator = 0x1D1;

    /// <summary>Encodes a 7-bit message into a 15-bit codeword by polynomial division.</summary>
    /// <param name="message">The message in 0..127.</param>
    /// <returns>The 15-bit codeword.</returns>
    public static int Encode(int message)
    {
        if (message is < 0 or >= MessageLimit)
        {
            throw new ArgumentOutOfRangeException(nameof(message), "A BCH message must fit in 7 bits.");
        }

        var register = message << 8;
        for (var bit = 14; bit >= 8; bit--)
        {
            if (((register >> bit) & 1) == 1)
            {
                register ^= Generator << (bit - 8);
            }
        }

        return (message << 8) | (register & 0xFF);
    }

    /// <summary>Decodes a 15-bit word to the unique codeword within distance two.</summary>
    /// <param name="codeword">The received 15-bit word.</param>
    /// <returns>The 7-bit message, or -1 when more than two errors occurred.</returns>
    public static int Decode(int codeword)
    {
        if (codeword is < 0 or >= CodewordLimit)
        {
            throw new ArgumentOutOfRangeException(nameof(codeword), "A BCH codeword must fit in 15 bits.");
        }

        var bestMessage = -1;
        var bestDistance = int.MaxValue;
        for (var message = 0; message < MessageLimit; message++)
        {
            var distance = BitOperations.PopCount((uint)(codeword ^ Encode(message)));
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestMessage = message;
            }
        }

        return bestDistance <= 2 ? bestMessage : -1;
    }

    /// <summary>Computes the minimum Hamming distance over all distinct codewords.</summary>
    /// <returns>The minimum distance, five for this code.</returns>
    public static int MinimumDistance()
    {
        var minimum = int.MaxValue;
        for (var first = 0; first < MessageLimit; first++)
        {
            for (var second = first + 1; second < MessageLimit; second++)
            {
                minimum = Math.Min(minimum, BitOperations.PopCount((uint)(Encode(first) ^ Encode(second))));
            }
        }

        return minimum;
    }
}

/// <summary>A binary low-density parity-check code decoded by hard-decision bit flipping.</summary>
public sealed class LdpcCode
{
    private readonly int _variableCount;
    private readonly int[][] _checks;

    /// <summary>Creates an LDPC code from its parity-check equations.</summary>
    /// <param name="variableCount">The number of code bits.</param>
    /// <param name="checks">Each check lists the variable indices whose parity must be even.</param>
    public LdpcCode(int variableCount, IReadOnlyList<int[]> checks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(variableCount);
        ArgumentNullException.ThrowIfNull(checks);
        if (checks.Count == 0)
        {
            throw new ArgumentException("At least one parity check is required.", nameof(checks));
        }

        _variableCount = variableCount;
        _checks = checks.Select(check =>
        {
            if (check.Length < 2 || check.Any(index => index < 0 || index >= variableCount)
                || check.Distinct().Count() != check.Length)
            {
                throw new ArgumentException("Each check must list distinct variable indices.", nameof(checks));
            }

            return check.ToArray();
        }).ToArray();
    }

    /// <summary>The number of code bits.</summary>
    public int VariableCount => _variableCount;

    /// <summary>Tests whether all parity checks are satisfied.</summary>
    /// <param name="bits">The candidate codeword bits.</param>
    /// <returns>True when the vector is a codeword.</returns>
    public bool IsCodeword(IReadOnlyList<int> bits)
    {
        ValidateBits(bits);
        return IsCodeword(bits.ToArray());
    }

    /// <summary>Decodes by iteratively flipping the bit in the most unsatisfied checks.</summary>
    /// <param name="received">The received bits.</param>
    /// <param name="maxIterations">The maximum number of bit flips.</param>
    /// <returns>The corrected codeword, or null when the decoder does not converge.</returns>
    public int[]? DecodeBitFlipping(IReadOnlyList<int> received, int maxIterations = 20)
    {
        ValidateBits(received);
        ArgumentOutOfRangeException.ThrowIfNegative(maxIterations);
        var bits = received.ToArray();

        for (var iteration = 0; iteration <= maxIterations; iteration++)
        {
            if (IsCodeword(bits))
            {
                return bits;
            }

            if (iteration == maxIterations)
            {
                break;
            }

            var unsatisfied = new int[_variableCount];
            foreach (var check in _checks)
            {
                var parity = 0;
                foreach (var index in check)
                {
                    parity ^= bits[index];
                }

                if (parity == 1)
                {
                    foreach (var index in check)
                    {
                        unsatisfied[index]++;
                    }
                }
            }

            var bestIndex = -1;
            var bestScore = 0;
            for (var index = 0; index < _variableCount; index++)
            {
                if (unsatisfied[index] > bestScore)
                {
                    bestScore = unsatisfied[index];
                    bestIndex = index;
                }
            }

            if (bestIndex < 0)
            {
                return null;
            }

            bits[bestIndex] ^= 1;
        }

        return null;
    }

    private bool IsCodeword(int[] bits)
    {
        foreach (var check in _checks)
        {
            var parity = 0;
            foreach (var index in check)
            {
                parity ^= bits[index];
            }

            if (parity != 0)
            {
                return false;
            }
        }

        return true;
    }

    private void ValidateBits(IReadOnlyList<int> bits)
    {
        ArgumentNullException.ThrowIfNull(bits);
        if (bits.Count != _variableCount)
        {
            throw new ArgumentException("The bit vector has the wrong length.", nameof(bits));
        }

        if (bits.Any(bit => bit is not (0 or 1)))
        {
            throw new ArgumentException("Bits must be 0 or 1.", nameof(bits));
        }
    }
}

/// <summary>A small parallel-concatenated turbo code with two 2-state recursive encoders and BCJR decoding.</summary>
public static class TurboCode
{
    /// <summary>Encodes data bits into systematic, first-parity and second-parity streams.</summary>
    /// <param name="data">The input bits.</param>
    /// <returns>A codeword of length three times the input length.</returns>
    public static int[] Encode(IReadOnlyList<int> data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.Count == 0)
        {
            throw new ArgumentException("At least one data bit is required.", nameof(data));
        }

        if (data.Any(bit => bit is not (0 or 1)))
        {
            throw new ArgumentException("Bits must be 0 or 1.", nameof(data));
        }

        var count = data.Count;
        var interleaved = data.Reverse().ToArray();
        var parityOne = ComponentParity(data);
        var parityTwo = ComponentParity(interleaved);
        var result = new int[3 * count];
        for (var index = 0; index < count; index++)
        {
            result[index] = data[index];
            result[count + index] = parityOne[index];
            result[(2 * count) + index] = parityTwo[index];
        }

        return result;
    }

    /// <summary>Decodes channel log-likelihood ratios with iterative max-log BCJR components.</summary>
    /// <param name="channelLlr">Log-likelihood ratios for systematic, parity-one and parity-two streams.</param>
    /// <param name="dataLength">The number of data bits.</param>
    /// <param name="iterations">The number of turbo iterations.</param>
    /// <returns>The decoded data bits.</returns>
    public static int[] DecodeBpsk(IReadOnlyList<double> channelLlr, int dataLength, int iterations = 6)
    {
        ArgumentNullException.ThrowIfNull(channelLlr);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dataLength);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(iterations);
        if (channelLlr.Count != 3 * dataLength)
        {
            throw new ArgumentException("The channel vector has the wrong length.", nameof(channelLlr));
        }

        var systematic = new double[dataLength];
        var parityOne = new double[dataLength];
        var parityTwo = new double[dataLength];
        for (var index = 0; index < dataLength; index++)
        {
            systematic[index] = channelLlr[index];
            parityOne[index] = channelLlr[dataLength + index];
            parityTwo[index] = channelLlr[(2 * dataLength) + index];
        }

        var permutation = Permutation(dataLength);
        var systematicInterleaved = new double[dataLength];
        for (var index = 0; index < dataLength; index++)
        {
            systematicInterleaved[index] = systematic[permutation[index]];
        }

        var priorOne = new double[dataLength];
        var priorTwo = new double[dataLength];
        double[] extrinsicOne = [];
        for (var iteration = 0; iteration < iterations; iteration++)
        {
            extrinsicOne = DecodeComponent(systematic, parityOne, priorOne);
            for (var index = 0; index < dataLength; index++)
            {
                priorTwo[index] = extrinsicOne[permutation[index]];
            }

            var extrinsicTwo = DecodeComponent(systematicInterleaved, parityTwo, priorTwo);
            for (var index = 0; index < dataLength; index++)
            {
                priorOne[index] = extrinsicTwo[permutation[index]];
            }
        }

        var finalExtrinsic = DecodeComponent(systematic, parityOne, priorOne);
        var decoded = new int[dataLength];
        for (var index = 0; index < dataLength; index++)
        {
            var total = systematic[index] + priorOne[index] + finalExtrinsic[index];
            decoded[index] = total >= 0 ? 1 : 0;
        }

        return decoded;
    }

    private static int[] Permutation(int length)
    {
        return Enumerable.Range(0, length).Select(index => (length - 1) - index).ToArray();
    }

    private static int[] ComponentParity(IReadOnlyList<int> data)
    {
        var parity = new int[data.Count];
        var state = 0;
        for (var index = 0; index < data.Count; index++)
        {
            var bit = data[index] ^ state;
            parity[index] = bit;
            state = bit;
        }

        return parity;
    }

    private static double[] DecodeComponent(double[] systematic, double[] parity, double[] prior)
    {
        var length = systematic.Length;
        var alpha = new double[length + 1, 2];
        var beta = new double[length + 1, 2];
        alpha[0, 0] = 0;
        alpha[0, 1] = double.NegativeInfinity;

        for (var time = 0; time < length; time++)
        {
            alpha[time + 1, 0] = double.NegativeInfinity;
            alpha[time + 1, 1] = double.NegativeInfinity;
            for (var state = 0; state < 2; state++)
            {
                if (double.IsNegativeInfinity(alpha[time, state]))
                {
                    continue;
                }

                for (var input = 0; input < 2; input++)
                {
                    var output = input ^ state;
                    var next = output;
                    var metric = BranchMetric(systematic[time], prior[time], parity[time], input, output);
                    alpha[time + 1, next] = Math.Max(alpha[time + 1, next], alpha[time, state] + metric);
                }
            }
        }

        beta[length, 0] = 0;
        beta[length, 1] = 0;
        for (var time = length - 1; time >= 0; time--)
        {
            for (var state = 0; state < 2; state++)
            {
                var best = double.NegativeInfinity;
                for (var input = 0; input < 2; input++)
                {
                    var output = input ^ state;
                    var metric = BranchMetric(systematic[time], prior[time], parity[time], input, output);
                    best = Math.Max(best, metric + beta[time + 1, output]);
                }

                beta[time, state] = best;
            }
        }

        var extrinsic = new double[length];
        for (var time = 0; time < length; time++)
        {
            var bestZero = double.NegativeInfinity;
            var bestOne = double.NegativeInfinity;
            for (var state = 0; state < 2; state++)
            {
                if (double.IsNegativeInfinity(alpha[time, state]))
                {
                    continue;
                }

                for (var input = 0; input < 2; input++)
                {
                    var output = input ^ state;
                    var metric = BranchMetric(systematic[time], prior[time], parity[time], input, output);
                    var total = alpha[time, state] + metric + beta[time + 1, output];
                    if (input == 0)
                    {
                        bestZero = Math.Max(bestZero, total);
                    }
                    else
                    {
                        bestOne = Math.Max(bestOne, total);
                    }
                }
            }

            extrinsic[time] = (bestOne - bestZero) - systematic[time] - prior[time];
        }

        return extrinsic;
    }

    private static double BranchMetric(double systematic, double prior, double parity, int input, int output)
    {
        var inputSign = input == 1 ? 1 : -1;
        var outputSign = output == 1 ? 1 : -1;
        return 0.5 * ((systematic + prior) * inputSign + parity * outputSign);
    }
}
