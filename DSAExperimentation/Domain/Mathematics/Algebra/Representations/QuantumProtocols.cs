using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Quantum teleportation on a three-qubit state vector.</summary>
public static class Teleportation
{
    /// <summary>Teleports a one-qubit state through a Bell pair and returns the four branch states.</summary>
    /// <param name="input">A normalized two-component state vector.</param>
    /// <returns>The corrected teleported state for each two-bit Bell-measurement outcome.</returns>
    public static Complex[][] AllOutcomes(IReadOnlyList<Complex> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.Count != 2)
        {
            throw new ArgumentException("Teleportation takes a one-qubit state.", nameof(input));
        }

        var root = 1.0 / Math.Sqrt(2);
        var state = new Complex[8];
        // Qubit 0 is the input; qubits 1 and 2 hold the Bell pair.
        state[0] = input[0] * root;
        state[6] = input[0] * root;
        state[1] = input[1] * root;
        state[7] = input[1] * root;
        state = QuantumComputing.Cnot(state, control: 0, target: 1);
        state = QuantumComputing.Hadamard(state, 0);

        var results = new List<Complex[]>();
        for (var outcome = 0; outcome < 4; outcome++)
        {
            var projected = new Complex[8];
            var norm = 0.0;
            for (var index = 0; index < 8; index++)
            {
                var measured = index & 3;
                if (measured == outcome)
                {
                    projected[index] = state[index];
                    norm += state[index].SquaredMagnitude;
                }
            }

            if (norm <= 1e-15)
            {
                results.Add([Complex.Zero, Complex.Zero]);
                continue;
            }

            var scale = 1.0 / Math.Sqrt(norm);
            for (var index = 0; index < 8; index++)
            {
                projected[index] *= scale;
            }

            var outcomeOne = (outcome >> 1) & 1;
            var outcomeZero = outcome & 1;
            if (outcomeOne == 1)
            {
                projected = QuantumComputing.PauliX(projected, 2);
            }

            if (outcomeZero == 1)
            {
                for (var index = 0; index < 8; index++)
                {
                    if ((index & (1 << 2)) != 0)
                    {
                        projected[index] = -projected[index];
                    }
                }
            }

            results.Add([projected[outcome], projected[outcome | (1 << 2)]]);
        }

        return [.. results];
    }
}

/// <summary>Superdense coding: two classical bits encoded into one qubit of a Bell pair.</summary>
public static class SuperdenseCoding
{
    /// <summary>Encodes two bits onto a Bell pair and decodes the resulting basis state.</summary>
    /// <param name="firstBit">The first classical bit.</param>
    /// <param name="secondBit">The second classical bit.</param>
    /// <returns>The two recovered bits.</returns>
    public static (int FirstBit, int SecondBit) RoundTrip(int firstBit, int secondBit)
    {
        if (firstBit is not (0 or 1) || secondBit is not (0 or 1))
        {
            throw new ArgumentOutOfRangeException(nameof(firstBit), "Superdense bits must be 0 or 1.");
        }

        var root = 1.0 / Math.Sqrt(2);
        Complex[] state = [new(root, 0), Complex.Zero, Complex.Zero, new(root, 0)];
        if (secondBit == 1)
        {
            state = QuantumComputing.PauliX(state, 0);
        }

        if (firstBit == 1)
        {
            for (var index = 0; index < 4; index++)
            {
                if ((index & 1) != 0)
                {
                    state[index] = -state[index];
                }
            }
        }

        state = QuantumComputing.Cnot(state, control: 0, target: 1);
        state = QuantumComputing.Hadamard(state, 0);
        var best = 0;
        var bestProbability = 0.0;
        for (var index = 0; index < 4; index++)
        {
            if (QuantumComputing.Probability(state, index) > bestProbability)
            {
                bestProbability = QuantumComputing.Probability(state, index);
                best = index;
            }
        }

        return (best & 1, (best >> 1) & 1);
    }
}

/// <summary>Quantum phase estimation for a one-qubit diagonal unitary.</summary>
public static class QuantumPhaseEstimation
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
            state = QuantumComputing.Hadamard(state, bit);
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

        var transformed = QuantumFourierTransform.Inverse(ancillaVector);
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
