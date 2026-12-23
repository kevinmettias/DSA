using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Pure-state entanglement measures for finite qubit states.</summary>
public static class Entanglement
{
    /// <summary>The two-qubit pure-state concurrence C = 2|ad − bc|.</summary>
    /// <param name="state">The four-component state in |00⟩, |01⟩, |10⟩, |11⟩ order.</param>
    /// <returns>The concurrence in [0, 1].</returns>
    public static double PureConcurrence(IReadOnlyList<Complex> state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Count != 4)
        {
            throw new ArgumentException("Concurrence needs a two-qubit state vector.", nameof(state));
        }

        return 2.0 * (state[0] * state[3] - state[1] * state[2]).Magnitude;
    }
}
