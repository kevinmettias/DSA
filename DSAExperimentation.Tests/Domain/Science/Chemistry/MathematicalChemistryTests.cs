using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;
using DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;
using DSAExperimentation.Domain.Science.Chemistry;

namespace DSAExperimentation.Tests.Domain.Science.Chemistry;

public sealed class MathematicalChemistryTests
{
    [Fact]
    public void CrownLaws_CheckCrystallographicRestrictionAndDeficiencyZero()
    {
        Assert.Equal([1, 2, 3, 4, 6], CrystallographicRestriction.AllowedRotationOrders);
        Assert.True(CrystallographicRestriction.IsAllowed(6));
        Assert.False(CrystallographicRestriction.IsAllowed(5));
        Assert.Equal(0, CrystallographicRestriction.RotationTrace(4), 9);
        Assert.Equal(1, CrystallographicRestriction.RotationTrace(6), 9);

        Assert.Equal(0, ReactionNetworkCrownLaws.Deficiency(3, 1, 2));
        Assert.True(ReactionNetworkCrownLaws.HasUniqueStableEquilibrium(0, true));
        Assert.False(ReactionNetworkCrownLaws.HasUniqueStableEquilibrium(1, true));
        Assert.True(JahnTeller.PredictsDistortion(true, false));
        Assert.False(JahnTeller.PredictsDistortion(true, true));
        Assert.Equal(1, ThermodynamicCrownLaws.PhaseRuleDegreesOfFreedom(1, 2));
        Assert.Equal(0, ThermodynamicCrownLaws.PathEnthalpy([5.0, -3.0, -2.0]), 12);
    }

    [Fact]
    public void SymmetryShellsDeterminantsAndReactionBoundary_Hold()
    {
        Assert.True(PointGroupModels.IsOrthogonalCyclicSubgroup(4));
        Assert.True(PointGroupModels.IsOrthogonalCyclicSubgroup(6));

        var p4 = new CrystallographicGroupModel(3);
        Assert.Equal(36, p4.Order);
        Assert.Equal(9, p4.TranslationSubgroupSize);
        Assert.True(p4.IsShortExactExtension());
        Assert.Equal((2, 1, 1), p4.Multiply((1, 1, 1), (0, 2, 0)));

        Assert.Equal([2, 8, 18, 32], Enumerable.Range(1, 4).Select(ShellFilling.Capacity).ToArray());
        Assert.Equal([2, 8, 18, 32], Enumerable.Range(1, 4).Select(ShellFilling.RepresentationDegeneracy).ToArray());
        Assert.Equal(1, SlaterDeterminant.PermutationSign([0, 1, 2]));
        Assert.Equal(-1, SlaterDeterminant.PermutationSign([1, 0, 2]));

        double[,] adjacency = { { 0, 1 }, { 1, 0 } };
        var hamiltonian = HuckelHamiltonian.Matrix(adjacency, alpha: 1, beta: -2);
        Assert.Equal(1, hamiltonian[0, 0], 12);
        Assert.Equal(-2, hamiltonian[0, 1], 12);

        var reaction = ReactionBoundary.StoichiometricMatrix(2, [([0], [1]), ([1], [0])]);
        Assert.Equal(-1, reaction[0, 0], 12);
        Assert.Equal(1, reaction[1, 0], 12);
        Assert.True(ReactionBoundary.IsMassBalanced(reaction, [2, 2]));
        Assert.False(ReactionBoundary.IsMassBalanced(reaction, [1, 0]));
    }

    [Fact]
    public void SelectionRulesAndGroebnerMassActionSteadyState_Hold()
    {
        Assert.True(SelectionRules.Allows(0, 0, 0));
        Assert.True(SelectionRules.Allows(2, 2, 0));
        Assert.False(SelectionRules.Allows(1, 2, 0));

        var equations = MassActionEquilibrium.SteadyStatePolynomials<ModFive>(
            2, [([0], [1], 1), ([1], [0], 2)]);
        var basis = MassActionEquilibrium.GroebnerSteadyState<ModFive>(
            2, [([0], [1], 1), ([1], [0], 2)]);
        Assert.NotEmpty(basis);
        Assert.All(equations, equation =>
            Assert.True(GroebnerBasis<ModFive>.Reduce(equation, basis).IsZero));
    }

    [Fact]
    public void SalcDiffractionChiralityAndSynthesisPlanning_Hold()
    {
        var projected = SymmetryAdaptedLinearCombination.ProjectS3([1, 2, 3], 0);
        Assert.Equal([2, 2, 2], projected.Select(value => Math.Round(value, 9)).ToArray());
        var signProjected = SymmetryAdaptedLinearCombination.ProjectS3([1, 2, 3], 1);
        Assert.Equal(0.0, signProjected.Sum(), 9);
        var standardProjected = SymmetryAdaptedLinearCombination.ProjectS3([1, 2, 3], 2);
        Assert.Equal(0.0, standardProjected.Sum(), 9);

        var origin = Crystallography.StructureFactor([(0, 0, 0, 1.0)], 1, 2, 3);
        Assert.Equal(1.0, origin.Real, 12);
        Assert.Equal(0.0, origin.Imaginary, 12);
        var half = Crystallography.StructureFactor([(0, 0, 0, 1.0), (0.5, 0, 0, 1.0)], 1, 0, 0);
        Assert.Equal(0.0, half.Real, 9);
        Assert.Equal(0.0, half.Imaginary, 9);

        Assert.True(ChiralityModels.IsChiral(containsImproperRotation: false));
        Assert.False(ChiralityModels.IsChiral(containsImproperRotation: true));
        Assert.True(ChiralityModels.IsTopologicallyChiral(1));
        Assert.False(ChiralityModels.IsTopologicallyChiral(0));

        var path = SynthesisPlanning.FindPath([("A", "B"), ("B", "C"), ("A", "D")], "A", "C");
        Assert.Equal(["A", "B", "C"], path);
        Assert.Empty(SynthesisPlanning.FindPath([("A", "B")], "A", "C"));
    }

    private readonly struct ModFive : IPrimeModulus
    {
        public static long Value => 5;
    }
}
