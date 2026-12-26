using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes;

// The relations are checked on algebras known to be A-infinity for reasons outside this repository: a differential
// graded algebra is one with nothing above the product, whatever the characteristic, and the classes 1, u and v with
// m_n(u, ..., u) = v are the smallest one with a Massey product. Each is then altered in one place and must fail.
public sealed class AInfinityTests
{
    private static readonly StrictAInfinityAlgebra<PrimeField<ModuloSeven>> Exterior =
        new(new KoszulComplex<PrimeField<ModuloSeven>>(1, 1));

    [Fact]
    public void SatisfiesRelations_ADifferentialGradedAlgebra_HoldsWithOddElementsAndANonzeroDifferential()
    {
        Assert.True(AInfinityLaws.SatisfiesRelations(Exterior, 4));
        Assert.True(AInfinityLaws.SatisfiesRelations(
            new StrictAInfinityAlgebra<PrimeField<ModuloSeven>>(new KoszulComplex<PrimeField<ModuloSeven>>(2, 0, 5)), 3));
        Assert.Contains(Enumerable.Range(0, Exterior.Dimension), basis => Exterior.BasisDegree(basis) % 2 != 0);
        Assert.Contains(Enumerable.Range(0, Exterior.Dimension), basis => Exterior.Coefficient(1, [basis], 0) != 0);
    }

    // Without its sign the differential is not a derivation: d(e1 e2) is e2 - e1, not e2 + e1.
    [Fact]
    public void SatisfiesRelations_ADifferentialThatIsNoDerivation_Fails()
        => Assert.False(AInfinityLaws.SatisfiesRelations(
            new Altered<ModuloSeven>(Exterior, (order, _, _, value) => order == 1 && value != 0 ? 1 : value), 4));

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    public void SatisfiesRelations_AMasseyProduct_HoldsInEveryCharacteristic(int order)
    {
        Assert.True(AInfinityLaws.SatisfiesRelations(new MasseyAInfinityAlgebra<ModuloSeven>(order), order + 2));
        Assert.True(AInfinityLaws.SatisfiesRelations(new MasseyAInfinityAlgebra<ModuloThree>(order), order + 2));
        Assert.True(AInfinityLaws.SatisfiesRelations(new MasseyAInfinityAlgebra<ModuloTwo>(order), order + 2));
    }

    // m3 lowers degree by one, so three classes of degree 1 multiply into degree 2 and nowhere else.
    [Fact]
    public void SatisfiesRelations_AnOperationOfTheWrongDegree_Fails()
        => Assert.False(AInfinityLaws.SatisfiesRelations(
            new Altered<ModuloSeven>(new MasseyAInfinityAlgebra<ModuloSeven>(3), (order, _, output, value) => order == 3 && output == 1 ? 1 : value), 5));

    // A unit that the product of three does not ignore on one side breaks the relation on four inputs.
    [Fact]
    public void SatisfiesRelations_AProductOfThreeThatSeesTheUnit_Fails()
        => Assert.False(AInfinityLaws.SatisfiesRelations(
            new Altered<ModuloSeven>(
                new MasseyAInfinityAlgebra<ModuloSeven>(3),
                (order, inputs, output, value) => order == 3 && inputs.SequenceEqual([0, 1, 2]) && output == 2 ? 1 : value),
            5));

    private sealed class Altered<TModulus>(
        IAInfinityAlgebra<PrimeField<TModulus>> original, Func<int, IReadOnlyList<int>, int, long, long> alter)
        : IAInfinityAlgebra<PrimeField<TModulus>>
        where TModulus : struct, IPrimeModulus
    {
        public int MaxOrder => original.MaxOrder;

        public int Dimension => original.Dimension;

        public int BasisDegree(int basis) => original.BasisDegree(basis);

        public long Coefficient(int order, IReadOnlyList<int> inputs, int output) =>
            alter(order, inputs, output, original.Coefficient(order, inputs, output));
    }
}
