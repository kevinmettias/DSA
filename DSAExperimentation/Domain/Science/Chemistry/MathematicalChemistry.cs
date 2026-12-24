using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;
using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;
using DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Domain.Science.Biochemistry;
using Complex = System.Numerics.Complex;

namespace DSAExperimentation.Domain.Science.Chemistry;

// A rotation that maps a lattice to itself is an integer matrix in a basis of the lattice, so a rotation of order n in the
// plane needs an integer two-by-two matrix whose eigenvalues are primitive n-th roots of unity. Their least polynomial has
// the totient of n as its degree, so the totient must be at most two. In space the axis is a lattice direction and the
// plane across it holds a lattice of its own, which gives the same orders.
/// <summary>The crystallographic restriction on allowed lattice rotation orders.</summary>
public static class CrystallographicRestriction
{
    private const int PlaneDimension = 2;

    // The totient of n is at least the square root of n/2, so no order above 8 has a totient of two or less.
    private const int LargestCandidate = 2 * PlaneDimension * PlaneDimension;

    /// <summary>The rotation orders a lattice in the plane or in space allows, ascending.</summary>
    public static IReadOnlyList<int> AllowedRotationOrders { get; } = [.. Enumerable.Range(1, LargestCandidate).Where(IsAllowed)];

    /// <summary>Whether a rotation order is permitted in a lattice.</summary>
    /// <param name="order">The rotation order.</param>
    /// <returns>True when an integer matrix of the plane has that order.</returns>
    public static bool IsAllowed(int order) => order > 0 && EulerTotient.Of(order) <= PlaneDimension;

    /// <summary>The trace 2 cos(2π/order) of a rotation by 2π/order.</summary>
    /// <param name="order">The positive rotation order.</param>
    /// <returns>The rotation trace.</returns>
    public static double RotationTrace(int order)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);
        return 2.0 * Math.Cos(2.0 * Math.PI / order);
    }
}

/// <summary>Finite molecular point-group and crystallographic space-group models.</summary>
public static class PointGroupModels
{
    internal const int SpatialDimension = 3;
    private const double ProductTolerance = 1e-9;
    private const string NotAPointGroup = "The operations do not form a point group.";

    /// <summary>Builds the 3D rotation matrix for a cyclic point-group element.</summary>
    /// <param name="order">The cyclic group order, at least three.</param>
    /// <param name="generatorPower">The generator exponent.</param>
    /// <returns>The three-by-three orthogonal rotation matrix.</returns>
    public static double[,] CyclicRotation(int order, int generatorPower)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(order, 2);
        var angle = 2.0 * Math.PI * generatorPower / order;
        var cosine = Math.Cos(angle);
        var sine = Math.Sin(angle);
        return new double[,]
        {
            { cosine, -sine, 0 },
            { sine, cosine, 0 },
            { 0, 0, 1 },
        };
    }

    /// <summary>The cyclic point group C_n, every rotation by a multiple of 2π/n about one axis.</summary>
    /// <param name="order">The cyclic order, at least two.</param>
    /// <returns>The group's rotation matrices.</returns>
    public static IReadOnlyList<double[,]> Cyclic(int order)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(order, 2);
        return [.. Enumerable.Range(0, order).Select(power => CyclicRotation(order, power))];
    }

    /// <summary>Checks that symmetry operations form a point group: a finite subgroup of O(3).</summary>
    /// <param name="operations">The operations as three-by-three matrices.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when each operation is orthogonal and the product of any two is among them.</returns>
    public static bool IsPointGroup(IReadOnlyList<double[,]> operations, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(operations);
        return operations.All(operation => operation.GetLength(0) == SpatialDimension) && OrthogonalGroup.IsFiniteSubgroup(operations, tolerance);
    }

    // For each operation of a point group, the index of the operation that doing it twice amounts to.
    internal static int[] SquareOf(IReadOnlyList<double[,]> operations)
    {
        double[][,] listed = [.. operations];

        return [.. listed.Select(operation => RealMatrix.Product(operation, operation))
            .Select(square => Array.FindIndex(listed, other => RealMatrix.AreClose(square, other, ProductTolerance)))];
    }

    internal static void RequirePointGroup(IReadOnlyList<double[,]> operations)
    {
        if (!IsPointGroup(operations))
        {
            throw new ArgumentException(NotAPointGroup, nameof(operations));
        }
    }
}

