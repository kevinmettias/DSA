using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Position X, momentum P and a central element Z, with [X,P] = Z and every other bracket of them zero. Quantum
// mechanics is a representation in which Z acts as the number iħ.
/// <summary>The Heisenberg Lie algebra on the basis X, P, Z.</summary>
public static class HeisenbergLieAlgebra
{
    /// <summary>The algebra, by its brackets.</summary>
    public static FiniteLieAlgebra<Rational, Rational> Algebra { get; } = new(
    [
        [[0, 0, 0], [0, 0, 1], [0, 0, 0]],
        [[0, 0, -1], [0, 0, 0], [0, 0, 0]],
        [[0, 0, 0], [0, 0, 0], [0, 0, 0]],
    ]);

    /// <summary>Represents xX + pP + zZ as a strictly upper triangular matrix, where the bracket is the commutator.</summary>
    /// <param name="element">The coefficients x, p and z.</param>
    /// <returns>The 3×3 matrix, row after row.</returns>
    public static Rational[] Matrix(IReadOnlyList<Rational> element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (element.Count != 3)
        {
            throw new ArgumentException("An element has three coefficients.", nameof(element));
        }

        return [0, element[0], element[2], 0, 0, element[1], 0, 0, 0];
    }
}
