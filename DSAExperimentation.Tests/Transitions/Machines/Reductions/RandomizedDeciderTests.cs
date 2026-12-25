using System.Numerics;
using DSAExperimentation.Transitions.Machines.Reductions;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Transitions.Machines.Reductions;

public sealed class RandomizedDeciderTests
{
    // Freivalds' test whether a product of two 3×3 matrices over F₂ is right: multiply the difference, given as nine bits,
    // by a random vector. It vanishes on 2^(3 − rank) of the 8 vectors.
    private static readonly RandomizedDecider<int> IsZero = new(3, (matrix, vector) =>
        Enumerable.Range(0, 3).All(row => BitOperations.PopCount((uint)((matrix >> (3 * row)) & vector)) % 2 == 0));

    private static readonly (int Matrix, bool Answer)[] Matrices = [.. Enumerable.Range(0, 512).Select(matrix => (matrix, matrix == 0))];

    // Over F₂ there are 1, 49, 294 and 168 matrices of size 3 with rank 0, 1, 2 and 3.
    [Fact]
    public void FreivaldsTest_MissesAMatrixAccordingToItsRank()
    {
        var missed = Matrices.CountBy(matrix => IsZero.AcceptanceProbability(matrix.Matrix)).ToDictionary();

        Assert.Equal(4, missed.Count);
        Assert.Equal(1, missed[1]);
        Assert.Equal(49, missed[new Rational(1, 2)]);
        Assert.Equal(294, missed[new Rational(1, 4)]);
        Assert.Equal(168, missed[new Rational(1, 8)]);
    }

    [Fact]
    public void FreivaldsTest_ErrsOnlyOnWrongProducts()
    {
        Assert.Equal(RandomizedError.OnlyOnNo, IsZero.ErrorOn(Matrices));
        Assert.Equal(RandomizedError.OnlyOnNo | RandomizedError.AThird, IsZero.Repeated(2, needed: 2).ErrorOn(Matrices));
        Assert.Equal(RandomizedError.Unbounded, IsZero.Repeated(2, needed: 1).ErrorOn(Matrices));
    }

    [Fact]
    public void TheOppositeQuestion_ErrsOnTheOtherSide()
    {
        var isNotZero = new RandomizedDecider<int>(3, (matrix, vector) => IsZero.AcceptanceProbability(matrix) < 1
            && BitOperations.PopCount((uint)(matrix & vector)) % 2 == 1);
        (int, bool)[] firstRows = [.. Enumerable.Range(0, 8).Select(row => (row, row != 0))];

        Assert.Equal(RandomizedError.OnlyOnYes, isNotZero.ErrorOn(firstRows));
        Assert.Equal(new Rational(3, 4), isNotZero.Repeated(2, needed: 1).AcceptanceProbability(5));
    }

    // With four coins 11/16 is the least share above 2/3 and 10/16 the greatest below.
    [Theory]
    [InlineData(11, RandomizedError.AThird)]
    [InlineData(10, RandomizedError.Unbounded)]
    public void TwoThirds_AreEnough(int right, RandomizedError kept) =>
        Assert.Equal(kept, new RandomizedDecider<bool>(4, (answer, fall) => answer == (fall < right)).ErrorOn([(false, false), (true, true)]));

    // Right with probability 3/4 on either side: two of three runs are right with 27/64 + 27/64, three of five with
    // (243 + 405 + 270)/1024.
    [Fact]
    public void AMajority_IsRightMoreOften()
    {
        var noisy = new RandomizedDecider<bool>(2, (answer, fall) => answer ^ (fall == 3));
        (bool, bool)[] both = [(false, false), (true, true)];

        Assert.Equal(new Rational(3, 4), noisy.AcceptanceProbability(true));
        Assert.Equal(new Rational(54, 64), noisy.Repeated(3, needed: 2).AcceptanceProbability(true));
        Assert.Equal(new Rational(918, 1024), noisy.Repeated(5, needed: 3).AcceptanceProbability(true));
        Assert.Equal(Rational.One - new Rational(918, 1024), noisy.Repeated(5, needed: 3).AcceptanceProbability(false));
        Assert.Equal(RandomizedError.AThird, noisy.ErrorOn(both));
    }

    // A set of vectors shows every matrix other than 0 only if it spans the space, so three vectors are needed and enough.
    // The least number that writes three such vectors one after the other is 001 010 100.
    [Fact]
    public void FixedCoins_ServeEveryInputOnceTheyAreMany()
    {
        Assert.Null(IsZero.CoinsForAll(Matrices));
        Assert.Null(IsZero.Repeated(2, needed: 2).CoinsForAll(Matrices));
        Assert.Equal(0b001_010_100, IsZero.Repeated(3, needed: 3).CoinsForAll(Matrices));
    }
}
