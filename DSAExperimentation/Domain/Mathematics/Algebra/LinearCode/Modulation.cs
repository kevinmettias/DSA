namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>A complex baseband constellation point.</summary>
/// <param name="InPhase">The in-phase coordinate.</param>
/// <param name="Quadrature">The quadrature coordinate.</param>
public readonly record struct ConstellationPoint(double InPhase, double Quadrature)
{
    /// <summary>The instantaneous symbol power.</summary>
    public double Power => (InPhase * InPhase) + (Quadrature * Quadrature);

    /// <summary>The Euclidean distance to another point.</summary>
    /// <param name="other">The other constellation point.</param>
    /// <returns>The distance.</returns>
    public double DistanceTo(ConstellationPoint other)
    {
        var inPhase = InPhase - other.InPhase;
        var quadrature = Quadrature - other.Quadrature;
        return Math.Sqrt((inPhase * inPhase) + (quadrature * quadrature));
    }
}

/// <summary>BPSK, QPSK and square QAM constellations with hard-decision demapping.</summary>
public static class Modulation
{
    /// <summary>Maps a bit to a BPSK point on the real axis.</summary>
    /// <param name="bit">The bit, 0 or 1.</param>
    /// <returns>+1 for bit 0 and -1 for bit 1.</returns>
    public static ConstellationPoint Bpsk(int bit)
    {
        if (bit is not (0 or 1))
        {
            throw new ArgumentOutOfRangeException(nameof(bit), "A BPSK bit must be 0 or 1.");
        }

        return new ConstellationPoint(bit == 0 ? 1 : -1, 0);
    }

    /// <summary>
    /// Maps a Gray-coded QPSK symbol index to its constellation point: each bit signs one axis, so the
    /// labels of neighbouring points differ in one bit.
    /// </summary>
    /// <param name="symbolIndex">The two-bit symbol index in 0..3.</param>
    /// <returns>The QPSK point.</returns>
    public static ConstellationPoint Qpsk(int symbolIndex)
    {
        if (symbolIndex is < 0 or > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(symbolIndex), "A QPSK symbol index must be in 0..3.");
        }

        var inPhaseBit = (symbolIndex >> 1) & 1;
        var quadratureBit = symbolIndex & 1;
        return new ConstellationPoint(
            inPhaseBit == 0 ? 1 : -1,
            quadratureBit == 0 ? 1 : -1);
    }

    /// <summary>Maps a square QAM symbol index to odd-integer levels on both axes.</summary>
    /// <param name="bitsPerSymbol">An even number of bits per symbol, at least 2.</param>
    /// <param name="symbolIndex">The symbol index in 0..(2^bitsPerSymbol - 1).</param>
    /// <returns>The QAM constellation point.</returns>
    public static ConstellationPoint SquareQam(int bitsPerSymbol, int symbolIndex)
    {
        if (bitsPerSymbol < 2 || (bitsPerSymbol % 2) != 0 || bitsPerSymbol > 16)
        {
            throw new ArgumentOutOfRangeException(
                nameof(bitsPerSymbol), "Square QAM needs an even number of bits per symbol between 2 and 16.");
        }

        var symbolCount = 1 << bitsPerSymbol;
        if (symbolIndex < 0 || symbolIndex >= symbolCount)
        {
            throw new ArgumentOutOfRangeException(nameof(symbolIndex));
        }

        var half = bitsPerSymbol / 2;
        var mask = (1 << half) - 1;
        var inPhaseGray = (symbolIndex >> half) & mask;
        var quadratureGray = symbolIndex & mask;
        var levelsPerAxis = 1 << half;
        return new ConstellationPoint(
            Level(GrayToBinary(inPhaseGray), levelsPerAxis),
            Level(GrayToBinary(quadratureGray), levelsPerAxis));
    }

    /// <summary>Returns the whole square QAM constellation in symbol-index order.</summary>
    /// <param name="bitsPerSymbol">An even number of bits per symbol, at least 2.</param>
    /// <returns>The constellation points.</returns>
    public static IReadOnlyList<ConstellationPoint> SquareQamConstellation(int bitsPerSymbol)
    {
        if (bitsPerSymbol < 2 || (bitsPerSymbol % 2) != 0 || bitsPerSymbol > 16)
        {
            throw new ArgumentOutOfRangeException(
                nameof(bitsPerSymbol), "Square QAM needs an even number of bits per symbol between 2 and 16.");
        }

        var count = 1 << bitsPerSymbol;
        return Enumerable.Range(0, count)
            .Select(index => SquareQam(bitsPerSymbol, index))
            .ToList();
    }

    /// <summary>Finds the nearest point of a constellation to a received point.</summary>
    /// <param name="constellation">The constellation points.</param>
    /// <param name="received">The received point.</param>
    /// <returns>The index of the nearest symbol.</returns>
    public static int NearestSymbol(IReadOnlyList<ConstellationPoint> constellation, ConstellationPoint received)
    {
        ArgumentNullException.ThrowIfNull(constellation);
        if (constellation.Count == 0)
        {
            throw new ArgumentException("The constellation must not be empty.", nameof(constellation));
        }

        var bestIndex = 0;
        var bestDistance = double.PositiveInfinity;
        for (var index = 0; index < constellation.Count; index++)
        {
            var distance = constellation[index].DistanceTo(received);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestIndex = index;
            }
        }

        return bestIndex;
    }

    /// <summary>Returns the ideal bits per second per hertz for a modulation order.</summary>
    /// <param name="bitsPerSymbol">The number of bits carried by one symbol.</param>
    /// <returns>The spectral efficiency.</returns>
    public static double SpectralEfficiency(int bitsPerSymbol)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bitsPerSymbol);
        return bitsPerSymbol;
    }

    /// <summary>The bit error probability of coherent BPSK in AWGN as a function of Eb/N0.</summary>
    /// <param name="ebOverN0Linear">The linear signal-to-noise ratio Eb/N0, positive.</param>
    /// <returns>The bit error probability.</returns>
    public static double BpskErrorProbability(double ebOverN0Linear)
    {
        if (double.IsNaN(ebOverN0Linear) || ebOverN0Linear < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ebOverN0Linear));
        }

        return 0.5 * ComplementaryErrorFunction(Math.Sqrt(ebOverN0Linear));
    }

    private static double Level(int binary, int levelsPerAxis) => (2 * binary) - (levelsPerAxis - 1);

    private static int GrayToBinary(int gray)
    {
        var binary = 0;
        for (var shift = 0; gray > 0; shift++)
        {
            binary ^= gray;
            gray >>= 1;
        }

        return binary;
    }

    private static double ComplementaryErrorFunction(double x)
    {
        var t = 1 / (1 + (0.5 * x));
        double[] coefficients =
        [
            1.00002368, 0.37409196, 0.09678418, -0.18628806, 0.27886807,
            -1.13520398, 1.48851587, -0.82215223, 0.17087277,
        ];
        var polynomial = coefficients[^1];
        for (var index = coefficients.Length - 2; index >= 0; index--)
        {
            polynomial = (polynomial * t) + coefficients[index];
        }

        return t * Math.Exp((-x * x) - 1.26551223 + (t * polynomial));
    }
}