/// <summary>Finite p4 crystallographic group model Z_n² ⋊ C_4.</summary>
public sealed class CrystallographicGroupModel
{
    /// <summary>Builds the p4 wallpaper group on a finite lattice torus.</summary>
    /// <param name="latticeSize">The torus side length, at least two.</param>
    public CrystallographicGroupModel(int latticeSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(latticeSize, 2);
        LatticeSize = latticeSize;
    }

    /// <summary>The lattice torus side length.</summary>
    public int LatticeSize { get; }

    /// <summary>The number of translation-subgroup elements n².</summary>
    public int TranslationSubgroupSize => LatticeSize * LatticeSize;

    /// <summary>The point-group order 4.</summary>
    public int PointGroupOrder => 4;

    /// <summary>The total group order 4 n².</summary>
    public int Order => TranslationSubgroupSize * PointGroupOrder;

    /// <summary>The whole group: every translation of the torus with every quarter turn.</summary>
    public FiniteGroup<(int X, int Y, int Rotation)> Group => new(
        [.. Translations.Elements.SelectMany(translation => QuarterTurns.Elements.Select(turns => (translation.X, translation.Y, turns)))],
        Multiply);

    // The translations Z_n² and the point group C4, each under its own addition.
    private FiniteGroup<(int X, int Y)> Translations => new(
        [.. Enumerable.Range(0, LatticeSize).SelectMany(x => Enumerable.Range(0, LatticeSize).Select(y => (x, y)))],
        (left, right) => (Mod(left.X + right.X), Mod(left.Y + right.Y)));

    private FiniteGroup<int> QuarterTurns => new([.. Enumerable.Range(0, PointGroupOrder)], (left, right) => TurnsModuloFour(left + right));

    /// <summary>Multiplies two (x, y, rotation) group elements modulo the torus.</summary>
    /// <param name="left">The left element.</param>
    /// <param name="right">The right element.</param>
    /// <returns>The product element.</returns>
    public (int X, int Y, int Rotation) Multiply(
        (int X, int Y, int Rotation) left, (int X, int Y, int Rotation) right)
    {
        var (rotatedX, rotatedY) = Rotate(right.X, right.Y, left.Rotation);
        var x = Mod(left.X + rotatedX);
        var y = Mod(left.Y + rotatedY);
        var rotation = TurnsModuloFour(left.Rotation + right.Rotation);
        return (x, y, rotation);
    }

    // A quarter turn sends (x, y) to (-y, x), and four of them are none.
    private (int X, int Y) Rotate(int x, int y, int rotation) => TurnsModuloFour(rotation) switch
    {
        0 => (Mod(x), Mod(y)),
        1 => (Mod(-y), Mod(x)),
        2 => (Mod(-x), Mod(-y)),
        _ => (Mod(y), Mod(-x)),
    };

    // The low two bits, which read a negative number of turns the right way round.
    private static int TurnsModuloFour(int turns) => turns & 3;

    /// <summary>Checks that 1 → Z_n² → G → C4 → 1 is a short exact sequence.</summary>
    /// <returns>True when the translations are the kernel of the map to the quarter turns, and it reaches all four.</returns>
    public bool IsShortExactExtension() => ShortExactSequence.IsExact(
        Translations, Group, QuarterTurns, translation => (translation.X, translation.Y, Rotation: 0), element => element.Rotation);

    private int Mod(int value)
    {
        var result = value % LatticeSize;
        return result < 0 ? result + LatticeSize : result;
    }
}

// The hydrogen atom has a symmetry larger than the rotations, SO(4), which is two copies of SU(2) up to sign. The orbitals
// of shell n are one irreducible representation of it, spin (n − 1)/2 of each copy, and a rotation in space acts on both
// copies at once. Splitting that product under the rotations gives the subshells s, p, d, ... of the shell. That the atom has
// this symmetry is taken from physics and not derived.
/// <summary>Electron shells and their capacities, from the hydrogen atom's symmetry.</summary>
public static class ShellFilling
{
    private const int SpinStates = 2;

    /// <summary>The angular momenta of a shell's subshells.</summary>
    /// <param name="shellNumber">The principal shell number n, positive.</param>
    /// <returns>The angular momenta, ascending: 0 for s, 1 for p, 2 for d.</returns>
    public static IReadOnlyList<int> Subshells(int shellNumber)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(shellNumber);
        var twiceSpin = shellNumber - 1;

