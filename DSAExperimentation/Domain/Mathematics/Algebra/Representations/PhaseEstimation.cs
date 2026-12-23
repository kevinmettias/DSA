using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Quantum phase estimation for a one-qubit diagonal unitary.</summary>
public static class PhaseEstimation
{
    /// <summary>Runs phase estimation on an eigenstate of diag(e^{2πiφ0}, e^{2πiφ1}).</summary>
    /// <param name="phaseZero">The eigenphase in turns for |0⟩, in [0, 1).</param>
    /// <param name="phaseOne">The eigenphase in turns for |1⟩, in [0, 1).</param>
    /// <param name="precisionBits">The number of ancilla bits, at least 1.</param>
    /// <param name="eigenstate">The prepared eigenstate bit, 0 or 1.</param>
    /// <returns>The final state over ancillas (high bits) and target (bit 0).</returns>
    public static Complex[] Run(double phaseZero, double phaseOne, int precisionBits, int eigenstate = 0)
    {
        if (precisionBits < 1 || precisionBits > 8)
        {
            throw new ArgumentOutOfRangeException(nameof(precisionBits));
        }

        if (eigenstate is not (0 or 1))
        {
            throw new ArgumentOutOfRangeException(nameof(eigenstate));
        }

        if (double.IsNaN(phaseZero) || phaseZero < 0 || phaseZero >= 1
            || double.IsNaN(phaseOne) || phaseOne < 0 || phaseOne >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(phaseZero));
        }

        var size = 1 << (precisionBits + 1);
        var state = new Complex[size];
        state[eigenstate] = Complex.One;
        for (var bit = 1; bit <= precisionBits; bit++)
        {
            state = StateVectorSimulation.Hadamard(state, bit);
        }

        var phase = eigenstate == 0 ? phaseZero : phaseOne;
        for (var index = 0; index < size; index++)
        {
            if ((index & 1) != eigenstate)
            {
                continue;
            }

            var ancillas = index >> 1;
            double exponent = 0;
            for (var bit = 0; bit < precisionBits; bit++)
            {
                if (((ancillas >> bit) & 1) == 1)
                {
                    exponent += (1 << bit);
                }
            }

            var angle = 2 * Math.PI * phase * exponent;
            state[index] *= new Complex(Math.Cos(angle), Math.Sin(angle));
        }

        var ancillaVector = new Complex[1 << precisionBits];
        for (var ancilla = 0; ancilla < ancillaVector.Length; ancilla++)
        {
            ancillaVector[ancilla] = state[(ancilla << 1) | eigenstate];
        }

        var transformed = FourierTransformCircuit.Inverse(ancillaVector);
        var result = new Complex[size];
        for (var ancilla = 0; ancilla < transformed.Length; ancilla++)
        {
            result[(ancilla << 1) | eigenstate] = transformed[ancilla];
        }

        return result;
    }

    /// <summary>Returns the most likely ancilla integer after phase estimation.</summary>
    /// <param name="state">The state returned by Run.</param>
    /// <param name="precisionBits">The number of ancilla bits used.</param>
    /// <returns>The most likely measured ancilla integer.</returns>
    public static int PeakedOutcome(IReadOnlyList<Complex> state, int precisionBits)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(precisionBits);
        var size = 1 << (precisionBits + 1);
        if (state.Count != size)
        {
            throw new ArgumentException("State length does not match the precision.", nameof(state));
        }

        var best = 0;
        var bestProbability = -1.0;
        for (var ancilla = 0; ancilla < (1 << precisionBits); ancilla++)
        {
            var probability = state[ancilla << 1].SquaredMagnitude + state[(ancilla << 1) | 1].SquaredMagnitude;
            if (probability > bestProbability)
            {
                bestProbability = probability;
                best = ancilla;
            }
        }

        return best;
    }
}
