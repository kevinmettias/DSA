using DSAExperimentation.Domain.Science.Chemistry;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Chemistry;

public sealed partial class MathematicalChemistryTests
{
    [Fact]
    public void CrownLaws_CrystallographicRestrictionPhaseRuleAndHess()
    {
        Assert.Equal([1, 2, 3, 4, 6], CrystallographicRestriction.AllowedRotationOrders);
        Assert.True(CrystallographicRestriction.IsAllowed(6));
        Assert.False(CrystallographicRestriction.IsAllowed(5));
        Assert.False(CrystallographicRestriction.IsAllowed(0));
        Assert.False(CrystallographicRestriction.IsAllowed(-3));
        Assert.Equal(0, CrystallographicRestriction.RotationTrace(4), 9);
        Assert.Equal(1, CrystallographicRestriction.RotationTrace(6), 9);

        // The trace of an integer matrix is an integer, which is a second way to the same orders.
        Assert.All(Enumerable.Range(1, 60), order =>
        {
            var trace = CrystallographicRestriction.RotationTrace(order);
            Assert.Equal(Math.Abs(trace - Math.Round(trace)) < 1e-9, CrystallographicRestriction.IsAllowed(order));
        });

        Assert.Equal(1, ThermodynamicCrownLaws.PhaseRuleDegreesOfFreedom(1, 2));

        // Water as ice, liquid and steam: each phase its own entropy and volume per mole, one component, one mole each. Two
        // phases leave one freedom, all three none, and the rank says so. Two phases that agree in both leave one more.
        double[][] water = [[41, -19.6e-6, 1], [70, -18.1e-6, 1], [189, -22_400e-6, 1]];
        Assert.Equal([2, 1, 0], Enumerable.Range(1, 3).Select(count => ThermodynamicCrownLaws.DegreesOfFreedom(water[..count], 1)).ToArray());
        Assert.Equal(1, ThermodynamicCrownLaws.DegreesOfFreedom([water[0], water[1], water[0]], 1));
        Assert.All(Enumerable.Range(1, 3), components => Assert.All(Enumerable.Range(1, 3), phases => Assert.Equal(
            ThermodynamicCrownLaws.PhaseRuleDegreesOfFreedom(components, phases),
            ThermodynamicCrownLaws.DegreesOfFreedom(Distinct(components, phases), components))));
        Assert.Throws<ArgumentException>(() => ThermodynamicCrownLaws.DegreesOfFreedom([[1, 2]], 1));
        Assert.Equal(0, ThermodynamicCrownLaws.PathEnthalpy([5.0, -3.0, -2.0]), 12);
    }

