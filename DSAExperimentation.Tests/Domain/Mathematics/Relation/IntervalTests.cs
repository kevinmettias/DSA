using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

// The interval lattice: hull and intersection with absorption and the lattice laws including the
// empty bottom, inclusion monotonicity of the elementary interval operations, and the fixed-point
// soundness of an inclusion-monotone interval iteration.
public sealed class IntervalTests
{
    private static readonly Interval[] Samples =
    [
        Interval.Empty,
        Interval.Of(0.0, 1.0),
        Interval.Singleton(2.0),
        Interval.Of(-1.0, 3.0),
        Interval.Of(2.0, 4.0),
    ];

    [Fact]
    public void JoinIsHull_AndMeetIsIntersection()
    {
        Assert.Equal(Interval.Of(-1.0, 3.0), Interval.Join(Interval.Of(-1.0, 1.0), Interval.Of(0.0, 3.0)));
        Assert.Equal(Interval.Of(0.0, 1.0), Interval.Meet(Interval.Of(-1.0, 1.0), Interval.Of(0.0, 3.0)));
        Assert.Equal(Interval.Empty, Interval.Meet(Interval.Of(0.0, 1.0), Interval.Of(2.0, 3.0)));
        Assert.Equal(Interval.Of(2.0, 4.0), Interval.Join(Interval.Empty, Interval.Of(2.0, 4.0)));
        Assert.True(Interval.Of(0.0, 1.0).IsSubsetOf(Interval.Of(-1.0, 2.0)));
        Assert.True(Interval.Empty.IsSubsetOf(Interval.Of(0.0, 1.0)));
        Assert.False(Interval.Of(0.0, 2.0).IsSubsetOf(Interval.Of(0.0, 1.0)));
    }

    [Fact]
    public void LatticeLaws_HoldIncludingEmpty()
    {
        foreach (var value in Samples)
        {
            Assert.Equal(value, Interval.Meet(value, value));
            Assert.Equal(value, Interval.Join(value, value));

            foreach (var other in Samples)
            {
                Assert.Equal(Interval.Meet(value, other), Interval.Meet(other, value));
                Assert.Equal(Interval.Join(value, other), Interval.Join(other, value));
                Assert.Equal(value, Interval.Meet(value, Interval.Join(value, other)));
                Assert.Equal(value, Interval.Join(value, Interval.Meet(value, other)));

                foreach (var third in Samples)
                {
                    Assert.Equal(
                        Interval.Meet(Interval.Meet(value, other), third),
                        Interval.Meet(value, Interval.Meet(other, third)));
                    Assert.Equal(
                        Interval.Join(Interval.Join(value, other), third),
                        Interval.Join(value, Interval.Join(other, third)));
                }
            }
        }
    }

    [Fact]
    public void ElementaryOperations_AreInclusionMonotone()
    {
        var leftSmall = Interval.Of(0.0, 1.0);
        var leftLarge = Interval.Of(-1.0, 2.0);
        var rightSmall = Interval.Of(1.0, 3.0);
        var rightLarge = Interval.Of(0.0, 4.0);

        Assert.True(Interval.Add(leftSmall, rightSmall).IsSubsetOf(Interval.Add(leftLarge, rightLarge)));
        Assert.True(Interval.Subtract(leftSmall, rightSmall).IsSubsetOf(Interval.Subtract(leftLarge, rightLarge)));
        Assert.True(Interval.Multiply(leftSmall, rightSmall).IsSubsetOf(Interval.Multiply(leftLarge, rightLarge)));
        Assert.True(Interval.Scale(leftSmall, 2.0).IsSubsetOf(Interval.Scale(leftLarge, 2.0)));
        Assert.True(Interval.Scale(leftSmall, -2.0).IsSubsetOf(Interval.Scale(leftLarge, -2.0)));
    }

    [Fact]
    public void FixedPointIteration_KeepsTheFixedPointEnclosed()
    {
        // f(x) = x / 2 + 1 has the fixed point 2; [0, 10] contains it, and the interval extension of
        // the inclusion-monotone map narrows around it while always containing it.
        var current = Interval.Of(0.0, 10.0);

        for (var step = 0; step < 8; step++)
        {
            current = Interval.Add(Interval.Scale(current, 0.5), Interval.Singleton(1.0));
            Assert.True(current.Contains(2.0));
            Assert.True(current.Low >= 0.0 && current.High <= 10.0);
        }

        Assert.True(current.IsSubsetOf(Interval.Of(1.0, 2.1)));
    }
}
