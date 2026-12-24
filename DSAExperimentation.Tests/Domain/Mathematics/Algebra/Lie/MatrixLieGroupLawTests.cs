using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Lie;

// The classical matrix Lie groups' finite shadows over F_7: GL2, SO2, SU2 and Sp2 structure constants
// reproduce the basis brackets, and the nilpotent exponential satisfies exp(0)=I and exp(E01)=I+E01.
public sealed class MatrixLieGroupLawTests
{
    [Fact]
    public void Gl2_SatisfiesTheStructureConstantsLaw() =>
        AssertStructureConstants<ModulusSeven, Gl2MatrixLieGroup<PrimeField<ModulusSeven>>>();

    [Fact]
    public void So2_SatisfiesTheStructureConstantsLaw() =>
        AssertStructureConstants<ModulusSeven, So2MatrixLieGroup<PrimeField<ModulusSeven>>>();

    [Fact]
    public void Su2_SatisfiesTheStructureConstantsLaw() =>
        AssertStructureConstants<ModulusSeven, Su2MatrixLieGroup<PrimeField<ModulusSeven>>>();

    [Fact]
    public void Sp2_SatisfiesTheStructureConstantsLaw() =>
        AssertStructureConstants<ModulusSeven, Sp2MatrixLieGroup<PrimeField<ModulusSeven>>>();

    [Fact]
    public void NilpotentExponential_EqualsIdentityPlusMatrix()
    {
        var zero = new long[] { 0, 0, 0, 0 };
        var identity = new long[] { 1, 0, 0, 1 };
        var nilpotent = new long[] { 0, 1, 0, 0 };

        Assert.Equal(identity, MatrixLieAlgebra<PrimeField<ModulusSeven>>.ExponentialOfNilpotent(zero, 2));
        Assert.Equal(new long[] { 1, 1, 0, 1 }, MatrixLieAlgebra<PrimeField<ModulusSeven>>.ExponentialOfNilpotent(nilpotent, 2));
    }

    private static void AssertStructureConstants<TModulus, TGroup>()
        where TModulus : struct, IPrimeModulus
        where TGroup : IMatrixLieGroup<PrimeField<TModulus>>
    {
        var basis = TGroup.Basis;
        var constants = TGroup.StructureConstants;

        for (var left = 0; left < basis.Length; left++)
        {
            for (var right = 0; right < basis.Length; right++)
            {
                var expected = MatrixLieAlgebra<PrimeField<TModulus>>.Bracket(basis[left], basis[right], TGroup.MatrixSize);
                var rebuilt = new long[expected.Length];

                for (var result = 0; result < basis.Length; result++)
                {
                    var coefficient = constants[left][right][result];

                    for (var entry = 0; entry < rebuilt.Length; entry++)
                    {
                        rebuilt[entry] = PrimeField<TModulus>.Combine(
                            rebuilt[entry],
                            PrimeField<TModulus>.Multiply(coefficient, basis[result][entry]));
                    }
                }

                Assert.Equal(expected, rebuilt);
            }
        }
    }

    private readonly struct ModulusSeven : IPrimeModulus
    {
        public static long Value => 7;
    }

    // The series divides by 2!, which has no inverse modulo 2; and a matrix with no zero power has no finite series.
    [Fact]
    public void NilpotentExponential_WhereTheSeriesHasNoValue_IsRefused()
    {
        long[] shift = [0, 1, 0, 0, 0, 1, 0, 0, 0];

        Assert.Throws<ArgumentException>(() => MatrixLieAlgebra<PrimeField<ModulusTwo>>.ExponentialOfNilpotent(shift, 3));
        Assert.Throws<ArgumentException>(() => MatrixLieAlgebra<PrimeField<ModulusSeven>>.ExponentialOfNilpotent([1, 0, 0, 1], 2));
        Assert.Equal([1, 1, 4, 0, 1, 1, 0, 0, 1], MatrixLieAlgebra<PrimeField<ModulusSeven>>.ExponentialOfNilpotent(shift, 3));
        Assert.Equal([1, 1, 0, 1], MatrixLieAlgebra<PrimeField<ModulusTwo>>.ExponentialOfNilpotent([0, 1, 0, 0], 2));
    }

    private readonly struct ModulusTwo : IPrimeModulus
    {
        public static long Value => 2;
    }
}
