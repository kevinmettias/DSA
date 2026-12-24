using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Domain.Science.Chemistry;

// A vibration pushes a degenerate state apart, to first order, when its symmetry type occurs in the symmetric square of the
// state's own, and it lowers the symmetry when that type is not the trivial one. Jahn and Teller found by going through the
// point groups that every nonlinear molecule has such a vibration for every degenerate state, and that a linear one has
// none. This does the search for one molecule rather than quoting the answer. Half-integer spin is not covered.
/// <summary>Jahn-Teller symmetry breaking, from a molecule's vibrations.</summary>
public static class JahnTeller
{
    /// <summary>Whether some vibration that lowers the symmetry couples to an electronic state to first order.</summary>
    /// <param name="operations">
    /// The molecule's point group. A linear molecule's is infinite, so give a finite subgroup that tells the types apart: for
    /// angular momentum Λ about the axis, one whose rotations have an order above 2Λ + 1.
    /// </param>
    /// <param name="atoms">The atoms' positions, about a point that the operations fix.</param>
    /// <param name="electronicState">The state's real character at each operation, in the same order.</param>
    /// <returns>
    /// True when symmetry lets such a vibration split the state, so that the symmetric arrangement is no minimum of the
    /// energy unless the coupling happens to vanish.
    /// </returns>
    public static bool PredictsDistortion(
        IReadOnlyList<double[,]> operations, IReadOnlyList<double[]> atoms, IReadOnlyList<double> electronicState)
    {
        var vibrations = MolecularVibrations.Character(operations, atoms);
        double[] trivial = [.. operations.Select(_ => 1.0)];
        var coupling = RealCharacter.SymmetricSquare(electronicState, PointGroupModels.SquareOf(operations));
        var symmetric = RealCharacter.Pairing(coupling, trivial) * RealCharacter.Pairing(vibrations, trivial);

        // The pairings are whole numbers up to rounding.
        return Math.Round(RealCharacter.Pairing(coupling, vibrations) - symmetric) > 0;
    }
}
