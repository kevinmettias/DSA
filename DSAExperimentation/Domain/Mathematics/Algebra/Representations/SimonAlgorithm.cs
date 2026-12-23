namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The measurement distribution of Simon's period-finding subroutine.</summary>
public static class SimonAlgorithm
{
    /// <summary>
    /// Computes the outcome distribution over the Hadamard register y for a periodic two-to-one
    /// function with a given period, by the standard Hadamard-oracle-Hadamard amplitudes.
    /// </summary>
    /// <param name="inputBits">The input register width n, at most 6.</param>
    /// <param name="functionValues">The function table f(x) for x in 0 .. 2^n−1.</param>
    /// <returns>Probabilities over y in 0 .. 2^n−1 after tracing out the output register.</returns>
    public static double[] OutcomeDistribution(int inputBits, IReadOnlyList<int> functionValues)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(inputBits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(inputBits, 6);
        ArgumentNullException.ThrowIfNull(functionValues);
        var size = 1 << inputBits;
        if (functionValues.Count != size)
        {
            throw new ArgumentException("The function table must have 2^n entries.", nameof(functionValues));
        }

        var outputValues = functionValues.Distinct().Order().ToArray();
        var outputIndex = outputValues.Select((value, index) => (value, index)).ToDictionary(pair => pair.value, pair => pair.index);
        var amplitudes = new double[size, outputValues.Length];
        var inverse = 1.0 / size;

        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var parity = System.Numerics.BitOperations.PopCount((uint)(x & y)) & 1;
                var sign = parity == 0 ? 1.0 : -1.0;
                amplitudes[y, outputIndex[functionValues[x]]] += sign * inverse;
            }
        }

        var probabilities = new double[size];
        for (var y = 0; y < size; y++)
        {
            for (var output = 0; output < outputValues.Length; output++)
            {
                probabilities[y] += amplitudes[y, output] * amplitudes[y, output];
            }
        }

        return probabilities;
    }
}
