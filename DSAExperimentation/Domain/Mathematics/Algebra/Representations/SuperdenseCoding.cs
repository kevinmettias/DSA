using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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
            state = StateVectorSimulation.PauliX(state, 0);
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

        state = StateVectorSimulation.Cnot(state, control: 0, target: 1);
        state = StateVectorSimulation.Hadamard(state, 0);
        var best = 0;
        var bestProbability = 0.0;
        for (var index = 0; index < 4; index++)
        {
            if (StateVectorSimulation.Probability(state, index) > bestProbability)
            {
                bestProbability = StateVectorSimulation.Probability(state, index);
                best = index;
            }
        }

        return (best & 1, (best >> 1) & 1);
    }
}