    [Fact]
    public void SymmetryShellsDeterminantsAndReactionBoundary_Hold()
    {
        Assert.Equal([2, 8, 18, 32], Enumerable.Range(1, 4).Select(ShellFilling.Capacity).ToArray());
        Assert.All(Enumerable.Range(1, 12), shell => Assert.Equal(2 * shell * shell, ShellFilling.Capacity(shell)));
        Assert.All(Enumerable.Range(1, 12), shell => Assert.Equal(Enumerable.Range(0, shell), ShellFilling.Subshells(shell)));
        Assert.Throws<ArgumentOutOfRangeException>(() => ShellFilling.Capacity(0));
        Assert.Equal(1, SlaterDeterminant.PermutationSign([0, 1, 2]));
        Assert.Equal(-1, SlaterDeterminant.PermutationSign([1, 0, 2]));
        Assert.Equal(1, SlaterDeterminant.PermutationSign([1, 2, 0]));
        Assert.Equal(-1, SlaterDeterminant.PermutationSign([2, 1, 0]));
        Assert.Throws<ArgumentException>(() => SlaterDeterminant.PermutationSign([0, 0, 2]));

        // Two electrons in the orbitals 1 and x: the state is x of the second less x of the first, and it vanishes where both
        // electrons sit at the same place. Orbitals that are the same, or an orbital filled twice, give no state at all.
        Func<double[], double>[] orbitals = [place => 1, place => place[0]];
        Assert.Equal(1, SlaterDeterminant.ValueAt(orbitals, [[0], [1]]), 12);
        Assert.Equal(-1, SlaterDeterminant.ValueAt(orbitals, [[1], [0]]), 12);
        Assert.Equal(0, SlaterDeterminant.ValueAt(orbitals, [[2], [2]]), 12);
        Assert.Equal(0, SlaterDeterminant.ValueAt([orbitals[1], orbitals[1]], [[0], [1]]), 12);
        Assert.Throws<ArgumentException>(() => SlaterDeterminant.ValueAt(orbitals, [[0]]));

        // Two states that fill the same orthonormal orbitals overlap fully; one orbital exchanged for another turns the sign,
        // and one replaced by an orbital of its own leaves nothing.
        Assert.Equal(1, SlaterDeterminant.Overlap([[1, 0], [0, 1]]), 12);
        Assert.Equal(-1, SlaterDeterminant.Overlap([[0, 1], [1, 0]]), 12);
        Assert.Equal(0, SlaterDeterminant.Overlap([[1, 0], [0, 0]]), 12);
        Assert.Equal(0.75, SlaterDeterminant.Overlap([[1, 0], [0.5, 0.75]]), 12);
        Assert.Throws<ArgumentException>(() => SlaterDeterminant.Overlap([[1, 0]]));

        double[,] adjacency = { { 0, 1 }, { 1, 0 } };
        var hamiltonian = HuckelHamiltonian.Matrix(adjacency, alpha: 1, beta: -2);
        Assert.Equal(new double[,] { { 1, -2 }, { -2, 1 } }, hamiltonian);

        // 2A -> B and B -> 2A balance at equal fluxes; doubling one does not.
        var reaction = ReactionBoundary.StoichiometricMatrix(2, [([0, 0], [1]), ([1], [0, 0])]);
        Assert.Equal(new double[,] { { -2, 2 }, { 1, -1 } }, reaction);
        Assert.True(ReactionBoundary.IsMassBalanced(reaction, [2, 2]));
        Assert.False(ReactionBoundary.IsMassBalanced(reaction, [1, 0]));
        Assert.False(ReactionBoundary.IsMassBalanced(reaction, [1, 2]));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(6)]
    public void IsPointGroup_CyclicRotations_AreOneUntilARotationIsMissingOrDistorted(int order)
    {
        var rotations = PointGroupModels.Cyclic(order);
        double[,] stretched = { { 2, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };

        Assert.Equal(order, rotations.Count);
        Assert.True(PointGroupModels.IsPointGroup(rotations));
        Assert.False(PointGroupModels.IsPointGroup([.. rotations.Skip(1)]));
        Assert.False(PointGroupModels.IsPointGroup([.. rotations, stretched]));
        Assert.False(PointGroupModels.IsPointGroup([new double[,] { { 1, 0 }, { 0, 1 } }]));
    }

    [Fact]
    public void CyclicRotation_AQuarterTurn_SendsTheFirstAxisToTheSecond()
    {
        var quarter = PointGroupModels.CyclicRotation(4, 1);

        Assert.Equal((0.0, 1.0, 0.0), (Math.Round(quarter[0, 0], 12), Math.Round(quarter[1, 0], 12), quarter[2, 0]));
        Assert.Equal((-1.0, 0.0, 1.0), (Math.Round(quarter[0, 1], 12), Math.Round(quarter[1, 1], 12), quarter[2, 2]));
    }

    // The products are checked against the maps they stand for: turn, then translate, on every point of the torus.
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void IsShortExactExtension_OfTheTorusTranslationsByTheQuarterTurns(int size)
    {
        var p4 = new CrystallographicGroupModel(size);
        (int X, int Y)[] points = [.. from x in Enumerable.Range(0, size) from y in Enumerable.Range(0, size) select (x, y)];

        (int X, int Y) Move((int X, int Y, int Rotation) element, (int X, int Y) point)
        {
            for (var turn = 0; turn < element.Rotation; turn++)
            {
                point = (-point.Y, point.X);
            }

            return ((element.X + point.X + size) % size, (element.Y + point.Y + size) % size);
        }

        Assert.Equal((4 * size * size, size * size), (p4.Order, p4.TranslationSubgroupSize));
        Assert.Equal(p4.Order, p4.Group.Elements.Count);
        Assert.True(p4.Group.SatisfiesLaws());
        Assert.True(p4.IsShortExactExtension());
        Assert.All(p4.Group.Elements, left => Assert.All(p4.Group.Elements, right => Assert.All(points, point =>
            Assert.Equal(Move(left, Move(right, point)), Move(p4.Multiply(left, right), point)))));
    }

    [Fact]
    public void Multiply_AnyWholeNumberOfTurns_IsReadModuloFour()
    {
        var p4 = new CrystallographicGroupModel(5);

        Assert.Equal(p4.Multiply((1, 2, 3), (3, 1, 0)), p4.Multiply((1, 2, -1), (3, 1, 4)));
        Assert.Equal(p4.Multiply((1, 2, 1), (3, 1, 2)), p4.Multiply((1, 2, 5), (3, 1, -2)));
    }

    [Fact]
    public void SelectionRulesAndGroebnerMassActionSteadyState_Hold()
    {
        // Water: the state of the molecule is symmetric, and a transition reaches a state of the symmetry of x, y or z.
        var water = Generated(PointGroupModels.CyclicRotation(2, 1), XzMirror);
        double[] symmetric = [.. water.Select(Trivial)];
        double[] alongZ = [.. water.Select(g => (double)g[2, 2])];
        double[] alongX = [.. water.Select(g => (double)g[0, 0])];
        double[] turning = [.. water.Select(Pseudoscalar)];
        var dipole = SelectionRules.DipoleCharacter(water);

        Assert.Equal([3, -1, 1, 1], dipole);
        Assert.True(SelectionRules.Allows(symmetric, alongZ, dipole));
        Assert.True(SelectionRules.Allows(symmetric, alongX, dipole));
        Assert.False(SelectionRules.Allows(symmetric, turning, dipole));
        Assert.Equal(1, SelectionRules.TrivialParts(symmetric, alongZ, dipole), 9);
        Assert.Equal(3, SelectionRules.TrivialParts(dipole, dipole, symmetric), 9);
        Assert.Throws<ArgumentException>(() => SelectionRules.Allows(symmetric, alongZ, [1, 1]));

        // The three equivalent orbitals of S3 hold the symmetric combination and the degenerate pair.
        var threefold = Generated(PointGroupModels.CyclicRotation(3, 1), XzMirror);
        double[][] ring = [.. Enumerable.Range(0, 3).Select(atom => 2 * Math.PI * atom / 3).Select(angle => new[] { Math.Cos(angle), Math.Sin(angle), 0.0 })];
        var orders = SymmetryAdaptedLinearCombination.AtomOrders(threefold, ring);
        double[] sign = [.. threefold.Select(Pseudoscalar)];
        double[] pair = [.. threefold.Select(AcrossTheAxis)];

        Assert.Equal([2, 2, 2], Round(SymmetryAdaptedLinearCombination.Project(orders, [.. threefold.Select(Trivial)], [1, 2, 3])));
        Assert.Equal([0, 0, 0], Round(SymmetryAdaptedLinearCombination.Project(orders, sign, [1, 2, 3])));
        Assert.Equal([-1, 0, 1], Round(SymmetryAdaptedLinearCombination.Project(orders, pair, [1, 2, 3])));
        Assert.Throws<ArgumentException>(() => SymmetryAdaptedLinearCombination.Project(orders, [1, 1], [1, 2, 3]));
        Assert.Throws<ArgumentException>(() => SymmetryAdaptedLinearCombination.AtomOrders(threefold, [.. ring.Take(2)]));

        var equations = MassActionEquilibrium.SteadyStatePolynomials<ModFive>(
            2, [([0], [1], 1), ([1], [0], 2)]);
        var basis = MassActionEquilibrium.GroebnerSteadyState<ModFive>(
            2, [([0], [1], 1), ([1], [0], 2)]);

        // A -> B at rate 1 and B -> A at rate 2: A changes by 2B - A, B by A - 2B, and modulo 5 the -1 is 4 and the -2 is 3.
        (long, long)[] linear = [.. equations.Select(equation => (Coefficient(equation, 1, 0), Coefficient(equation, 0, 1)))];
        Assert.Equal([(4L, 2L), (1L, 3L)], linear);
        Assert.NotEmpty(basis);
        Assert.All(basis, element =>
            Assert.Empty(GroebnerBasis<long, PrimeField<ModFive>, LexicographicMonomials>.Reduce(element, [equations[0]]).Terms));
        Assert.All(equations, equation =>
            Assert.Empty(GroebnerBasis<long, PrimeField<ModFive>, LexicographicMonomials>.Reduce(equation, basis).Terms));
    }

    [Fact]
    public void LinkingNumberShowsChirality_OnlyWhenNonzeroAndBothRingsAreDirected()
    {
        Assert.True(ChiralityModels.LinkingNumberShowsChirality(1, bothRingsDirected: true));
        Assert.True(ChiralityModels.LinkingNumberShowsChirality(-1, bothRingsDirected: true));
        Assert.False(ChiralityModels.LinkingNumberShowsChirality(1, bothRingsDirected: false));
        Assert.False(ChiralityModels.LinkingNumberShowsChirality(0, bothRingsDirected: true));
    }

    [Fact]
    public void IsMassBalanced_AlongAChain_NeedsTheSameFlowEverywhere()
    {
        double[,] chain = { { -1, 1, 0 }, { 0, -1, 1 } };

        Assert.True(ReactionBoundary.IsMassBalanced(chain, [1, 1, 1]));
        Assert.False(ReactionBoundary.IsMassBalanced(chain, [1, 2, 1]));
        Assert.False(ReactionBoundary.IsMassBalanced(chain, [1, 1, 2]));
        Assert.Throws<ArgumentException>(() => ReactionBoundary.IsMassBalanced(chain, [1, 1]));
    }

    // In a cubic lattice it is the edge over the length of the indices, and in a stretched one only the stretched planes move apart.
    [Fact]
    public void PlaneSpacing_OfALattice_IsOneOverTheReciprocalPoint()
    {
        double[][] cubic = [[1, 0, 0], [0, 1, 0], [0, 0, 1]];
        double[][] stretched = [[1, 0, 0], [0, 1, 0], [0, 0, 3]];

        Assert.Equal(1.0 / Math.Sqrt(3.0), Crystallography.PlaneSpacing(cubic, 1, 1, 1) / Units.Metre, 12);
        Assert.Equal(3.0, Crystallography.PlaneSpacing(stretched, 0, 0, 1) / Units.Metre, 12);
        Assert.Equal(1.0, Crystallography.PlaneSpacing(stretched, 1, 0, 0) / Units.Metre, 12);
        Assert.Throws<ArgumentException>(() => Crystallography.PlaneSpacing(cubic, 0, 0, 0));
    }

    [Fact]
    public void SalcDiffractionChiralityAndSynthesisPlanning_Hold()
    {
        var origin = Crystallography.StructureFactor([(0, 0, 0, 1.0)], 1, 2, 3);
        Assert.Equal(1.0, origin.Real, 12);
        Assert.Equal(0.0, origin.Imaginary, 12);
        var half = Crystallography.StructureFactor([(0, 0, 0, 1.0), (0.5, 0, 0, 1.0)], 1, 0, 0);
        Assert.Equal(0.0, half.Real, 9);
        Assert.Equal(0.0, half.Imaginary, 9);

        // An atom a quarter of the way along b shifts the (0,1,0) reflection by a quarter turn, and half occupancy halves it.
        var quarterAlong = Crystallography.StructureFactor([(0.5, 0.25, 0.125, 0.5)], 0, 1, 0);
        Assert.Equal((0.0, 0.5), (Math.Round(quarterAlong.Real, 12), Math.Round(quarterAlong.Imaginary, 12)));
        var eighthAlong = Crystallography.StructureFactor([(0.5, 0.25, 0.125, 1.0)], 0, 0, 2);
        Assert.Equal((0.0, 1.0), (Math.Round(eighthAlong.Real, 12), Math.Round(eighthAlong.Imaginary, 12)));

        var path = SynthesisPlanning.FindPath([("A", "B"), ("B", "C"), ("A", "D")], "A", "C");
        Assert.Equal(["A", "B", "C"], path);
        Assert.Equal(["A", "C"], SynthesisPlanning.FindPath([("A", "B"), ("B", "C"), ("A", "C")], "A", "C"));
        Assert.Empty(SynthesisPlanning.FindPath([("A", "B")], "A", "C"));
        Assert.Empty(SynthesisPlanning.FindPath([("C", "A")], "A", "C"));
    }

    // One relation per phase, which no other phase's relations add up to.
    private static double[][] Distinct(int components, int phases) =>
        [.. Enumerable.Range(1, phases).Select(phase => Enumerable.Range(0, components + 2)
            .Select(place => Math.Pow(phase, place) + (place == components + 1 ? 1 : 0)).ToArray())];

    private static double[] Round(IReadOnlyList<double> values) => [.. values.Select(value => Math.Round(value, 9) + 0.0)];

    private static long Coefficient(FormalSum<Monomial, long> polynomial, params int[] exponents) => polynomial.Terms[new Monomial(exponents)];

    private readonly struct ModFive : IPrimeModulus
    {
        public static long Value => 5;
    }
}
