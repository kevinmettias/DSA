using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Measure;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Domain.Science.Chemistry;

// Every atom may move in three directions, so a symmetry operation acts on all the displacements with character (atoms left
// in place) times (trace). Moving the molecule as a whole takes away the trace. Turning it takes away the determinant times
// the trace, because a mirror reverses the sense of a turn. Turning a linear molecule about its own axis moves nothing, so
// that turn is not taken away. The vibrations are what is left.
/// <summary>The vibrations of a molecule as a representation of its symmetry group.</summary>
public static class MolecularVibrations
{
    private const double Tolerance = 1e-9;
    private const int FewestAtoms = 2;
    private const string NotCarriedOntoItself = "The operations must carry a molecule of two separate atoms or more onto itself.";

    /// <summary>Computes the vibrations' character at each symmetry operation.</summary>
    /// <param name="operations">The molecule's point group, or a subgroup of it, as three-by-three matrices.</param>
    /// <param name="atoms">The atoms' positions, at least two, about a point that the operations fix.</param>
    /// <returns>The character; at the identity it is 3N − 6, or 3N − 5 for a linear molecule.</returns>
    /// <exception cref="ArgumentException">
    /// The operations are no point group, there are fewer than two atoms, two atoms share a place, or an operation moves an
    /// atom to an empty one.
    /// </exception>
    public static double[] Character(IReadOnlyList<double[,]> operations, IReadOnlyList<double[]> atoms)
    {
        ArgumentNullException.ThrowIfNull(atoms);
        PointGroupModels.RequirePointGroup(operations);

        if (!IsCarriedOntoItself(operations, atoms))
        {
            throw new ArgumentException(NotCarriedOntoItself, nameof(atoms));
        }

        var axis = Displacement(atoms[0], atoms[1]);
        var isLinear = atoms.All(atom => AreParallel(axis, Displacement(atoms[0], atom)));

        return [.. operations.Select(operation => At(operation, atoms, isLinear ? axis : null))];
    }

    // Each operation takes every atom to the place of exactly one atom, so no two atoms share a place.
    private static bool IsCarriedOntoItself(IReadOnlyList<double[,]> operations, IReadOnlyList<double[]> atoms) =>
        atoms.Count >= FewestAtoms
        && atoms.All(atom => atom.Length == PointGroupModels.SpatialDimension)
        && operations.All(operation => atoms.All(atom => atoms.Count(other => AreSame(Move(operation, atom), other)) == 1));

    // Two directions are parallel where the Cauchy-Schwarz inequality is an equality.
    private static bool AreParallel(double[] first, double[] second) =>
        (EuclideanInnerProduct.L2Norm(first) * EuclideanInnerProduct.L2Norm(second)) - Math.Abs(EuclideanInnerProduct.InnerProduct(first, second)) <= Tolerance;

    private static double At(double[,] operation, IReadOnlyList<double[]> atoms, double[]? linearAxis)
    {
        var trace = Enumerable.Range(0, atoms[0].Length).Sum(index => operation[index, index]);
        var fixedAtoms = atoms.Count(atom => AreSame(Move(operation, atom), atom));
        var idleAxis = linearAxis is null
            ? 0
            : EuclideanInnerProduct.InnerProduct(linearAxis, Move(operation, linearAxis)) / EuclideanInnerProduct.InnerProduct(linearAxis, linearAxis);

        return (fixedAtoms * trace) - trace - (RealMatrix.Determinant(operation) * (trace - idleAxis));
    }

    // Moving a position by the operation is one weighted step read backwards over the operation's matrix
    // (WeightedStep, Program Y proof B), summed over the columns in order as before.
    private static double[] Move(double[,] operation, double[] position) =>
        WeightedStep.BackOverEveryPair<PlusTimes<double>, double, ArrayWeights<double>>(new(operation), position);

    private static double[] Displacement(double[] from, double[] to) => [.. to.Zip(from, (end, start) => end - start)];

    private static bool AreSame(double[] first, double[] second) => EuclideanInnerProduct.L2Norm(Displacement(first, second)) <= Tolerance;
}
