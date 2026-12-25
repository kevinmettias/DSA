using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// A gate set is universal for one qubit when its products come as close as wanted to every rotation. The Clifford gates
// H and S are not: their products are 24 rotations and no more. Replacing S by its square root T makes the number of
// products grow without end, and the best product for a target then gets closer as words get longer.
/// <summary>The Clifford+T gate set and the rotations that words over single-qubit gates reach.</summary>
public static class UniversalGateSets
{
    private const double SameRotation = 1e-9;

    /// <summary>The Clifford+T gate set: H, S, T and CNOT.</summary>
    public static IReadOnlyList<string> CliffordT { get; } = ["H", "S", "T", "CNOT"];

    /// <summary>Counts the different rotations among the products of at most so many gates.</summary>
    /// <param name="gates">The single-qubit gates.</param>
    /// <param name="maximumLength">The greatest number of gates in a product.</param>
    /// <returns>The number of products that differ by more than a global phase, with the identity.</returns>
    public static int ReachableRotations(IReadOnlyList<ComplexMatrix2> gates, int maximumLength)
    {
        ArgumentNullException.ThrowIfNull(gates);
        ArgumentOutOfRangeException.ThrowIfNegative(maximumLength);
        var reached = new List<ComplexMatrix2> { ComplexMatrix2.Identity };
        var start = 0;

        for (var length = 0; length < maximumLength && start < reached.Count; length++)
        {
            var end = reached.Count;

            for (; start < end; start++)
            {
                foreach (var gate in gates)
                {
                    var product = gate * reached[start];

                    if (!reached.Exists(other => IsSameRotation(other, product)))
                    {
                        reached.Add(product);
                    }
                }
            }
        }

        return reached.Count;
    }

    // Two unitary matrices agree up to a phase exactly when A†B is a multiple of the identity. How far it is from one
    // grows as the angle between the rotations. The trace of A†B only shrinks as the square of that angle, and rounding
    // would hide a small one.
    private static bool IsSameRotation(ComplexMatrix2 left, ComplexMatrix2 right)
    {
        var turn = new ComplexMatrix2(
            Complex.Conjugate(left.A),
            Complex.Conjugate(left.C),
            Complex.Conjugate(left.B),
            Complex.Conjugate(left.D)) * right;

        return turn.B.Magnitude < SameRotation
            && turn.C.Magnitude < SameRotation
            && (turn.A - turn.D).Magnitude < SameRotation;
    }
}
