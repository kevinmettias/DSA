using DSAExperimentation.Domain.Mathematics.Algebra.Clifford;
using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Clifford;

// The Clifford algebra laws over F_7: diagonal q(x,y)=x^2+y^2 makes v^2=q(v) for every vector,
// the Cl(2) multiplication table has e1^2=e2^2=1, e1e2=-e2e1 and (e1e2)^2=-1; the exterior algebra
// q=0 squares every generator to zero; Spin(2) is the one-dimensional zero-bracket witness.
public sealed class CliffordAlgebraLawTests
{
    [Fact]
    public void Cl2_MatchesKnownMultiplicationTableAndQuadraticLaw()
    {
        var algebra = new FiniteCliffordAlgebra<PrimeField<ModulusSeven>>([1, 1]);
        var one = Basis(4, 0);
        var e1 = Basis(4, 1);
        var e2 = Basis(4, 2);
        var e12 = Basis(4, 3);

        Assert.Equal(one, algebra.Multiply(e1, e1));
        Assert.Equal(one, algebra.Multiply(e2, e2));
        Assert.Equal(e12, algebra.Multiply(e1, e2));
        Assert.Equal(Scale(4, e12, 6), algebra.Multiply(e2, e1));
        Assert.Equal(Scale(4, one, 6), algebra.Multiply(e12, e12));

        var form = new DiagonalQuadraticForm<PrimeField<ModulusSeven>>([1, 1]);
        foreach (var vector in new long[][] { [1, 2], [3, 5], [0, 6] })
        {
            var algebraVector = new long[4];
            algebraVector[1] = vector[0];
            algebraVector[2] = vector[1];
            var square = algebra.Multiply(algebraVector, algebraVector);
            var expected = Basis(4, 0);
            expected[0] = form.Evaluate(vector);
            Assert.Equal(expected, square);
        }
    }

    [Fact]
    public void ExteriorAlgebra_SquaresGeneratorsToZero()
    {
        var exterior = new FiniteCliffordAlgebra<PrimeField<ModulusSeven>>([0, 0]);
        var e1 = Basis(4, 1);
        var e2 = Basis(4, 2);
        var e12 = Basis(4, 3);

        Assert.Equal(new long[4], exterior.Multiply(e1, e1));
        Assert.Equal(new long[4], exterior.Multiply(e2, e2));
        Assert.Equal(e12, exterior.Multiply(e1, e2));
        Assert.Equal(new long[4], exterior.Multiply(e12, e12));
    }

    [Fact]
    public void Spin2_IsTheOneDimensionalZeroBracketWitness()
    {
        var group = typeof(Spin2MatrixLieGroup<PrimeField<ModulusSeven>>);
        Assert.Equal(2, Spin2MatrixLieGroup<PrimeField<ModulusSeven>>.MatrixSize);
        Assert.Single(Spin2MatrixLieGroup<PrimeField<ModulusSeven>>.Basis);
        Assert.Equal(0, Spin2MatrixLieGroup<PrimeField<ModulusSeven>>.StructureConstants[0][0][0]);
        Assert.NotNull(group);
    }

    private static long[] Basis(int length, int index)
    {
        var vector = new long[length];
        vector[index] = 1;
        return vector;
    }

    private static long[] Scale(int length, long[] vector, long scalar)
    {
        var result = new long[length];

        for (var index = 0; index < length; index++)
        {
            result[index] = PrimeField<ModulusSeven>.Multiply(vector[index], scalar);
        }

        return result;
    }

    private readonly struct ModulusSeven : IPrimeModulus
    {
        public static long Value => 7;
    }
}
