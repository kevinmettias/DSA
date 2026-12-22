using System.Numerics;
using DSAExperimentation.Algorithms.Search.ModelCounting;
using DSAExperimentation.Domain.Mathematics.Relation.Constraint;

namespace DSAExperimentation.Tests.Algorithms.Search.ModelCounting;

// The counts are those found by trying every assignment: on random small systems - members repeated,
// bounds of every kind including ones nothing meets, free variables among the constrained - every
// count, in all, per variable, to every total and one past either end, agrees with the brute force.
// Forty independent pairs count 2^40 at once, which only searching the parts apart can do; free
// variables alone are binomial; a constraint that cannot be met, even one with no members, leaves no
// assignment; and a variable outside the system is refused.
public sealed class CardinalityModelCountingTests
{
    private const int RandomSystems = 400;
    private const int MostVariables = 10;
    private const int MostConstraints = 5;
    private const int MostMembers = 4;
    private const int Seed = 2026;
    private const int SeparatePairs = 40;

    [Fact]
    public void Count_RandomSystems_AgreeWithTryingEveryAssignment()
    {
        var random = new Random(Seed);

        for (var system = 0; system < RandomSystems; system++)
        {
            var variableCount = random.Next(MostVariables + 1);
            var constraints = RandomConstraints(random, variableCount);
            var models = CardinalityModelCounting.Count(variableCount, constraints);
            var brute = BruteForce.Tally(variableCount, constraints);

            Assert.Equal(brute.Count, models.Count);

            for (var trueCount = -1; trueCount <= variableCount + 1; trueCount++)
            {
                Assert.Equal(brute.Holding(trueCount), models.CountHolding(trueCount));
            }

            for (var variable = 0; variable < variableCount; variable++)
            {
                Assert.Equal(brute.WithTrue(variable), models.CountWithTrue(variable));

                for (var trueCount = -1; trueCount <= variableCount + 1; trueCount++)
                {
                    Assert.Equal(brute.HoldingWithTrue(trueCount, variable), models.CountHoldingWithTrue(trueCount, variable));
                }
            }
        }
    }

    // Exactly one of each pair: 2^40 assignments, all making 40 true, each variable true in half.
    [Fact]
    public void Count_ManyIndependentParts_CountsTheirProductWithoutSearchingIt()
    {
        var constraints = Enumerable.Range(0, SeparatePairs)
            .Select(pair => BooleanCardinalityConstraint.Exactly([2 * pair, (2 * pair) + 1], 1))
            .ToArray();

        var models = CardinalityModelCounting.Count(2 * SeparatePairs, constraints);

        Assert.Equal(BigInteger.One << SeparatePairs, models.Count);
        Assert.Equal(BigInteger.One << SeparatePairs, models.CountHolding(SeparatePairs));
        Assert.Equal(BigInteger.Zero, models.CountHolding(SeparatePairs - 1));
        Assert.Equal(BigInteger.One << (SeparatePairs - 1), models.CountWithTrue(17));
    }

    // Five free variables: 32 assignments, C(5, 2) = 10 making two true, C(4, 1) = 4 of them with a given one.
    [Fact]
    public void Count_FreeVariablesAlone_AreBinomial()
    {
        var models = CardinalityModelCounting.Count(5, []);

        Assert.Equal<(BigInteger, BigInteger, BigInteger, BigInteger)>(
            (32, 16, 10, 4),
            (models.Count, models.CountWithTrue(3), models.CountHolding(2), models.CountHoldingWithTrue(2, 3)));
    }

    public static TheoryData<int, int> UnmeetableBounds => new()
    {
        { 4, 5 },   // more than the members
        { -2, -1 }, // fewer than none
        { 2, 1 },   // a lower above the upper
    };

