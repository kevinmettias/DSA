using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings;

// The laws of rings, commutative rings and fields over every choice of one, two and three elements of a sample.
internal static class RingLaws
{
    public static void Hold<TElement, TRing>(IReadOnlyList<TElement> sample)
        where TElement : notnull
        where TRing : struct, IRing<TElement>
    {
        foreach (var value in sample)
        {
            Assert.Equal(value, TRing.Combine(value, TRing.Identity));
            Assert.Equal(value, TRing.Combine(TRing.Identity, value));
            Assert.Equal(TRing.Identity, TRing.Combine(value, TRing.Invert(value)));
            Assert.Equal(TRing.Identity, TRing.Combine(TRing.Invert(value), value));
            Assert.Equal(value, TRing.Multiply(value, TRing.One));
            Assert.Equal(value, TRing.Multiply(TRing.One, value));
            Assert.Equal(TRing.Identity, TRing.Multiply(value, TRing.Identity));
            Assert.Equal(TRing.Identity, TRing.Multiply(TRing.Identity, value));

            foreach (var other in sample)
            {
                Assert.Equal(TRing.Combine(value, other), TRing.Combine(other, value));

                foreach (var third in sample)
                {
                    Assert.Equal(
                        TRing.Combine(TRing.Combine(value, other), third),
                        TRing.Combine(value, TRing.Combine(other, third)));
                    Assert.Equal(
                        TRing.Multiply(TRing.Multiply(value, other), third),
                        TRing.Multiply(value, TRing.Multiply(other, third)));
                    Assert.Equal(
                        TRing.Multiply(value, TRing.Combine(other, third)),
                        TRing.Combine(TRing.Multiply(value, other), TRing.Multiply(value, third)));
                    Assert.Equal(
                        TRing.Multiply(TRing.Combine(value, other), third),
                        TRing.Combine(TRing.Multiply(value, third), TRing.Multiply(other, third)));
                }
            }
        }
    }

    public static void HoldAndCommute<TElement, TRing>(IReadOnlyList<TElement> sample)
        where TElement : notnull
        where TRing : struct, ICommutativeRing<TElement>
    {
        Hold<TElement, TRing>(sample);

        foreach (var left in sample)
        {
            foreach (var right in sample)
            {
                Assert.Equal(TRing.Multiply(left, right), TRing.Multiply(right, left));
            }
        }
    }

    public static void HoldForAField<TElement, TField>(IReadOnlyList<TElement> sample)
        where TElement : notnull
        where TField : struct, IField<TElement>
    {
        HoldAndCommute<TElement, TField>(sample);

        var equality = EqualityComparer<TElement>.Default;

        foreach (var value in sample.Where(value => !equality.Equals(value, TField.Identity)))
        {
            var inverse = TField.MultiplicativeInverse(value);

            Assert.False(equality.Equals(inverse, TField.Identity));
            Assert.Equal(TField.One, TField.Multiply(value, inverse));
            Assert.Equal(TField.One, TField.Multiply(inverse, value));
        }
    }
}