        return [.. SpinDecomposition.OfProduct(twiceSpin, twiceSpin).Select(twiceMomentum => twiceMomentum / 2)];
    }

    /// <summary>The electron capacity of a shell, added up over its subshells.</summary>
    /// <param name="shellNumber">The principal shell number n, positive.</param>
    /// <returns>Two electrons for each of a subshell's 2l + 1 orbitals.</returns>
    public static int Capacity(int shellNumber) =>
        Subshells(shellNumber).Sum(angularMomentum => SpinStates * SpinDecomposition.Weights(2 * angularMomentum).Count);
}

/// <summary>Exterior-algebra sign of a Slater determinant orbital ordering.</summary>
public static class SlaterDeterminant
{
    /// <summary>The permutation sign of an orbital ordering.</summary>
    /// <param name="orbitalOrder">A permutation of orbital indices.</param>
    /// <returns>+1 or -1 under antisymmetric orbital exchange.</returns>
    public static int PermutationSign(IReadOnlyList<int> orbitalOrder)
    {
        ArgumentNullException.ThrowIfNull(orbitalOrder);
        return PermutationCycles.Sign(Permutation.FromImages([.. orbitalOrder]));
    }
}

/// <summary>Hückel Hamiltonian and reaction-network stoichiometric boundary witnesses.</summary>
public static class HuckelHamiltonian
{
    /// <summary>Builds the Hückel matrix αI + βA from a molecular adjacency matrix.</summary>
    /// <param name="adjacency">The molecular graph adjacency matrix.</param>
    /// <param name="alpha">The Coulomb integral α.</param>
    /// <param name="beta">The resonance integral β.</param>
    /// <returns>The symmetric Hückel Hamiltonian.</returns>
    public static double[,] Matrix(double[,] adjacency, double alpha = 0.0, double beta = -1.0)
    {
        ArgumentNullException.ThrowIfNull(adjacency);
        var size = adjacency.GetLength(0);
        if (size == 0 || adjacency.GetLength(1) != size)
        {
            throw new ArgumentException("Adjacency must be a nonempty square matrix.", nameof(adjacency));
        }

        return RealMatrix.Tabulate(size, size, (row, column) => (row == column ? alpha : 0.0) + (beta * adjacency[row, column]));
    }
}

/// <summary>Reaction-network stoichiometric boundary operator and mass-balance kernel check.</summary>
public static class ReactionBoundary
{
    /// <summary>Builds the species-by-reaction stoichiometric matrix from reactant/product species.</summary>
    /// <param name="speciesCount">The number of species, positive.</param>
    /// <param name="reactions">Each reaction's reactant and product species indices.</param>
    /// <returns>The stoichiometric boundary matrix.</returns>
    public static double[,] StoichiometricMatrix(
        int speciesCount, IReadOnlyList<(int[] Reactants, int[] Products)> reactions)
    {
        ArgumentNullException.ThrowIfNull(reactions);
        var net = SignedIncidence.Of(speciesCount, reactions);
        return RealMatrix.Tabulate(speciesCount, reactions.Count, (species, reaction) => net[species, reaction]);
    }

    /// <summary>Checks whether a flux vector lies in the mass-balance kernel S·v = 0.</summary>
    /// <param name="stoichiometry">The stoichiometric matrix.</param>
    /// <param name="fluxes">The reaction fluxes.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when every species balance vanishes.</returns>
    public static bool IsMassBalanced(
        double[,] stoichiometry, IReadOnlyList<double> fluxes, double tolerance = 1e-9) =>
        MetabolicModels.IsSteadyState(stoichiometry, fluxes, tolerance);
}

/// <summary>Representation-theory selection rule via irrep tensor-product fusion.</summary>
public static class SelectionRules
{
    private static readonly S3Representation[] Irreps =
    [
        new(1, 0, 0),
        new(0, 1, 0),
        new(0, 0, 1),
    ];

    /// <summary>Checks whether Γ_first ⊗ Γ_second ⊗ Γ_dipole contains the trivial irrep.</summary>
    /// <param name="firstIrrep">Integral irrep index 0 (trivial), 1 (sign) or 2 (standard).</param>
    /// <param name="secondIrrep">The second irrep index.</param>
    /// <param name="dipoleIrrep">The dipole operator irrep index.</param>
    /// <returns>True when the transition is symmetry-allowed.</returns>
    public static bool Allows(int firstIrrep, int secondIrrep, int dipoleIrrep)
    {
        Validate(firstIrrep);
        Validate(secondIrrep);
        Validate(dipoleIrrep);
        var fused = S3RepresentationRing.TensorProduct(
            S3RepresentationRing.TensorProduct(Irreps[firstIrrep], Irreps[secondIrrep]),
            Irreps[dipoleIrrep]);
        return fused.Trivial > 0;
    }

