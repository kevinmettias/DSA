using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class MathematicalPhysicsTests
{
    [Fact]
    public void SymplecticFlowAndPoissonBracket_Hold()
    {
        var form = SymplecticModels.CanonicalForm;
        Assert.True(SymplecticModels.IsClosedNondegenerate(form));
        Assert.Equal(1.0, SymplecticModels.FlowDeterminant(0.7, 2.0), 9);
        Assert.Equal(1.0, SymplecticModels.PoissonBracket((q, _) => q, (_, p) => p, 0.5, 0.3), 5);

        var bracketQ = SymplecticModels.PoissonBracket((x, _) => x, (_, y) => y, 0.5, 0.3);
        Assert.InRange(bracketQ, 0.99999, 1.00001);
        Assert.Equal(1.125, SymplecticModels.LegendreHamiltonian(v => v * v / 2, 1.5), 2);
    }

    [Fact]
    public void NoetherMomentMapAndStatisticalMechanics_Hold()
    {
        Assert.True(NoetherModels.AngularMomentumIsRotationInvariant(1.0, 2.0, 0.5, -0.25, 0.8));
        Assert.Equal(-1.25, NoetherModels.AngularMomentum(1.0, 2.0, 0.5, -0.25), 12);

        var partition = StatisticalMechanicsSpine.PartitionFromDensity([(0, 1), (1, 1)], Math.Log(2));
        Assert.Equal(1.5, partition, 9);
        Assert.Equal(-Math.Log(1.5), StatisticalMechanicsSpine.FreeEnergy(1.5, 1.0), 9);
    }

    [Fact]
    public void HeisenbergUncertaintyGaugeAndIndexSpines_Hold()
    {
        Assert.True(HeisenbergLieAlgebra.SatisfiesLieAxioms());
        var commutator = HeisenbergLieAlgebra.Commutator(0, 1);
        Assert.Equal(0.0, commutator.Real, 12);
        Assert.Equal(1.0, commutator.Imaginary, 12);
        Assert.Equal(0.5, UncertaintyPrinciple.Bound(1.0), 12);
        Assert.True(UncertaintyPrinciple.SatisfiesRobertson(1.0, 1.0, 2.0));
        Assert.False(UncertaintyPrinciple.SatisfiesRobertson(0.5, 0.5, 2.0));

        var connection = Electromagnetism.UniformMagnetic(2.0);
        Assert.Equal(2.0, GaugeSpine.Curvature(connection, 0.2, 0.3), 6);
        Assert.True(GaugeSpine.GaugeShiftPreservesCurvature(
            connection, (_, y) => y, (x, _) => x, 0.2, 0.3));

        Assert.Equal(1, IndexSpine.AtiyahSingerWitness([2, 1]));
        Assert.True(IndexSpine.MatchesTopologicalIndex(2, 1, [2, 1]));
    }

    [Fact]
    public void StoneVonNeumannYangMillsAndDiracIndex_Hold()
    {
        Assert.True(StoneVonNeumann.UniqueIrreducibleRepresentationWitness());
        Assert.True(YangMills.NonAbelianTermIsNonzero(1.0, 1.0));
        Assert.True(YangMills.AbelianFieldsCommute(2.0, 3.0));
        var curvature = YangMills.Su2Curvature(1.0, 1.0);
        Assert.True(curvature.A.Magnitude + curvature.B.Magnitude
            + curvature.C.Magnitude + curvature.D.Magnitude > 1e-9);

        var interval = DiracIndexSpine.Compute(2, [(0, 1)]);
        Assert.Equal(1, interval.DiracIndex);
        Assert.Equal(1, interval.EulerCharacteristic);
        var cycle = DiracIndexSpine.Compute(3, [(0, 1), (1, 2), (2, 0)]);
        Assert.Equal(0, cycle.DiracIndex);
        Assert.Equal(0, cycle.EulerCharacteristic);
        var matrix = DiracIndexSpine.DiracMatrix(2, [(0, 1)]);
        Assert.Equal(3, matrix.GetLength(0));

        Assert.True(StoneVonNeumann.FiniteWeylUniquenessWitness(2));
        Assert.True(StoneVonNeumann.FiniteWeylUniquenessWitness(3));
        Assert.True(StoneVonNeumann.FiniteWeylUniquenessWitness(4));

        (int First, int Second)[] tetrahedronEdges =
        [
            (0, 1), (0, 2), (0, 3), (1, 2), (1, 3), (2, 3),
        ];
        (int A, int B, int C)[] tetrahedronFaces =
        [
            (0, 1, 2), (0, 1, 3), (0, 2, 3), (1, 2, 3),
        ];
        var sphere = DiracIndexSpine.ComputeSimplicial(4, tetrahedronEdges, tetrahedronFaces);
        Assert.Equal(2, sphere.DiracIndex);
        Assert.Equal(2, sphere.EulerCharacteristic);

        var derivativeOnly = YangMills.Su2Curvature(0.0, 0.0, 1.0, 0.0);
        Assert.True(derivativeOnly.A.Magnitude + derivativeOnly.B.Magnitude
            + derivativeOnly.C.Magnitude + derivativeOnly.D.Magnitude > 1e-9);
    }
}
