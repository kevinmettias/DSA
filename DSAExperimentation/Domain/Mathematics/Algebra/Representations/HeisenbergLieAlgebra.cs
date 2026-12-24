namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Position X, momentum P and a central element Z, with [X,P] = Z and every other bracket of them zero. Quantum
// mechanics is a representation in which Z acts as the number iħ.
/// <summary>The Heisenberg Lie algebra on the basis X, P, Z, and the Lie laws for a table of structure constants.</summary>
public static class HeisenbergLieAlgebra
{
    /// <summary>The structure constants: entry [i][j][k] is the coefficient of basis element k in [i, j].</summary>
    /// <returns>A new table.</returns>
    public static long[][][] StructureConstants() =>
    [
        [[0, 0, 0], [0, 0, 1], [0, 0, 0]],
        [[0, 0, -1], [0, 0, 0], [0, 0, 0]],
        [[0, 0, 0], [0, 0, 0], [0, 0, 0]],
    ];

    /// <summary>Extends a table of structure constants to a bracket of any two elements.</summary>
    /// <param name="constants">The structure constants.</param>
    /// <param name="left">The coefficients of the first element.</param>
    /// <param name="right">The coefficients of the second element.</param>
    /// <returns>The coefficients of [left, right].</returns>
    public static long[] Bracket(long[][][] constants, IReadOnlyList<long> left, IReadOnlyList<long> right)
    {
        ArgumentNullException.ThrowIfNull(constants);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var result = new long[constants.Length];

        for (var first = 0; first < constants.Length; first++)
        {
            for (var second = 0; second < constants.Length; second++)
            {
                for (var target = 0; target < constants.Length; target++)
                {
                    result[target] += left[first] * right[second] * constants[first][second][target];
                }
            }
        }

        return result;
    }

    /// <summary>Checks that a table is antisymmetric and satisfies [x,[y,z]] + [y,[z,x]] + [z,[x,y]] = 0.</summary>
    /// <param name="constants">The structure constants.</param>
    /// <returns>True when they define a Lie algebra.</returns>
    public static bool SatisfiesLieAxioms(long[][][] constants)
    {
        ArgumentNullException.ThrowIfNull(constants);
        long[][] basis =
            [.. constants.Select((_, index) => constants.Select((_, other) => other == index ? 1L : 0L).ToArray())];

        // The bracket is linear in each argument, so both laws hold everywhere when they hold on the basis.
        return basis.All(first => basis.All(second =>
            Sum(Of(first, second), Of(second, first)).All(entry => entry == 0)
            && basis.All(third => Sum(
                Of(first, Of(second, third)),
                Of(second, Of(third, first)),
                Of(third, Of(first, second))).All(entry => entry == 0))));

        long[] Of(long[] left, long[] right) => Bracket(constants, left, right);

        static long[] Sum(params long[][] terms) =>
            [.. terms[0].Select((_, index) => terms.Sum(term => term[index]))];
    }

    /// <summary>Represents xX + pP + zZ as a strictly upper triangular matrix, where the bracket is the commutator.</summary>
    /// <param name="element">The coefficients x, p and z.</param>
    /// <returns>The rows of the 3×3 matrix.</returns>
    public static long[][] Matrix(IReadOnlyList<long> element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (element.Count != 3)
        {
            throw new ArgumentException("An element has three coefficients.", nameof(element));
        }

        return [[0, element[0], element[2]], [0, 0, element[1]], [0, 0, 0]];
    }
}