    private static void Validate(int irrep)
    {
        if (irrep < 0 || irrep >= Irreps.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(irrep));
        }
    }
}

/// <summary>Mass-action steady-state polynomials and Groebner-basis ideal reduction.</summary>
public static class MassActionEquilibrium
{
    /// <summary>Builds species-derivative steady-state polynomials from reaction stoichiometry and rates.</summary>
    /// <typeparam name="TModulus">The prime field modulus witness.</typeparam>
    /// <param name="speciesCount">The number of species, positive.</param>
    /// <param name="reactions">Reactions with reactant/product species indices and rate constants.</param>
    /// <returns>One polynomial derivative per species.</returns>
    public static MultivariatePolynomial<TModulus>[] SteadyStatePolynomials<TModulus>(
        int speciesCount,
        IReadOnlyList<(int[] Reactants, int[] Products, int Rate)> reactions)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentNullException.ThrowIfNull(reactions);
        var net = SignedIncidence.Of(speciesCount, [.. reactions.Select(reaction => (reaction.Reactants, reaction.Products))]);
        var equations = new MultivariatePolynomial<TModulus>[speciesCount];
        for (var species = 0; species < speciesCount; species++)
        {
            equations[species] = MultivariatePolynomial<TModulus>.Zero(speciesCount);
        }

        for (var index = 0; index < reactions.Count; index++)
        {
            var reaction = reactions[index];
            var exponents = new int[speciesCount];
            foreach (var reactant in reaction.Reactants)
            {
                exponents[reactant]++;
            }

            for (var species = 0; species < speciesCount; species++)
            {
                if (net[species, index] == 0)
                {
                    continue;
                }

                var term = MultivariatePolynomial<TModulus>.FromTerms(
                    speciesCount,
                    [new PolynomialTerm(exponents, (long)reaction.Rate * net[species, index])]);
                equations[species] = MultivariatePolynomial<TModulus>.Add(equations[species], term);
            }
        }

        return equations;
    }

    /// <summary>Computes the steady-state ideal's Groebner basis over a prime field.</summary>
    /// <typeparam name="TModulus">The prime field modulus witness.</typeparam>
    /// <param name="speciesCount">The number of species.</param>
    /// <param name="reactions">The rates and stoichiometry.</param>
    /// <returns>The Groebner basis of the mass-action steady-state ideal.</returns>
    public static IReadOnlyList<MultivariatePolynomial<TModulus>> GroebnerSteadyState<TModulus>(
        int speciesCount,
        IReadOnlyList<(int[] Reactants, int[] Products, int Rate)> reactions)
        where TModulus : struct, IPrimeModulus =>
        GroebnerBasis<TModulus>.Compute(
            SteadyStatePolynomials<TModulus>(speciesCount, reactions),
            speciesCount);
}

/// <summary>Symmetry-adapted linear combinations via S3 character projection operators.</summary>
public static class SymmetryAdaptedLinearCombination
{
    // S3 as every ordering of the three orbitals.
    private static readonly Permutation[] OrbitalOrders =
    [
        Permutation.Identity(3),
        Permutation.FromCycles(3, [0, 1]),
        Permutation.FromCycles(3, [1, 2]),
        Permutation.FromCycles(3, [0, 2]),
        Permutation.FromCycles(3, [0, 1, 2]),
        Permutation.FromCycles(3, [0, 2, 1]),
    ];

    // The standard representation is the permutation one less a trivial part, so its character is the fixed points less one.
    private static readonly Func<Permutation, int>[] Characters =
    [
        _ => 1,
        PermutationCycles.Sign,
        order => PermutationCycles.Of(order).Count(cycle => cycle.Length == 1) - 1,
    ];

    /// <summary>Projects a three-orbital basis onto an S3 irreducible representation.</summary>
    /// <param name="orbitals">The three basis coefficients.</param>
    /// <param name="irrep">0 trivial, 1 sign or 2 standard.</param>
    /// <returns>The projected symmetry-adapted coefficients.</returns>
    public static double[] ProjectS3(double[] orbitals, int irrep)
    {
        ArgumentNullException.ThrowIfNull(orbitals);
        if (orbitals.Length != 3 || irrep is < 0 or > 2)
        {
            throw new ArgumentException("Three orbitals and an irrep index 0..2 are required.");
        }

        return CharacterProjection.Project(OrbitalOrders, Characters[irrep], orbitals);
    }
}

