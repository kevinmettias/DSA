using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Operations.Modules.Representations;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Laplacian;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using DSAExperimentation.Relations.Spaces.Forms;
using DSAExperimentation.Relations.Spaces.LatticeBases;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Transformations.LinearMaps.Fourier;
using DSAExperimentation.Transformations.LinearMaps.Groups;
using DSAExperimentation.Transformations.LinearMaps.Spectra;
using DSAExperimentation.Transformations.Permutations;
using DSAExperimentation.Values.Numbers.ComplexNumbers;
using DSAExperimentation.Values.Numbers.Integers.PrimeNumbers;
using DSAExperimentation.Values.Quantities;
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

// Electrons cannot be told apart and no two of them share a state, so a state of several of them changes sign when two are
// exchanged: it is a wedge product of one-electron orbitals, which is 0 as soon as an orbital is repeated. Written out, that
// wedge is the determinant of the orbitals at the electrons' places, the determinant of Slater. Two such states overlap by
// the determinant of the overlaps of their orbitals, one entry for each pair, which is the determinant of Loewdin.
/// <summary>A state of several electrons as the wedge product of the orbitals they fill.</summary>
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

    /// <summary>The value of the state at given places of the electrons, without its normalizing factor.</summary>
    /// <param name="orbitals">The orbitals the electrons fill, as many as there are electrons.</param>
    /// <param name="places">Where each electron is, as many as there are orbitals.</param>
    /// <returns>The determinant of the orbitals at the places, which is 0 when two orbitals or two places are the same.</returns>
    public static double ValueAt(IReadOnlyList<Func<double[], double>> orbitals, IReadOnlyList<double[]> places)
    {
        ArgumentNullException.ThrowIfNull(orbitals);
        ArgumentNullException.ThrowIfNull(places);

        if (orbitals.Count != places.Count)
        {
            throw new ArgumentException("There must be as many places as orbitals.", nameof(places));
        }

        return RealMatrix.Determinant(
            RealMatrix.Tabulate(orbitals.Count, orbitals.Count, (orbital, electron) => orbitals[orbital](places[electron])));
    }

    /// <summary>How far two such states overlap, from the overlaps of the orbitals they fill.</summary>
    /// <param name="overlaps">The overlap of each orbital of the one state with each orbital of the other.</param>
    /// <returns>The determinant of those overlaps; 0 when the states are orthogonal.</returns>
    public static double Overlap(IReadOnlyList<double[]> overlaps)
    {
        ArgumentNullException.ThrowIfNull(overlaps);
        var electrons = overlaps.Count;

        if (overlaps.Any(row => row.Length != electrons))
        {
            throw new ArgumentException("Both states must hold the same number of electrons.", nameof(overlaps));
        }

        return RealMatrix.Determinant(RealMatrix.Tabulate(electrons, electrons, (own, other) => overlaps[own][other]));
    }
}

