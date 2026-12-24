using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra;

// U55: up-to-homotopy algebra. A∞ and L∞ weaken strict associativity/Jacobi; enriched categories
// replace hom-sets by U42 objects; the finite matrix-ring bimodule witnesses Morita equivalence;
// and a 0+1-dimensional TQFT is a monoidal functor from FiniteCobordismCategory to F_p vector spaces.
public sealed class U55UpToHomotopyTests
{
    [Fact]
    public void AInfinity_HigherAssociativityHoldsThroughArityFiveAndFailsInCharacteristicFive()
    {
        var algebra = default(OneDimensionalAInfinityAlgebra<Field3>);
        var wrongField = default(OneDimensionalAInfinityAlgebra<Field5>);

        Assert.Equal(PrimeField<Field3>.One, algebra.Coefficient(3, [0, 0, 0], 0));
        Assert.True(AInfinityLaws.SatisfiesRelations(algebra, 5));
        Assert.False(AInfinityLaws.SatisfiesRelations(wrongField, 4));
    }

    [Fact]
    public void LInfinity_HigherJacobiHoldsThroughArityFiveAndFailsInCharacteristicFive()
    {
        var algebra = default(TwoDimensionalLInfinityAlgebra<Field3>);
        var wrongField = default(TwoDimensionalLInfinityAlgebra<Field5>);

        Assert.Equal(PrimeField<Field3>.One, algebra.Coefficient(3, [0, 0, 0], 0));
        Assert.True(LInfinityLaws.SatisfiesRelations(algebra, 5));
        Assert.False(LInfinityLaws.SatisfiesRelations(wrongField, 5));
    }

    [Fact]
    public void EnrichedCategory_CompositionIsAMonomorphismInFiniteSets()
    {
        var comparer = new FiniteFunctionComparer();

        Assert.True(EnrichedCategoryLaws.SatisfiesLaws<FiniteSetEnrichedCategory, FiniteSetCategory, int, FiniteFunction, int>(
            [0, 1],
            comparer));

        var composition = FiniteSetEnrichedCategory.ComposeMorphism(0, 0, 0);
        Assert.Equal(4, FiniteSetCategory.Source(composition));
        Assert.Equal(2, FiniteSetCategory.Target(composition));
    }

    [Fact]
    public void Morita_BimoduleAndSmallModuleCategoryEquivalenceWitness()
    {
        var bimodule = default(MatrixRingBimodule<Field2>);
        var left = MoritaEquivalence.MatrixUnit<Field2>(2, 0, 1);
        var right = MoritaEquivalence.MatrixUnit<Field2>(2, 1, 0);
        long[] vector = [1, 0];

        var product = MoritaEquivalence.MultiplyMatrix<Field2>(left, right);
        var actedByProduct = bimodule.LeftAct(product, vector);
        var actedSequentially = bimodule.LeftAct(left, bimodule.LeftAct(right, vector));
        Assert.Equal(actedByProduct, actedSequentially);
        Assert.Equal(bimodule.LeftAct(left, vector), bimodule.RightAct(bimodule.LeftAct(left, vector), 1));
        Assert.Equal(new long[] { 1, 0 }, bimodule.RightAct(vector, 1));

        Assert.True(MoritaEquivalence.EquivalentModuleCategoriesOnSmallExample<Field2>());
    }

    [Fact]
    public void Tqft_FunctorPreservesMonoidalStructure()
    {
        CobordismMorphism[] morphisms =
        [
            CobordismMorphism.Identity(0),
            CobordismMorphism.Identity(1),
            CobordismMorphism.Identity(2),
            CobordismMorphism.Circle,
            CobordismMorphism.Cap,
            CobordismMorphism.Cup,
            CobordismMorphism.Swap,
            CobordismMorphism.Cap.Then(CobordismMorphism.Cup),
            CobordismMorphism.Identity(1).Beside(CobordismMorphism.Circle),
        ];

        Assert.True(MonoidalFunctorLaws.Satisfies<
            CobordismVectorTqft<Field2>,
            int,
            CobordismMorphism,
            int,
            FiniteFieldMatrix,
            FiniteCobordismCategory,
            FiniteFieldVectorCategory<Field2>>([0, 1, 2], morphisms));

        Assert.Equal(4, CobordismVectorTqft<Field2>.MapObject(2));
        Assert.Equal(0L, CobordismVectorTqft<Field2>.MapMorphism(CobordismMorphism.Circle)[0, 0]);
        Assert.Equal(2L, CobordismVectorTqft<Field3>.MapMorphism(CobordismMorphism.Circle)[0, 0]);
    }

    private readonly struct Field2 : IPrimeModulus
    {
        public static long Value => 2;
    }

    private readonly struct Field3 : IPrimeModulus
    {
        public static long Value => 3;
    }

    private readonly struct Field5 : IPrimeModulus
    {
        public static long Value => 5;
    }

    private sealed class FiniteFunctionComparer : IEqualityComparer<FiniteFunction>
    {
        public bool Equals(FiniteFunction? left, FiniteFunction? right)
        {
            if (left is null || right is null)
            {
                return ReferenceEquals(left, right);
            }

            if (left.SourceSize != right.SourceSize || left.TargetSize != right.TargetSize)
            {
                return false;
            }

            for (var index = 0; index < left.SourceSize; index++)
            {
                if (left.Apply(index) != right.Apply(index))
                {
                    return false;
                }
            }

            return true;
        }

        public int GetHashCode(FiniteFunction obj) => HashCode.Combine(obj.SourceSize, obj.TargetSize);
    }
}
