using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// The quantum circuit does not hand over the order r of a. Measuring it gives a number close to a multiple of 2^t / r,
// and the continued fraction of that number over 2^t then has a denominator that divides r. Some outcomes give too
// small a denominator, so the circuit is measured again until a power of a confirms the answer. An even order whose
// half power is not -1 gives a square root of 1 other than ±1, and that shares a factor with the composite.
// Nine bits read every order modulo 63 or less. Eight do not: no outcome of 256 reads as the order 40 modulo 41.
/// <summary>Shor's reduction of factoring to order finding, run on the simulated order-finding circuit.</summary>
public static class ShorReduction
{
    private const int PrecisionBits = 9;
    private const int LargestComposite = 63;
    private const int MeasurementLimit = 1000;

    /// <summary>Finds the multiplicative order of a base by measuring the order-finding circuit.</summary>
    /// <param name="a">The base, coprime to the modulus.</param>
    /// <param name="modulus">The modulus, at most 63.</param>
    /// <param name="seed">The seed of the simulated measurements.</param>
    /// <returns>The order and the number of measurements it took.</returns>
    public static (int Order, int Measurements) FindOrder(int a, int modulus, ulong seed = 1)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(modulus, LargestComposite);
        var probabilities = OrderFindingCircuit.ControlProbabilities(
            OrderFindingCircuit.Run(a, modulus, PrecisionBits), modulus, PrecisionBits);
        var random = new SplitMix64(seed);

        for (var measurement = 1; measurement <= MeasurementLimit; measurement++)
        {
            if (OrderFromOutcome(Measure(probabilities, ref random), PrecisionBits, a, modulus) is { } order)
            {
                return (order, measurement);
            }
        }

        throw new InvalidOperationException("No measurement gave the order.");
    }

    /// <summary>Reads the order off one measured value of the control register.</summary>
    /// <param name="outcome">The measured value.</param>
    /// <param name="precisionBits">The number of control qubits.</param>
    /// <param name="a">The base, coprime to the modulus.</param>
    /// <param name="modulus">The modulus greater than one.</param>
    /// <returns>The order, or null when this outcome does not reveal it.</returns>
    public static int? OrderFromOutcome(int outcome, int precisionBits, int a, int modulus)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(outcome);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(modulus, 1);
        long numerator = outcome;
        long remainder = 1L << precisionBits;
        var (previous, denominator) = (1L, 0L);

        // Each step of the Euclidean algorithm gives the denominator of the next convergent.
        while (remainder != 0)
        {
            var quotient = numerator / remainder;
            var next = (quotient * denominator) + previous;

            if (next >= modulus)
            {
                break;
            }

            (previous, denominator) = (denominator, next);
            (numerator, remainder) = (remainder, numerator % remainder);
        }

        var candidate = (int)denominator;
        return PowerModulo(a, candidate, modulus) == 1
            ? Enumerable.Range(1, candidate).First(divisor =>
                candidate % divisor == 0 && PowerModulo(a, divisor, modulus) == 1)
            : null;
    }

    /// <summary>Factors a small composite from the orders of its units.</summary>
    /// <param name="composite">The integer to factor, from 4 to 63.</param>
    /// <param name="seed">The seed of the simulated measurements.</param>
    /// <returns>
    /// Two factors, smaller first, or null when no order gives any: the integer is prime or a power of an odd prime.
    /// </returns>
    public static (int First, int Second)? Factor(int composite, ulong seed = 1)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(composite, 4);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(composite, LargestComposite);

        if (composite % 2 == 0)
        {
            return (2, composite / 2);
        }

        // A base that shares a factor would give the answer away without any order, so it is passed over.
        foreach (var a in Enumerable.Range(2, composite - 3).Where(a => GreatestCommonDivisor(a, composite) == 1))
        {
            var (order, _) = FindOrder(a, composite, seed);

            if (order % 2 != 0)
            {
                continue;
            }

            var factor = GreatestCommonDivisor(PowerModulo(a, order / 2, composite) - 1, composite);

            if (factor > 1 && factor < composite)
            {
                return (Math.Min(factor, composite / factor), Math.Max(factor, composite / factor));
            }
        }

        return null;
    }

    private static int Measure(double[] probabilities, ref SplitMix64 random)
    {
        var position = (random.Next() >> 11) * Math.ScaleB(1.0, -53);

        for (var outcome = 0; outcome < probabilities.Length; outcome++)
        {
            position -= probabilities[outcome];

            if (position < 0)
            {
                return outcome;
            }
        }

        return probabilities.Length - 1;
    }

    private static int PowerModulo(int value, int exponent, int modulus)
    {
        var result = 1L;

        for (var step = 0; step < exponent; step++)
        {
            result = result * value % modulus;
        }

        return (int)result;
    }

    private static int GreatestCommonDivisor(int left, int right) =>
        right == 0 ? left : GreatestCommonDivisor(right, left % right);
}
