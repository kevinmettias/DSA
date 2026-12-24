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

    // The norm of a principal ideal is the generator's norm x^2 + 5y^2, here past an int.
    [Fact]
    public void Norms_PastAnInt_AreExact()
    {
        Assert.Equal(60_000L * 60_000 + 5 * 7 * 7, Ring.Principal(60_000, 7).Norm);
        Assert.Equal(4L * 40_000 * 40_000, Ring.Multiply(Ring.Principal(40_000, 0), Ring.Principal(2, 0)).Norm);
        Assert.Equal(new QuadraticIdeal(9 * 77_777, 0, 9 * 77_777), Ring.Multiply(Ring.Principal(77_777, 0), Ring.Principal(9, 0)));
        Assert.True(Ring.Principal(50_000, 0).Contains(0, 1_000_000_000));
        Assert.Equal(-4_294_967_296, new QuadraticForm(1, 0, 1 << 30).Discriminant);
    }

    [Fact]
    public void ClassNumber_OfADiscriminantThatNoFormHas_IsRefused()
    {
        Assert.Equal([1, 3, 5, 7], new[] { -163, -23, -47, -71 }.Select(BinaryQuadraticForms.ClassNumber));
        Assert.Throws<ArgumentOutOfRangeException>(() => BinaryQuadraticForms.ClassNumber(-6));
    }

    // The default value of the type is no ring: with D = 0 the square root of -D is 0 and the ideals of Z remain, which
    // are not those of any quadratic order. Every answer says so instead of standing for a ring that does not exist.
    [Fact]
    public void QuadraticIntegerRing_ByDefault_IsNoRing()
    {
        var ring = default(QuadraticIntegerRing);

        Assert.Throws<InvalidOperationException>(() => _ = ring.D);
        Assert.Throws<InvalidOperationException>(() => _ = ring.UnitIdeal);
        Assert.Throws<InvalidOperationException>(() => ring.Principal(2, 1));
        Assert.Throws<InvalidOperationException>(() => ring.FromGenerators((1, 0)));
        Assert.Throws<InvalidOperationException>(() => ring.Multiply(new QuadraticIdeal(1, 0, 1), new QuadraticIdeal(1, 0, 1)));
        Assert.Throws<InvalidOperationException>(() => ring.IdealsUpToNorm(4));
    }
}
