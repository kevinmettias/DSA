using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class BelnapLogicTests
{
    private static readonly BelnapValue[] Values = [BelnapValue.False, BelnapValue.Neither, BelnapValue.Both, BelnapValue.True];

    [Fact]
    public void BelnapLogic_HasNoExplosionFromAContradiction()
    {

        var contradiction = BelnapLogic.Conjunction(BelnapValue.Both, BelnapValue.Both);
        Assert.True(contradiction.IsDesignated);
        Assert.False(BelnapLogic.Entails(contradiction, BelnapValue.False));
        Assert.Equal(BelnapValue.False, BelnapValue.True.Negate());
        Assert.Equal(BelnapValue.Both, BelnapValue.Both.Negate());
    }

    [Fact]
    public void Conjunction_EveryPair_IsTheGreatestLowerBoundInTheLogicalLattice()
    {
        AssertBound(BelnapLogic.Conjunction, (bound, value) => IsAtMost(bound, value));
        Assert.Equal(BelnapValue.False, BelnapLogic.Conjunction(BelnapValue.True, BelnapValue.False));
        Assert.Equal(BelnapValue.False, BelnapLogic.Conjunction(BelnapValue.Both, BelnapValue.Neither));
    }

    [Fact]
    public void Disjunction_EveryPair_IsTheLeastUpperBoundInTheLogicalLattice()
    {
        AssertBound(BelnapLogic.Disjunction, (bound, value) => IsAtMost(value, bound));
        Assert.Equal(BelnapValue.True, BelnapLogic.Disjunction(BelnapValue.True, BelnapValue.False));
        Assert.Equal(BelnapValue.True, BelnapLogic.Disjunction(BelnapValue.Both, BelnapValue.Neither));
    }

    // The bound of each pair, found by trying every value: it bounds both, and every other bound of both bounds it.
    private static void AssertBound(
        Func<BelnapValue, BelnapValue, BelnapValue> combine, Func<BelnapValue, BelnapValue, bool> bounds)
    {
        foreach (var left in Values)
        {
            foreach (var right in Values)
            {
                BelnapValue[] common = [.. Values.Where(value => bounds(value, left) && bounds(value, right))];

                Assert.Equal(Assert.Single(common, value => common.All(other => bounds(other, value))), combine(left, right));
            }
        }
    }

    // Belnap's logical lattice L4 ("A useful four-valued logic", 1977): False below Neither and Both, both below True,
    // Neither and Both incomparable.
    private static bool IsAtMost(BelnapValue lower, BelnapValue upper) =>
        lower == upper || lower == BelnapValue.False || upper == BelnapValue.True;
}
