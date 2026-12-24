using DSAExperimentation.Domain.Mathematics.Relation.Constraint;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Constraint;

// The constraint's bounds, read on an assignment: a member listed twice counts twice, each factory sets
// the bounds it names, bounds nothing meets are unsatisfiable rather than refused, and a negative member
// is refused.
public sealed class BooleanCardinalityConstraintTests
{
    // Variables 0 and 2 true, 1 false.
    private static readonly bool[] Assignment = [true, false, true];

    [Theory]
    [InlineData(2, true)]
    [InlineData(1, false)]
    [InlineData(3, false)]
    public void Exactly_CountsAMemberListedTwiceTwice(int count, bool holds) =>
        Assert.Equal(holds, BooleanCardinalityConstraint.Exactly([0, 0, 1], count).IsSatisfiedBy(Assignment));

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    public void AtMost_HoldsUpToItsCount(int count, bool holds) =>
        Assert.Equal(holds, BooleanCardinalityConstraint.AtMost([0, 1, 2], count).IsSatisfiedBy(Assignment));

    [Theory]
    [InlineData(2, true)]
    [InlineData(3, false)]
    public void AtLeast_HoldsFromItsCount(int count, bool holds) =>
        Assert.Equal(holds, BooleanCardinalityConstraint.AtLeast([0, 1, 2], count).IsSatisfiedBy(Assignment));

    [Fact]
    public void AtLeast_ReachesUpToEveryMember()
    {
        var constraint = BooleanCardinalityConstraint.AtLeast([0, 1, 2], 1);

        Assert.Equal((1, 3), (constraint.Lower, constraint.Upper));
    }

    [Theory]
    [InlineData(0, 2, true)]
    [InlineData(4, 5, false)]
    [InlineData(-1, -1, false)]
    [InlineData(2, 1, false)]
    public void IsSatisfiable_IsWhetherSomeCountMeetsTheBounds(int lower, int upper, bool satisfiable) =>
        Assert.Equal(satisfiable, BooleanCardinalityConstraint.Between([0, 1, 2], lower, upper).IsSatisfiable);

    [Fact]
    public void Members_AreCopied()
    {
        int[] members = [0, 1];
        var constraint = BooleanCardinalityConstraint.Exactly(members, 1);
        members[0] = 2;

        Assert.Equal([0, 1], constraint.Members.ToArray());
    }

    [Fact]
    public void Exactly_ANegativeMember_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BooleanCardinalityConstraint.Exactly([0, -1], 1));

    // A member listed twice adds 0 or 2, never 1; every small constraint is compared with trying each assignment.
    [Fact]
    public void IsSatisfiable_WithRepeatedMembers_MatchesTryingEveryAssignment()
    {
        Assert.False(BooleanCardinalityConstraint.Exactly([0, 0], 1).IsSatisfiable);

        int[][] memberships = [[], [0], [0, 0], [0, 1], [0, 0, 1], [0, 0, 1, 1], [0, 0, 0, 1, 1], [0, 0, 0, 1, 1, 2, 2, 2]];

        foreach (var members in memberships)
        {
            for (var lower = -1; lower <= members.Length + 1; lower++)
            {
                for (var upper = -1; upper <= members.Length + 1; upper++)
                {
                    var constraint = BooleanCardinalityConstraint.Between(members, lower, upper);
                    var expected = Enumerable.Range(0, 8).Any(mask =>
                        constraint.IsSatisfiedBy([(mask & 1) != 0, (mask & 2) != 0, (mask & 4) != 0]));

                    Assert.Equal(expected, constraint.IsSatisfiable);
                }
            }
        }
    }
}
