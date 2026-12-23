namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>Mutual information, the data-processing inequality, capacity and rate-distortion.</summary>
public static class InformationMeasures
{
    /// <summary>The binary entropy H_b(p) in bits.</summary>
    /// <param name="probability">A probability in [0, 1].</param>
    /// <returns>The binary entropy.</returns>
    public static double BinaryEntropy(double probability)
    {
        if (probability < 0.0 || probability > 1.0 || double.IsNaN(probability))
        {
            throw new ArgumentOutOfRangeException(nameof(probability), probability, "Probability must be in [0, 1].");
        }

        if (probability == 0.0 || probability == 1.0)
        {
            return 0.0;
        }

        return -probability * Math.Log2(probability) - ((1.0 - probability) * Math.Log2(1.0 - probability));
    }

    /// <summary>Computes the mutual information I(X; Y) from a finite joint distribution.</summary>
    /// <param name="joint">The joint probabilities p(x, y), summing to one.</param>
    /// <returns>The mutual information in bits.</returns>
    public static double MutualInformation(double[,] joint)
    {
        ArgumentNullException.ThrowIfNull(joint);
        var rows = joint.GetLength(0);
        var columns = joint.GetLength(1);
        var rowMarginal = new double[rows];
        var columnMarginal = new double[columns];
        var total = 0.0;

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var probability = joint[row, column];
                if (!double.IsFinite(probability) || probability < 0.0)
                {
                    throw new ArgumentException("Joint probabilities must be finite and nonnegative.", nameof(joint));
                }

                rowMarginal[row] += probability;
                columnMarginal[column] += probability;
                total += probability;
            }
        }

        if (Math.Abs(total - 1.0) > 1e-9)
        {
            throw new ArgumentException("The joint distribution must sum to one.", nameof(joint));
        }

        var mutual = 0.0;
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var probability = joint[row, column];
                if (probability > 0.0)
                {
                    mutual += probability * Math.Log2(probability / (rowMarginal[row] * columnMarginal[column]));
                }
            }
        }

        return mutual;
    }

    /// <summary>The entropy H(X) of the row marginal of a joint distribution.</summary>
    /// <param name="joint">The joint distribution p(x, y).</param>
    /// <returns>The marginal entropy in bits.</returns>
    public static double MarginalEntropy(double[,] joint)
    {
        ArgumentNullException.ThrowIfNull(joint);
        var marginal = new double[joint.GetLength(0)];

        for (var row = 0; row < marginal.Length; row++)
        {
            for (var column = 0; column < joint.GetLength(1); column++)
            {
                marginal[row] += joint[row, column];
            }
        }

        return ShannonEntropy.Of(marginal);
    }

    /// <summary>
    /// The data-processing inequality I(X; Z) ≤ I(X; Y) for a Markov chain X → Y → Z formed by
    /// pushing a joint law through a channel p(z | y).
    /// </summary>
    /// <param name="jointXY">The joint distribution p(x, y).</param>
    /// <param name="channelYZ">The row-stochastic channel p(z | y).</param>
    /// <returns>The mutual information I(X; Z).</returns>
    public static double MutualInformationThroughChannel(double[,] jointXY, double[][] channelYZ)
    {
        ArgumentNullException.ThrowIfNull(jointXY);
        ArgumentNullException.ThrowIfNull(channelYZ);
        var rows = jointXY.GetLength(0);
        var columns = jointXY.GetLength(1);
        var outputs = channelYZ[0].Length;
        var jointXZ = new double[rows, outputs];

        for (var row = 0; row < rows; row++)
        {
            for (var middle = 0; middle < columns; middle++)
            {
                for (var output = 0; output < outputs; output++)
                {
                    jointXZ[row, output] += jointXY[row, middle] * channelYZ[middle][output];
                }
            }
        }

        return MutualInformation(jointXZ);
    }

    /// <summary>The capacity of the binary symmetric channel, 1 − H_b(p).</summary>
    /// <param name="crossoverProbability">The bit-flip probability.</param>
    /// <returns>The channel capacity in bits per channel use.</returns>
    public static double BinarySymmetricCapacity(double crossoverProbability) =>
        1.0 - BinaryEntropy(crossoverProbability);

    /// <summary>The capacity of the binary erasure channel, 1 − p.</summary>
    /// <param name="erasureProbability">The erasure probability.</param>
    /// <returns>The capacity in bits per channel use.</returns>
    public static double BinaryErasureCapacity(double erasureProbability)
    {
        if (erasureProbability < 0.0 || erasureProbability > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(erasureProbability));
        }

        return 1.0 - erasureProbability;
    }

    /// <summary>The rate-distortion function of the uniform binary source under Hamming distortion.</summary>
    /// <param name="distortion">The allowed distortion in [0, 0.5].</param>
    /// <returns>The rate in bits.</returns>
    public static double BinaryRateDistortion(double distortion)
    {
        if (distortion < 0.0 || distortion > 0.5)
        {
            throw new ArgumentOutOfRangeException(nameof(distortion), distortion, "Distortion must be in [0, 0.5].");
        }

        return 1.0 - BinaryEntropy(distortion);
    }
}