// An electron of the conjugated system is written as a combination of one orbital per atom, which the Hamiltonian takes to the
// same energy on each atom and to a fixed coupling along each bond. The orbitals of the molecule and their energies are then
// the axes and eigenvalues of that matrix, whatever the shape of the molecule. The chain and the ring have them in closed
// form, which is what HuckelChain and HuckelCycle give.
/// <summary>The energies of the orbitals of a conjugated molecule, from its bonds alone.</summary>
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

    /// <summary>Builds the Hückel matrix of a molecule given by its bonds.</summary>
    /// <param name="atomCount">The number of atoms of the conjugated system, positive.</param>
    /// <param name="bonds">The bonds, each pair of atoms at most once.</param>
    /// <param name="alpha">The Coulomb integral α.</param>
    /// <param name="beta">The resonance integral β.</param>
    /// <returns>The symmetric Hückel Hamiltonian.</returns>
    public static double[,] Of(int atomCount, IReadOnlyList<(int First, int Second)> bonds, double alpha = 0.0, double beta = -1.0)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(atomCount);
        ArgumentNullException.ThrowIfNull(bonds);

        if (bonds.Any(bond => bond.First == bond.Second || (uint)bond.First >= atomCount || (uint)bond.Second >= atomCount))
        {
            throw new ArgumentException("Every bond joins two different atoms of the molecule.", nameof(bonds));
        }

        var joined = bonds.ToHashSet();

        return Matrix(
            RealMatrix.Tabulate(atomCount, atomCount, (row, column) => joined.Contains((row, column)) || joined.Contains((column, row)) ? 1 : 0),
            alpha,
            beta);
    }

    /// <summary>The energies of the orbitals of a molecule.</summary>
    /// <param name="atomCount">The number of atoms of the conjugated system, positive.</param>
    /// <param name="bonds">The bonds, each pair of atoms at most once.</param>
    /// <param name="alpha">The Coulomb integral α.</param>
    /// <param name="beta">The resonance integral β.</param>
    /// <returns>The energies, the lowest first, each as often as there are orbitals of it.</returns>
    public static double[] Energies(int atomCount, IReadOnlyList<(int First, int Second)> bonds, double alpha = 0.0, double beta = -1.0) =>
        [.. SymmetricEigenbasis.Of(Of(atomCount, bonds, alpha, beta)).Values];

    /// <summary>The energy of the electrons of a molecule, two in each of the lowest orbitals.</summary>
    /// <param name="atomCount">The number of atoms of the conjugated system, positive.</param>
    /// <param name="bonds">The bonds, each pair of atoms at most once.</param>
    /// <param name="electronCount">The number of electrons of the conjugated system, even and at most twice the atoms.</param>
    /// <param name="alpha">The Coulomb integral α.</param>
    /// <param name="beta">The resonance integral β.</param>
    /// <returns>The total energy.</returns>
    public static double TotalEnergy(
        int atomCount, IReadOnlyList<(int First, int Second)> bonds, int electronCount, double alpha = 0.0, double beta = -1.0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(electronCount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(electronCount, 2 * atomCount);

        if (electronCount % 2 != 0)
        {
            throw new ArgumentException("An orbital holds two electrons, so a closed shell has an even number.", nameof(electronCount));
        }

        return 2 * Energies(atomCount, bonds, alpha, beta).Take(electronCount / 2).Sum();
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
        double[,] stoichiometry, IReadOnlyList<double> fluxes, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(fluxes);
        var (rows, columns) = (stoichiometry.GetLength(0), stoichiometry.GetLength(1));
        if (rows == 0 || columns != fluxes.Count)
        {
            throw new ArgumentException("There is one flux for each reaction.", nameof(fluxes));
        }

        // Balanced means that the fluxes are orthogonal to the row of every species.
        double[] RowOf(int species) => [.. Enumerable.Range(0, columns).Select(column => stoichiometry[species, column])];
        return columns == 0
            || Enumerable.Range(0, rows).All(species => Math.Abs(EuclideanInnerProduct.InnerProduct(RowOf(species), fluxes)) <= tolerance);
    }
}

// The integral of the product of the two states and the dipole operator is taken over all of space, so a symmetry of the
// molecule leaves it as it is. Whatever changes under some symmetry therefore integrates to 0, and only the part of the
// product that no symmetry changes can be left: the number of such parts is the pairing of the product's character with the
// trivial one. The characters are those of the operations one by one, in the same order, not of the classes.
/// <summary>Which transitions the symmetry of a molecule allows.</summary>
public static class SelectionRules
{
    /// <summary>How many parts of the product of two states and the dipole operator no symmetry changes.</summary>
    /// <param name="first">The character of one state, its value at each operation.</param>
    /// <param name="second">The character of the other, over the same operations in the same order.</param>
    /// <param name="dipole">The character of the dipole operator, over the same operations.</param>
    /// <returns>The number of such parts, a whole number up to rounding.</returns>
    public static double TrivialParts(IReadOnlyList<double> first, IReadOnlyList<double> second, IReadOnlyList<double> dipole)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(dipole);

