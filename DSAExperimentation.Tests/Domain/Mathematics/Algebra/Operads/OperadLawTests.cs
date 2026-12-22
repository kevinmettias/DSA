using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Operads;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Operads;

// The associative, commutative and Lie operads satisfy unit and associativity of substitution and
// equivariance under input permutations; an associative n-ary operation evaluates as the product
// of a U1 monoid; and the Lie operad uses U12's matrix bracket with the Jacobi identity on sl_2.
public sealed class OperadLawTests
{
    [Fact]
    public void AssociativeOperad_SatisfiesUnitAndAssociativityLaws()
    {
        Assert.Equal(1, AssociativeOperad.Identity);
        Assert.Equal(2, AssociativeOperad.Compose(2, 0, AssociativeOperad.Identity));
        Assert.Equal(2, AssociativeOperad.Compose(AssociativeOperad.Identity, 0, 2));

        foreach (var outer in new[] { 1, 2, 3 })
        {
            foreach (var inner in new[] { 1, 2, 3 })
            {
                foreach (var third in new[] { 1, 2, 3 })
                {
                    Assert.Equal(
                        AssociativeOperad.Compose(AssociativeOperad.Compose(outer, 0, inner), 0, third),
                        AssociativeOperad.Compose(outer, 0, AssociativeOperad.Compose(inner, 0, third)));
                }
            }
        }

        Assert.Equal(
            AssociativeOperad.Compose(3, 1, 2),
            AssociativeOperad.Compose(
                AssociativeOperad.Permute(3, [2, 0, 1]),
                0,
                AssociativeOperad.Permute(2, [1, 0])));
        Assert.Equal(2, CommutativeOperad.Compose(2, 0, AssociativeOperad.Identity));
        Assert.Equal(2, LieOperad.Compose(2, 0, 1));
    }

    [Fact]
    public void AssociativeOperadAlgebra_IsMonoidProduct()
    {
        Assert.Equal(
            24L,
            OperadAlgebras.EvaluateAssociative<Multiplication<long>, long>(4, [1L, 2L, 3L, 4L]));
        Assert.Equal(
            1L,
            OperadAlgebras.EvaluateAssociative<Multiplication<long>, long>(1, [1L]));
        Assert.Throws<ArgumentException>(() =>
            OperadAlgebras.EvaluateAssociative<Multiplication<long>, long>(2, [1L]));
    }

    [Fact]
    public void LieOperad_BracketSatisfiesJacobi()
    {
        long[][] basis =
        [
            [0, 1, 0, 0],
            [0, 0, 1, 0],
            [1, 0, 0, 6],
        ];

        foreach (var first in basis)
        {
            foreach (var second in basis)
            {
                foreach (var third in basis)
                {
                    var left = OperadAlgebras.EvaluateLie<PrimeField<ModuloSeven>>(
                        first,
                        OperadAlgebras.EvaluateLie<PrimeField<ModuloSeven>>(second, third, 2),
                        2);
                    var middle = OperadAlgebras.EvaluateLie<PrimeField<ModuloSeven>>(
                        second,
                        OperadAlgebras.EvaluateLie<PrimeField<ModuloSeven>>(third, first, 2),
                        2);
                    var right = OperadAlgebras.EvaluateLie<PrimeField<ModuloSeven>>(
                        third,
                        OperadAlgebras.EvaluateLie<PrimeField<ModuloSeven>>(first, second, 2),
                        2);
                    var sum = new long[4];

                    for (var index = 0; index < 4; index++)
                    {
                        sum[index] = PrimeField<ModuloSeven>.Combine(
                            PrimeField<ModuloSeven>.Combine(left[index], middle[index]),
                            right[index]);
                    }

                    Assert.Equal([0L, 0L, 0L, 0L], sum);
                }
            }
        }
    }
}
