using DSAExperimentation.Domain.Mathematics.Algebra.NumberFields;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.NumberFields;

// In Z[√-5], ideals of norm at most 2 are O and P2=(1,1,2); P2²=(2) is principal; the norm is
// multiplicative on the enumerated ideals; and the reduced forms of discriminant -20 are (1,0,5)
// and (2,2,3), giving class number 2. Z[i] (discriminant -4) has class number 1.
public sealed class QuadraticIdealsTests
{
    private static readonly QuadraticIntegerRing Ring = new(5);

    [Fact]
    public void IdealsUpToNormTwo_AreUnitAndP2()
    {
        var ideals = Ring.IdealsUpToNorm(2);

        Assert.Equal(2, ideals.Count);
        Assert.Contains(new QuadraticIdeal(1, 0, 1), ideals);
        Assert.Contains(new QuadraticIdeal(1, 1, 2), ideals);
    }

    [Fact]
    public void P2Squared_IsPrincipalIdealGeneratedByTwo()
    {
        var p2 = new QuadraticIdeal(1, 1, 2);
        var square = Ring.Multiply(p2, p2);

        Assert.Equal(Ring.Principal(2, 0), square);
        Assert.Equal(4, square.Norm);
    }

    [Fact]
    public void IdealNorm_IsMultiplicativeOnEnumeratedIdeals()
    {
        var ideals = Ring.IdealsUpToNorm(3);

        foreach (var left in ideals)
        {
            foreach (var right in ideals)
            {
                var product = Ring.Multiply(left, right);
                Assert.Equal(left.Norm * right.Norm, product.Norm);
            }
        }
    }

    [Fact]
    public void ReducedForms_OfDiscriminantMinusTwenty_AreTwoClasses()
    {
        var forms = BinaryQuadraticForms.ReducedPrimitiveForms(-20);

        Assert.Equal([new QuadraticForm(1, 0, 5), new QuadraticForm(2, 2, 3)], forms);
        Assert.Equal(2, BinaryQuadraticForms.ClassNumber(-20));
        Assert.Equal(1, BinaryQuadraticForms.ClassNumber(-4));
    }
}