    [Theory]
    [MemberData(nameof(UnmeetableBounds))]
    public void Count_AConstraintNothingMeets_LeavesNoAssignment(int lower, int upper)
    {
        var models = CardinalityModelCounting.Count(4, [BooleanCardinalityConstraint.Between([0, 1, 2], lower, upper)]);

        Assert.Equal(BigInteger.Zero, models.Count);
        Assert.Equal(BigInteger.Zero, models.CountWithTrue(3));
        Assert.Equal(BigInteger.Zero, models.CountHoldingWithTrue(1, 0));
    }

    // A constraint with no members joins no part, yet it still holds or fails.
    [Theory]
    [InlineData(0, 8)]
    [InlineData(1, 0)]
    public void Count_AConstraintWithNoMembers_HoldsOnlyWhenZeroMeetsIt(int lower, int expected)
    {
        var models = CardinalityModelCounting.Count(3, [BooleanCardinalityConstraint.Between([], lower, 2)]);

        Assert.Equal(new BigInteger(expected), models.Count);
    }

    [Fact]
    public void Count_AMemberPastTheVariables_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CardinalityModelCounting.Count(2, [BooleanCardinalityConstraint.Exactly([0, 2], 1)]));

    [Fact]
    public void CountWithTrue_AVariablePastTheSystem_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CardinalityModelCounting.Count(2, []).CountWithTrue(2));

    // A random system: each constraint over a few members, repeats allowed, its bounds an exact count,
    // an upper or lower one, or a range - sometimes past what its members can meet.
    private static BooleanCardinalityConstraint[] RandomConstraints(Random random, int variableCount)
    {
        if (variableCount == 0)
        {
            return [];
        }

        var constraints = new BooleanCardinalityConstraint[random.Next(MostConstraints + 1)];

        for (var index = 0; index < constraints.Length; index++)
        {
            var members = Enumerable.Range(0, random.Next(MostMembers + 1)).Select(_ => random.Next(variableCount)).ToArray();
            var count = random.Next(-1, members.Length + 2);

            constraints[index] = random.Next(4) switch
            {
                0 => BooleanCardinalityConstraint.Exactly(members, count),
                1 => BooleanCardinalityConstraint.AtMost(members, count),
                2 => BooleanCardinalityConstraint.AtLeast(members, count),
                _ => BooleanCardinalityConstraint.Between(members, count, random.Next(-1, members.Length + 2)),
            };
        }

        return constraints;
    }

    // Every assignment tried, each meeting every constraint tallied by how many it makes true.
    private sealed class BruteForce
    {
        private readonly long[] _holding;
        private readonly long[][] _holdingWithTrue;

        private BruteForce(int variableCount)
        {
            _holding = new long[variableCount + 1];
            _holdingWithTrue = [.. Enumerable.Range(0, variableCount).Select(_ => new long[variableCount + 1])];
        }

        public BigInteger Count => _holding.Sum();

        public static BruteForce Tally(int variableCount, BooleanCardinalityConstraint[] constraints)
        {
            var tally = new BruteForce(variableCount);
            var assignment = new bool[variableCount];

            for (var mask = 0; mask < 1 << variableCount; mask++)
            {
                for (var variable = 0; variable < variableCount; variable++)
                {
                    assignment[variable] = (mask >> variable & 1) == 1;
                }

                if (!Array.TrueForAll(constraints, constraint => constraint.IsSatisfiedBy(assignment)))
                {
                    continue;
                }

                var trueCount = BitOperations.PopCount((uint)mask);
                tally._holding[trueCount]++;

                for (var variable = 0; variable < variableCount; variable++)
                {
                    if (assignment[variable])
                    {
                        tally._holdingWithTrue[variable][trueCount]++;
                    }
                }
            }

            return tally;
        }

        public BigInteger Holding(int trueCount) => (uint)trueCount < (uint)_holding.Length ? _holding[trueCount] : 0;

        public BigInteger WithTrue(int variable) => _holdingWithTrue[variable].Sum();

        public BigInteger HoldingWithTrue(int trueCount, int variable) =>
            (uint)trueCount < (uint)_holding.Length ? _holdingWithTrue[variable][trueCount] : 0;
    }
}
