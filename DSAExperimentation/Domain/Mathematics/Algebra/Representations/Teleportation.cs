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
        state = StateVectorSimulation.Cnot(state, control: 0, target: 1);
        state = StateVectorSimulation.Hadamard(state, 0);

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
                projected = StateVectorSimulation.PauliX(projected, 2);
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