/// <summary>Crystallographic reciprocal-space structure-factor character sum.</summary>
public static class Crystallography
{
    /// <summary>Computes the structure factor F(hkl) = Σ occupancy·exp(2πi(hx+ky+lz)).</summary>
    /// <param name="atoms">Atoms as (x, y, z, occupancy).</param>
    /// <param name="h">First Miller index.</param>
    /// <param name="k">Second Miller index.</param>
    /// <param name="l">Third Miller index.</param>
    /// <returns>The complex structure factor.</returns>
    public static Complex StructureFactor(
        IReadOnlyList<(double X, double Y, double Z, double Occupancy)> atoms, int h, int k, int l)
    {
        ArgumentNullException.ThrowIfNull(atoms);
        return ExponentialSum.Of(atoms.Select(atom => ((h * atom.X) + (k * atom.Y) + (l * atom.Z), atom.Occupancy)));
    }
}

/// <summary>Orientation and topological chirality criteria.</summary>
public static class ChiralityModels
{
    /// <summary>Whether a rigid molecule with a point group differs from its mirror image.</summary>
    /// <param name="operations">The molecule's whole point group, as three-by-three matrices.</param>
    /// <returns>True when every operation is a rotation: no mirror, no inversion and no rotation-reflection.</returns>
    /// <exception cref="ArgumentException">The operations are no point group.</exception>
    public static bool IsChiral(IReadOnlyList<double[,]> operations)
    {
        PointGroupModels.RequirePointGroup(operations);

        return operations.All(operation => OrthogonalGroup.IsRotation(operation));
    }

    // A mirror image negates the linking number, and so does reversing one ring. A ring with no direction of its own can be
    // read either way, so its mirror image may be the same catenane: the plain two-ring link is. With both rings directed
    // nothing can undo the sign. A zero settles nothing, because a chiral link may have it.
    /// <summary>Whether the linking number alone shows that a two-ring catenane is topologically chiral.</summary>
    /// <param name="linkingNumber">The catenane's linking number.</param>
    /// <param name="bothRingsDirected">Whether each ring has a direction, as one of unsymmetrical sequence does.</param>
    /// <returns>True when it shows chirality; false when the linking number does not decide it.</returns>
    public static bool LinkingNumberShowsChirality(int linkingNumber, bool bothRingsDirected) =>
        linkingNumber != 0 && bothRingsDirected;
}

/// <summary>Inverse synthesis planning as a graph search over term/rule transitions.</summary>
public static class SynthesisPlanning
{
    /// <summary>Finds a shortest rule path from start to goal in the rewrite graph.</summary>
    /// <param name="rules">Directed rewrite transitions (from, to).</param>
    /// <param name="start">The start molecule label.</param>
    /// <param name="goal">The target molecule label.</param>
    /// <returns>The sequence of labels from start to goal, or empty when unreachable.</returns>
    public static IReadOnlyList<string> FindPath(
        IReadOnlyList<(string From, string To)> rules, string start, string goal)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(goal);
        return BreadthFirstPath.Between<Rewrites, string, ListChildren<string>>(new(rules), start, goal);
    }

    // A molecule's successors are what the rules turn it into, in the rules' order.
    private readonly struct Rewrites(IReadOnlyList<(string From, string To)> rules) : ISuccessors<string, ListChildren<string>>
    {
        public ListChildren<string> Successors(string molecule) =>
            new([.. rules.Where(rule => rule.From == molecule).Select(rule => rule.To)]);
    }
}

/// <summary>Gibbs phase-rule and Hess's-law finite relations.</summary>
public static class ThermodynamicCrownLaws
{
    /// <summary>The Gibbs phase-rule degrees of freedom F = C − P + 2.</summary>
    /// <param name="components">The number of components, positive.</param>
    /// <param name="phases">The number of phases, positive.</param>
    /// <returns>The degrees of freedom.</returns>
    public static int PhaseRuleDegreesOfFreedom(int components, int phases)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(components);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(phases);
        return components - phases + 2;
    }

    /// <summary>Hess's-law enthalpy as the sum of a reaction path's edge changes.</summary>
    /// <param name="pathEnthalpies">The step enthalpies along a reaction path.</param>
    /// <returns>The total path enthalpy.</returns>
    public static double PathEnthalpy(IReadOnlyList<double> pathEnthalpies)
    {
        ArgumentNullException.ThrowIfNull(pathEnthalpies);
        return pathEnthalpies.Sum();
    }
}
