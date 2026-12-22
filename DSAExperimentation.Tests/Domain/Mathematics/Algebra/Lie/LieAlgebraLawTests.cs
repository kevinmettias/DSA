using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Lie;

// Lie algebra laws over F_7 matrices: sl_2 and gl_2 brackets are alternating and satisfy the Jacobi
// identity on every basis triple, and the A_3 Dynkin diagram is the path graph over ISuccessors.
public sealed class LieAlgebraLawTests
{
    private static readonly long[][] Gl2Basis =
    [
        [1, 0, 0, 0],
        [0, 1, 0, 0],
        [0, 0, 1, 0],
        [0, 0, 0, 1],
    ];

    private static readonly long[][] Sl2Basis =
    [
        [0, 1, 0, 0],
        [0, 0, 1, 0],
        [1, 0, 0, 6],
    ];

    [Fact]
    public void Gl2_SatisfiesAlternatingAndJacobiLaws() => AssertLieLaws<ModulusSeven, Gl2MatrixAlgebra>(Gl2Basis);

    [Fact]
    public void Sl2_SatisfiesAlternatingAndJacobiLaws() => AssertLieLaws<ModulusSeven, Sl2MatrixAlgebra>(Sl2Basis);

    [Fact]
    public void DynkinDiagramA3_IsThePathGraph()
    {
        var diagram = new DynkinDiagramA(3);

        Assert.Equal([1], Children(diagram, 0));
        Assert.Equal([0, 2], Children(diagram, 1));
        Assert.Equal([1], Children(diagram, 2));
    }

    private static void AssertLieLaws<TModulus, TAlgebra>(long[][] basis)
        where TModulus : struct, IPrimeModulus
        where TAlgebra : ILieAlgebra<PrimeField<TModulus>, long[]>
    {
        var zero = new long[] { 0, 0, 0, 0 };

        foreach (var left in basis)
        {
            Assert.Equal(zero, TAlgebra.Bracket(left, left));

            foreach (var right in basis)
            {
                Assert.Equal(
                    Negate<TModulus>(TAlgebra.Bracket(right, left)),
                    TAlgebra.Bracket(left, right));

                foreach (var third in basis)
                {
                    var jacobi = Add<TModulus>(
                        TAlgebra.Bracket(left, TAlgebra.Bracket(right, third)),
                        Add<TModulus>(
                            TAlgebra.Bracket(right, TAlgebra.Bracket(third, left)),
                            TAlgebra.Bracket(third, TAlgebra.Bracket(left, right))));
                    Assert.Equal(zero, jacobi);
                }
            }
        }
    }

    private static List<int> Children(DynkinDiagramA diagram, int vertex)
    {
        var children = diagram.Successors(vertex);
        var list = new List<int>();

        for (var index = 0; index < children.Count; index++)
        {
            list.Add(children.Get(index));
        }

        return list;
    }

    private static long[] Negate<TModulus>(long[] matrix)
        where TModulus : struct, IPrimeModulus
    {
        var result = new long[matrix.Length];

        for (var index = 0; index < matrix.Length; index++)
        {
            result[index] = PrimeField<TModulus>.Invert(matrix[index]);
        }

        return result;
    }

    private static long[] Add<TModulus>(long[] left, long[] right)
        where TModulus : struct, IPrimeModulus
    {
        var result = new long[left.Length];

        for (var index = 0; index < left.Length; index++)
        {
            result[index] = PrimeField<TModulus>.Combine(left[index], right[index]);
        }

        return result;
    }

    private static long[] Commutator<TModulus>(long[] left, long[] right)
        where TModulus : struct, IPrimeModulus
    {
        var product = Multiply<TModulus>(left, right);
        var reverse = Multiply<TModulus>(right, left);

        return Add<TModulus>(product, Negate<TModulus>(reverse));
    }

    private static long[] Multiply<TModulus>(long[] left, long[] right)
        where TModulus : struct, IPrimeModulus
    {
        long[][] matrices = [left, right];
        var result = new long[4];

        for (var row = 0; row < 2; row++)
        {
            for (var column = 0; column < 2; column++)
            {
                var sum = PrimeField<TModulus>.Identity;

                for (var inner = 0; inner < 2; inner++)
                {
                    sum = PrimeField<TModulus>.Combine(
                        sum,
                        PrimeField<TModulus>.Multiply(
                            matrices[0][row * 2 + inner],
                            matrices[1][inner * 2 + column]));
                }

                result[row * 2 + column] = sum;
            }
        }

        return result;
    }

    private readonly struct ModulusSeven : IPrimeModulus
    {
        public static long Value => 7;
    }

    private readonly struct Gl2MatrixAlgebra : ILieAlgebra<PrimeField<ModulusSeven>, long[]>
    {
        public static long[] Bracket(long[] left, long[] right) => Commutator<ModulusSeven>(left, right);
    }

    private readonly struct Sl2MatrixAlgebra : ILieAlgebra<PrimeField<ModulusSeven>, long[]>
    {
        public static long[] Bracket(long[] left, long[] right) => Commutator<ModulusSeven>(left, right);
    }
}
