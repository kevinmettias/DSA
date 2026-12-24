using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite state-vector simulation of Shor's quantum order-finding subroutine.</summary>
public static class OrderFindingCircuit
{
    /// <summary>Runs the controlled modular-exponentiation and inverse-QFT circuit.</summary>
    /// <param name="a">The base coprime to the modulus.</param>
    /// <param name="modulus">The modulus greater than one.</param>
    /// <param name="precisionBits">The number of phase/control qubits, between 2 and 9.</param>
    /// <returns>The final joint state over control and work registers.</returns>
    public static Complex[] Run(int a, int modulus, int precisionBits = 4)
    {
        if (modulus <= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(modulus));
        }

        if (a <= 0 || a >= modulus)
        {
            throw new ArgumentOutOfRangeException(nameof(a));
        }

        if (precisionBits < 2 || precisionBits > 9)
        {
            throw new ArgumentOutOfRangeException(nameof(precisionBits));
        }

        if (GreatestCommonDivisor(a, modulus) != 1)
        {
            throw new ArgumentException("The base must be coprime to the modulus.", nameof(a));
        }

        var controlSize = 1 << precisionBits;
        var total = controlSize * modulus;
        var state = new Complex[total];
        var amplitude = 1.0 / Math.Sqrt(controlSize);
        for (var control = 0; control < controlSize; control++)
        {
            state[control * modulus + 1] = new Complex(amplitude, 0);
        }

        var multipliers = new int[precisionBits];
        long power = a % modulus;
        for (var bit = 0; bit < precisionBits; bit++)
        {
            multipliers[bit] = (int)power;
            power = (power * power) % modulus;
        }

        for (var bit = 0; bit < precisionBits; bit++)
        {
            var next = new Complex[total];
            var multiplier = multipliers[bit];
            for (var control = 0; control < controlSize; control++)
            {
                var active = ((control >> bit) & 1) == 1;
                var offset = control * modulus;
                for (var work = 0; work < modulus; work++)
                {
                    var value = state[offset + work];
                    if (value.SquaredMagnitude == 0)
                    {
                        continue;
                    }

                    var target = active ? (int)(((long)work * multiplier) % modulus) : work;
                    next[offset + target] += value;
                }
            }

            state = next;
        }

        for (var work = 0; work < modulus; work++)
        {
            var slice = new Complex[controlSize];
            for (var control = 0; control < controlSize; control++)
            {
                slice[control] = state[control * modulus + work];
            }

            var transformed = FourierTransformCircuit.Inverse(slice);
            for (var control = 0; control < controlSize; control++)
            {
                state[control * modulus + work] = transformed[control];
            }
        }

        return state;
    }

    /// <summary>Aggregates the control-register measurement probabilities over the work register.</summary>
    /// <param name="state">The final joint state returned by Run.</param>
    /// <param name="modulus">The modulus used by the circuit.</param>
    /// <param name="precisionBits">The number of control qubits.</param>
    /// <returns>One probability per control-register integer.</returns>
    public static double[] ControlProbabilities(Complex[] state, int modulus, int precisionBits)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (precisionBits < 1 || precisionBits > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(precisionBits));
        }

        var controlSize = 1 << precisionBits;
        if (state.Length != controlSize * modulus)
        {
            throw new ArgumentException("State dimensions do not match modulus and precision.", nameof(state));
        }

        var probabilities = new double[controlSize];
        for (var control = 0; control < controlSize; control++)
        {
            var offset = control * modulus;
            for (var work = 0; work < modulus; work++)
            {
                probabilities[control] += state[offset + work].SquaredMagnitude;
            }
        }

        return probabilities;
    }

    private static int GreatestCommonDivisor(int left, int right)
    {
        var first = Math.Abs(left);
        var second = Math.Abs(right);
        while (second != 0)
        {
            (first, second) = (second, first % second);
        }

        return first;
    }
}
