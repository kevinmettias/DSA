using DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Fuzzy;

// Min and Łukasiewicz t-norms are commutative monoids on the five-valued truth lattice, the Boolean
// product t-norm is a monoid on {0,1}, the five-element MV-algebra satisfies its negation,
// De Morgan and complement laws, and fuzzy complement is involutive.
public sealed class FuzzyLawTests
{
    [Fact]
    public void MinimumTNorm_IsCommutativeMonoidOnFiveValues()
    {
        for (var left = 0; left <= 4; left++)
        {
            Assert.Equal(left, MinimumTNorm5.Combine(left, MinimumTNorm5.Identity));

            for (var right = 0; right <= 4; right++)
            {
                Assert.Equal(MinimumTNorm5.Combine(left, right), MinimumTNorm5.Combine(right, left));

                for (var third = 0; third <= 4; third++)
                {
                    Assert.Equal(
                        MinimumTNorm5.Combine(MinimumTNorm5.Combine(left, right), third),
                        MinimumTNorm5.Combine(left, MinimumTNorm5.Combine(right, third)));
                }
            }
        }
    }

    [Fact]
    public void LukasiewiczTNorm_IsCommutativeMonoidOnFiveValues()
    {
        for (var left = 0; left <= 4; left++)
        {
            Assert.Equal(left, LukasiewiczTNorm5.Combine(left, LukasiewiczTNorm5.Identity));

            for (var right = 0; right <= 4; right++)
            {
                Assert.Equal(LukasiewiczTNorm5.Combine(left, right), LukasiewiczTNorm5.Combine(right, left));

                for (var third = 0; third <= 4; third++)
                {
                    Assert.Equal(
                        LukasiewiczTNorm5.Combine(LukasiewiczTNorm5.Combine(left, right), third),
                        LukasiewiczTNorm5.Combine(left, LukasiewiczTNorm5.Combine(right, third)));
                }
            }
        }
    }

    [Fact]
    public void ProductTNorm_IsMonoidOnBooleans()
    {
        for (var left = 0; left <= 1; left++)
        {
            Assert.Equal(left, ProductTNorm2.Combine(left, ProductTNorm2.Identity));

            for (var right = 0; right <= 1; right++)
            {
                Assert.Equal(ProductTNorm2.Combine(left, right), ProductTNorm2.Combine(right, left));
            }
        }
    }

    [Fact]
    public void MVAlgebra_SatisfiesNegationAndDeMorganLaws()
    {
        for (var first = 0; first <= 4; first++)
        {
            Assert.Equal(first, LukasiewiczMVAlgebra5.Negate(LukasiewiczMVAlgebra5.Negate(first)));
            Assert.Equal(LukasiewiczMVAlgebra5.One, LukasiewiczMVAlgebra5.StrongJoin(first, LukasiewiczMVAlgebra5.Negate(first)));
            Assert.Equal(LukasiewiczMVAlgebra5.Zero, LukasiewiczMVAlgebra5.StrongMeet(first, LukasiewiczMVAlgebra5.Negate(first)));

            for (var second = 0; second <= 4; second++)
            {
                Assert.Equal(
                    LukasiewiczMVAlgebra5.StrongMeet(
                        LukasiewiczMVAlgebra5.Negate(first),
                        LukasiewiczMVAlgebra5.Negate(second)),
                    LukasiewiczMVAlgebra5.Negate(
                        LukasiewiczMVAlgebra5.StrongJoin(first, second)));
            }
        }
    }

    [Fact]
    public void FuzzyComplement_IsInvolutive()
    {
        var fuzzy = new FuzzySet5(new Dictionary<int, int> { [1] = 4, [2] = 1 });
        var complement = fuzzy.Complement();

        Assert.Equal(0, complement.Membership(1));
        Assert.Equal(3, complement.Membership(2));
        Assert.Equal(4, complement.Complement().Membership(1));
        Assert.Equal(1, complement.Complement().Membership(2));
    }

    // An element outside a set belongs to its complement, whether or not the set ever named it.
    [Fact]
    public void FuzzyComplement_OfAnElementNeverNamed_IsFullMembership()
    {
        var complement = new FuzzySet5(new Dictionary<int, int> { [1] = 4 }).Complement();

        Assert.Equal(4, complement.Membership(7));
        Assert.Equal(0, complement.Complement().Membership(7));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FuzzySet5(new Dictionary<int, int> { [1] = 5 }));
    }
}
