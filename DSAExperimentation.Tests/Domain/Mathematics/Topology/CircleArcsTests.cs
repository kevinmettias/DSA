using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

public sealed partial class CircleArcsTests
{
    [Theory]
    [InlineData(5, 4, 1, 4)]
    [InlineData(-1, 4, 3, 4)]
    [InlineData(-2, 1, 0, 1)]
    [InlineData(3, 1, 0, 1)]
    [InlineData(2, 3, 2, 3)]
    public void PartOfTurn_WholeTurns_AreSetAside(int turns, int over, int part, int partOver) =>
        Assert.Equal(new Rational(part, partOver), CircleArcs.PartOfTurn(new Rational(turns, over)));

    [Fact]
    public void SmallerBetween_EveryPairOfTwelfths_IsTheFewestStepsEitherWay()
    {
        for (var one = 0; one < 12; one++)
        {
            for (var other = 0; other < 12; other++)
            {
                var steps = Math.Abs(one - other);
                var (start, end) = (new Rational(one, 12), new Rational(other, 12));

                Assert.Equal(new Rational(Math.Min(steps, 12 - steps), 12), CircleArcs.SmallerBetween(start, end));
                Assert.Equal(CircleArcs.PartOfTurn(CircleArcs.From(start, end) + CircleArcs.From(end, start)), Rational.Identity);
            }
        }
    }
}
