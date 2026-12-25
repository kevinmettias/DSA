using System.Numerics;
using DSAExperimentation.Relations.Constraints.Linear;
using static DSAExperimentation.Relations.Constraints.Linear.LinearTerm;
using static DSAExperimentation.Relations.Constraints.Linear.PresburgerFormula;

namespace DSAExperimentation.Tests.Relations.Constraints.Linear;

public sealed class PresburgerArithmeticTests
{
    private static readonly LinearTerm X = Variable(0);
    private static readonly LinearTerm Y = Variable(1);
    private static readonly LinearTerm Z = Variable(2);

    [Fact]
    public void Holds_StatementsOfSchoolArithmetic_AreDecided()
    {
        Assert.True(PresburgerArithmetic.Holds(ForAll(0, Exists(1, Same(X, 2 * Y) | Same(X, (2 * Y) + 1)))));
        Assert.False(PresburgerArithmetic.Holds(ForAll(0, Exists(1, Same(X, 2 * Y)))));

        // There is no greatest number and none strictly between a number and the next, but there is one between it and the one after.
        Assert.True(PresburgerArithmetic.Holds(ForAll(0, Exists(1, Less(X, Y)))));
        Assert.False(PresburgerArithmetic.Holds(Exists(0, ForAll(1, AtMost(Y, X)))));
        Assert.False(PresburgerArithmetic.Holds(Exists(0, Exists(1, Less(X, Y) & Less(Y, X + 1)))));
        Assert.True(PresburgerArithmetic.Holds(ForAll(0, Exists(1, Less(X, Y) & Less(Y, X + 2)))));

        // Of three numbers in a row one is divisible by three, and a number with remainder 2 by 3 and 3 by 4 has remainder 11 by 12.
        Assert.True(PresburgerArithmetic.Holds(ForAll(0, Divides(3, X) | Divides(3, X + 1) | Divides(3, X + 2))));
        Assert.True(PresburgerArithmetic.Holds(ForAll(0, !(Divides(3, X - 2) & Divides(4, X - 3)) | Divides(12, X - 11))));
        Assert.False(PresburgerArithmetic.Holds(ForAll(0, !(Divides(3, X - 2) & Divides(4, X - 3)) | Divides(24, X - 11))));
    }

    // Sylvester: with coins of a and b, coprime, the largest sum that cannot be paid is ab - a - b.
    [Theory]
    [InlineData(3, 5)]
    [InlineData(2, 7)]
    [InlineData(5, 7)]
    public void LargestSumThatTwoCoinsCannotPay_IsSylvesters(int first, int second)
    {
        var largest = (first * second) - first - second;
        var isPaid = Exists(1, Exists(2, AtMost(0, Y) & AtMost(0, Z) & Same(X, (first * Y) + (second * Z))));

        Assert.False(PresburgerArithmetic.Holds(isPaid, largest));
        Assert.True(PresburgerArithmetic.Holds(ForAll(0, AtMost(X, largest) | isPaid)));
        Assert.False(PresburgerArithmetic.Holds(ForAll(0, AtMost(X, largest - 1) | isPaid)));
    }

    // The bound variable of a random formula has coefficients up to 3 and is compared with sums below 40, so that every change of
    // truth but the periodic one happens within a window that can be searched.
    [Fact]
    public void Eliminate_RandomFormulas_AgreesWithSearching()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 300; round++)
        {
            var body = RandomFormula(random, 3);
            var plain = PresburgerArithmetic.Eliminate(Exists(1, body));

            for (var x = -6; x <= 6; x++)
            {
                var isFound = Enumerable.Range(-120, 241).Any(y => HoldsAt(body, x, y));

                Assert.Equal(isFound, HoldsAt(plain, x, 0));
                Assert.Equal(isFound, PresburgerArithmetic.Holds(Exists(1, body), x));
            }
        }
    }

    [Fact]
    public void Satisfiable_DecidesInequalitiesInOneVariable()
    {
        Assert.True(PresburgerArithmetic.Satisfiable([(2, 5), (-2, -3)]));
        Assert.False(PresburgerArithmetic.Satisfiable([(2, 5), (-2, -5)]));
        Assert.False(PresburgerArithmetic.Satisfiable([(1, 1), (-1, -2)]));
        Assert.False(PresburgerArithmetic.Satisfiable([(0, -1)]));
        Assert.True(PresburgerArithmetic.Satisfiable([(0, 1), (1, 1)]));
        Assert.True(PresburgerArithmetic.Satisfiable([(1, long.MinValue)]));
        Assert.False(PresburgerArithmetic.Satisfiable([(1, long.MinValue), (-1, long.MaxValue)]));
    }

    [Fact]
    public void Holds_FormulaWithAFreeVariable_AsksForItsValue() =>
        Assert.Throws<ArgumentException>(() => PresburgerArithmetic.Holds(Less(X, Y), 3));

    private static PresburgerFormula RandomFormula(Random random, int depth)
    {
        if (depth == 0)
        {
            var term = (random.Next(-3, 4) * X) + (random.Next(-3, 4) * Y) + random.Next(-20, 21);
            return random.Next(3) == 0 ? Divides(random.Next(2, 5), term) : Less(0, term);
        }

        return random.Next(4) switch
        {
            0 => !RandomFormula(random, depth - 1),
            1 => RandomFormula(random, depth - 1) | RandomFormula(random, depth - 1),
            _ => RandomFormula(random, depth - 1) & RandomFormula(random, depth - 1),
        };
    }

    private static bool HoldsAt(PresburgerFormula formula, BigInteger x, BigInteger y) => formula switch
    {
        PresburgerPositive(var term) => ValueOf(term, x, y).Sign > 0,
        PresburgerDivisible(var divisor, var term, var holds) => (ValueOf(term, x, y) % divisor).IsZero == holds,
        PresburgerNot(var body) => !HoldsAt(body, x, y),
        PresburgerBoth(var left, var right) => HoldsAt(left, x, y) && HoldsAt(right, x, y),
        PresburgerEither(var left, var right) => HoldsAt(left, x, y) || HoldsAt(right, x, y),
        _ => throw new InvalidOperationException("A quantifier is left."),
    };

    private static BigInteger ValueOf(LinearTerm term, BigInteger x, BigInteger y) => (term.CoefficientOf(0) * x) + (term.CoefficientOf(1) * y) + term.Constant;
}