        if (first.Count != second.Count || first.Count != dipole.Count)
        {
            throw new ArgumentException("The characters must list the same operations in the same order.", nameof(dipole));
        }

        return RealCharacter.Pairing([.. first.Zip(second, (left, right) => left * right).Zip(dipole, (product, moment) => product * moment)], [.. first.Select(_ => 1.0)]);
    }

    /// <summary>Whether the symmetry of a molecule lets a transition happen at all.</summary>
    /// <param name="first">The character of one state, its value at each operation.</param>
    /// <param name="second">The character of the other, over the same operations in the same order.</param>
    /// <param name="dipole">The character of the dipole operator, over the same operations.</param>
    /// <returns>True when the integral need not vanish by symmetry.</returns>
    public static bool Allows(IReadOnlyList<double> first, IReadOnlyList<double> second, IReadOnlyList<double> dipole) =>
        Math.Round(TrivialParts(first, second, dipole)) > 0;

    /// <summary>The character of the dipole operator: how the three directions of space turn into one another.</summary>
    /// <param name="operations">The molecule's point group, as three-by-three matrices.</param>
    /// <returns>The trace of each operation.</returns>
    /// <exception cref="ArgumentException">The operations are no point group.</exception>
    public static double[] DipoleCharacter(IReadOnlyList<double[,]> operations)
    {
        PointGroupModels.RequirePointGroup(operations);

        return [.. operations.Select(operation => Enumerable.Range(0, PointGroupModels.SpatialDimension).Sum(axis => operation[axis, axis]))];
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

// A symmetry of a molecule carries each atom to an atom, so it permutes the orbitals that sit on them, and the combinations
// of those orbitals split into the parts belonging to the symmetry types. The part of a combination in one type is found by
// the projection of that type's character, and such a combination is what spectroscopy calls symmetry-adapted.
/// <summary>Combinations of the orbitals of a molecule that belong to one symmetry type.</summary>
public static class SymmetryAdaptedLinearCombination
{
    private const double Tolerance = 1e-9;

    /// <summary>How the operations of a point group permute the atoms of a molecule.</summary>
    /// <param name="operations">The point group, as three-by-three matrices.</param>
    /// <param name="atoms">The atoms' positions, about a point that the operations fix.</param>
    /// <returns>For each operation, where it sends each atom.</returns>
    /// <exception cref="ArgumentException">The operations are no point group, or one moves an atom to an empty place.</exception>
    public static Permutation[] AtomOrders(IReadOnlyList<double[,]> operations, IReadOnlyList<double[]> atoms)
    {
        PointGroupModels.RequirePointGroup(operations);
        ArgumentNullException.ThrowIfNull(atoms);

        return [.. operations.Select(operation => Permutation.FromImages([.. atoms.Select(atom => Image(operation, atom, atoms))]))];
    }

    /// <summary>Projects a combination of orbitals onto one symmetry type.</summary>
    /// <param name="orders">How each operation permutes the atoms, from AtomOrders.</param>
    /// <param name="character">The symmetry type's real character, its value at each operation in the same order.</param>
    /// <param name="orbitals">The weight of the orbital on each atom.</param>
    /// <returns>The part of the combination that belongs to that type.</returns>
    public static double[] Project(
        IReadOnlyList<Permutation> orders, IReadOnlyList<double> character, IReadOnlyList<double> orbitals)
    {
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(character);

        if (orders.Count != character.Count)
        {
            throw new ArgumentException("The character must have a value at each operation.", nameof(character));
        }

        var at = new Dictionary<Permutation, double>();

        foreach (var (order, value) in orders.Zip(character))
        {
            at[order] = value;
        }

        return CharacterProjection.Project([.. orders], order => (int)Math.Round(at[order]), orbitals);
    }

    private static int Image(double[,] operation, double[] atom, IReadOnlyList<double[]> atoms)
    {
        // Carrying the atom by the operation is one weighted step read backwards over the operation's
        // matrix (WeightedStep, Program Y proof B), summed over the columns in order as before.
        var moved = WeightedStep<AgainstEdges>.OfEveryPair<FloatingPlusTimes<double>, double, ArrayWeights<double>>(new(operation), atom);
        var image = atoms.Count == 0 ? -1 : Enumerable.Range(0, atoms.Count).FirstOrDefault(
            other => moved.Zip(atoms[other], (own, there) => Math.Abs(own - there)).Max() <= Tolerance, -1);

        if (image < 0)
        {
            throw new ArgumentException("Every operation must carry each atom to the place of an atom.", nameof(atoms));
        }

        return image;
    }
}

/// <summary>Crystallographic reciprocal-space structure-factor character sum.</summary>
public static class Crystallography
{
    /// <summary>The basis of the reciprocal lattice, whose points are the reflections a crystal can give.</summary>
    /// <param name="basis">The basis of the crystal's lattice, one vector a row.</param>
    /// <returns>The reciprocal basis, one vector a row.</returns>
    /// <exception cref="ArgumentException">The basis is not square, or its vectors lie in fewer dimensions.</exception>
    public static double[][] ReciprocalBasis(IReadOnlyList<double[]> basis) => DualLattice.Of(basis);

    // The planes stand upright on a point of the reciprocal lattice, and the further out it is the closer they are. A wave
    // turns once from one plane to the next.
    /// <summary>The distance between the neighbouring planes of a family.</summary>
    /// <param name="basis">The basis of the crystal's lattice, one vector a row, in metres.</param>
    /// <param name="h">First Miller index.</param>
    /// <param name="k">Second Miller index.</param>
    /// <param name="l">Third Miller index.</param>
    /// <returns>The distance.</returns>
    /// <exception cref="ArgumentException">All of the indices are zero, which names no planes.</exception>
    public static Quantity<Length, double> PlaneSpacing(IReadOnlyList<double[]> basis, int h, int k, int l)
    {
        if ((h, k, l) == (0, 0, 0))
        {
            throw new ArgumentException("The Miller indices are not all zero.", nameof(h));
        }

        var reciprocal = ReciprocalBasis(basis);
        double[] point = [.. Enumerable.Range(0, 3).Select(axis => (h * reciprocal[0][axis]) + (k * reciprocal[1][axis]) + (l * reciprocal[2][axis]))];
        return Math.Tau / Math.Sqrt(EuclideanInnerProduct.InnerProduct(point, point)) * Units.Metre;
    }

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

// The intensive state of a mixture is the temperature, the pressure and one chemical potential for each component: C + 2
// numbers. Each phase present ties them by its own Gibbs-Duhem relation, s dT - v dp + Σ x dμ = 0, so what is left free is
// C + 2 less the number of independent relations. For phases that differ that number is the number of phases, which is the
// rule of Gibbs; where two phases agree in composition and density, as at an azeotrope, one relation is lost and a freedom
// is gained, which the rank says and the formula does not.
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

    /// <summary>How much of the intensive state is left free by the phases present.</summary>
    /// <param name="phases">
    /// For each phase its Gibbs-Duhem relation: the entropy, then minus the volume, then the amount of each component, all
    /// for the same amount of matter.
    /// </param>
    /// <param name="components">The number of components, positive.</param>
    /// <returns>The degrees of freedom: C + 2 less the number of independent relations, never below 0.</returns>
    /// <exception cref="ArgumentException">A relation does not give an entropy, a volume and an amount of each component.</exception>
    public static int DegreesOfFreedom(IReadOnlyList<double[]> phases, int components)
    {
        ArgumentNullException.ThrowIfNull(phases);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(components);

        if (phases.Any(relation => relation.Length != components + 2))
        {
            throw new ArgumentException("Every relation holds an entropy, a volume and an amount of each component.", nameof(phases));
        }

        return Math.Max(0, components + 2 - MatrixRank.Of(phases));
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
