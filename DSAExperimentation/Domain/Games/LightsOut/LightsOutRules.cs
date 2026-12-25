using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Domain.Games.LightsOut;

// Playing Lights Out, and the game as a linear system. A light's state is a residue modulo the number
// of states, 0 for off, and a press adds one to each light its rule names. Presses commute and a
// button pressed once per state does nothing, so what matters is how many times each button is
// pressed, modulo the states: x presses of button j add x times the number of times j names light i
// to light i. A board goes dark exactly when, for every light, the presses add the negative of its
// state, so solving a board is solving M x = -b, where M's entry (i, j) counts how often button j
// advances light i, and b is the board (Anderson and Feil, 1998). When the number of states is prime
// the residues form a field and Gaussian elimination solves the system
// (Algorithms/LinearAlgebra/ModularLinearSystem); this states the system and nothing about solving it.
/// <summary>Lights Out with a number of light states: presses, and the linear system a board's solution solves.</summary>
/// <typeparam name="TStates">How many states a light cycles through, such as <see cref="TwoStateLights"/>.</typeparam>
public static class LightsOutRules<TStates>
    where TStates : struct, IModulus
{
    /// <summary>Presses a button once, advancing each light its rule names by one state.</summary>
    /// <param name="rule">The board's press rule.</param>
    /// <param name="lights">Each light's state, from 0 below the number of states; changed in place.</param>
    /// <param name="button">The button pressed.</param>
    public static void Press<TRule>(TRule rule, Span<int> lights, int button)
        where TRule : struct, IPressRule
    {
        var advanced = new List<int>();
        rule.AddLightsAdvancedBy(button, advanced);

        foreach (var light in advanced)
        {
            lights[light] = (int)((lights[light] + 1) % TStates.Value);
        }
    }

    /// <summary>Finds whether every light is off.</summary>
    /// <param name="lights">Each light's state.</param>
    /// <returns>Whether every state is 0.</returns>
    public static bool IsDark(ReadOnlySpan<int> lights) => !lights.ContainsAnyExcept(0);

    /// <summary>Builds the press matrix: entry (i, j) counts, modulo the states, how often button j advances light i.</summary>
    /// <param name="rule">The board's press rule.</param>
    /// <returns>A new matrix, a row for each light and a column for each button, which the caller owns.</returns>
    public static long[][] PressMatrix<TRule>(TRule rule)
        where TRule : struct, IPressRule
    {
        var matrix = new long[rule.LightCount][];
        var advanced = new List<int>();

        for (var light = 0; light < matrix.Length; light++)
        {
            matrix[light] = new long[rule.ButtonCount];
        }

        for (var button = 0; button < rule.ButtonCount; button++)
        {
            advanced.Clear();
            rule.AddLightsAdvancedBy(button, advanced);

            foreach (var light in advanced)
            {
                matrix[light][button] = (matrix[light][button] + 1) % TStates.Value;
            }
        }

        return matrix;
    }

    /// <summary>Finds what the presses must add to each light for the board to go dark: the negative of its state.</summary>
    /// <param name="lights">Each light's state, from 0 below the number of states.</param>
    /// <returns>A new array: for each light, the residue that brings it to 0.</returns>
    public static long[] DarkeningTarget(ReadOnlySpan<int> lights)
    {
        var target = new long[lights.Length];

        for (var light = 0; light < lights.Length; light++)
        {
            target[light] = (TStates.Value - lights[light]) % TStates.Value;
        }

        return target;
    }
}
