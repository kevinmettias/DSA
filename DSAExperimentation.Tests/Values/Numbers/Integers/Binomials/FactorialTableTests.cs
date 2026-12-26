using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Values.Numbers.Integers.Binomials;

namespace DSAExperimentation.Tests.Values.Numbers.Integers.Binomials;

// The table read modulo 10^9 + 7, the prime LeetCode reports in, and modulo 7, small enough to check
// by hand.
public sealed partial class FactorialTableTests
{
    private const long Prime = BillionSeven.Value;

    public static TheoryData<int, long> ArgumentsToExpectedFactorials =>
        new() { { 0, 1 }, { 1, 1 }, { 2, 2 }, { 5, 120 }, { 10, 3_628_800 } };

    public static TheoryData<int> ArgumentsForInverseFactorial =>
        new() { 0, 1, 7, 1_000 };

    public static TheoryData<int, int, long> BinomialCasesToKnownCoefficients =>
        new() { { 5, 2, 10 }, { 10, 3, 120 }, { 4, 4, 1 }, { 0, 0, 1 }, { 20, 10, 184_756 } };

    public static TheoryData<int, int> BinomialCasesOutsideTheRange =>
        new() { { 4, 5 }, { 4, -1 }, { -1, 0 }, { 0, 1 } };

    [Theory]
    [MemberData(nameof(ArgumentsToExpectedFactorials))]
    public void Factorial_MatchesOrdinaryFactorial(int argument, long expected) =>
        Assert.Equal(expected, FactorialTable<BillionSeven>.Build(argument).Factorial(argument));

    [Theory]
    [MemberData(nameof(ArgumentsForInverseFactorial))]
    public void InverseFactorial_MultipliedByItsFactorial_IsOne(int argument)
    {
        var table = FactorialTable<BillionSeven>.Build(argument);

        Assert.Equal(1, table.Factorial(argument) * table.InverseFactorial(argument) % Prime);
    }

    [Fact]
    public void InverseFactorial_EveryEntryBelowMaxN_InvertsItsFactorial()
    {
        var table = FactorialTable<BillionSeven>.Build(50);

        for (var n = 0; n <= 50; n++)
        {
            Assert.Equal(1, table.Factorial(n) * table.InverseFactorial(n) % Prime);
        }
    }

    // The table's reason for existing: one modular inverse at build time makes every
    // later division a multiplication.
    [Theory]
    [MemberData(nameof(BinomialCasesToKnownCoefficients))]
    public void Choose_MatchesKnownBinomialCoefficients(int totalCount, int chosenCount, long expected) =>
        Assert.Equal(expected, FactorialTable<BillionSeven>.Build(totalCount).Choose(totalCount, chosenCount));

    [Theory]
    [MemberData(nameof(BinomialCasesOutsideTheRange))]
    public void Choose_OutsideTheBinomialRange_IsZero(int totalCount, int chosenCount) =>
        Assert.Equal(0, FactorialTable<BillionSeven>.Build(4).Choose(totalCount, chosenCount));

    [Fact]
    public void Choose_IsTheFactorialOverTheTwoInverseFactorials()
    {
        var table = FactorialTable<BillionSeven>.Build(12);

        for (var n = 0; n <= 12; n++)
        {
            for (var r = 0; r <= n; r++)
            {
                var byDefinition = table.Factorial(n) * table.InverseFactorial(r) % Prime
                    * table.InverseFactorial(n - r) % Prime;

                Assert.Equal(byDefinition, table.Choose(n, r));
            }
        }
    }

    [Fact]
    public void Choose_EveryRowSummed_IsAPowerOfTwo()
    {
        var table = FactorialTable<BillionSeven>.Build(16);
        var rowSum = 0L;

        for (var r = 0; r <= 16; r++)
        {
            rowSum = (rowSum + table.Choose(16, r)) % Prime;
        }

        Assert.Equal(65_536, rowSum);
    }

    [Fact]
    public void Build_ZeroMaxN_YieldsATableOfTheSingleEmptyChoice()
    {
        var table = FactorialTable<BillionSeven>.Build(0);

        Assert.Equal(1, table.Factorial(0));
        Assert.Equal(1, table.InverseFactorial(0));
        Assert.Equal(1, table.Choose(0, 0));
    }

    // 5! is 120, which is 1 modulo 7, so its inverse is 1 too; 6! is 720, which is 6, its own inverse.
    [Fact]
    public void Build_ReducesModuloItsWitnessesPrime()
    {
        var table = FactorialTable<Seven>.Build(6);

        Assert.Equal(1, table.Factorial(5));
        Assert.Equal(6, table.Factorial(6));
        Assert.Equal(6, table.InverseFactorial(6));
    }

    private readonly struct BillionSeven : IPrimeModulus
    {
        public const long Value = 1_000_000_007;

        static long IModulus.Value => Value;
    }

    private readonly struct Seven : IPrimeModulus
    {
        public static long Value => 7;
    }

    // Past the prime a factorial is 0 and has no inverse, but the binomial coefficient still has a residue.
    [Fact]
    public void Choose_PastThePrime_MatchesPascalsTriangle()
    {
        const int Rows = 120;
        var table = FactorialTable<ModuloSeven>.Build(Rows - 1);
        var row = new long[] { 1 };

        for (var total = 0; total < Rows; total++)
        {
            for (var chosen = 0; chosen <= total; chosen++)
            {
                Assert.Equal(row[chosen], table.Choose(total, chosen));
            }

            row = [1, .. Enumerable.Range(1, total).Select(index => (row[index - 1] + row[index]) % 7), 1];
        }

        Assert.Equal(720 % 7, table.Factorial(6));
        Assert.Equal(0, table.Factorial(7));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.InverseFactorial(7));
    }

    // Seven letters, three of one kind and two each of two others: 7!/(3! * 2! * 2!) = 210 words.
    [Fact]
    public void Multinomial_OfKnownLengths_CountsTheInterleavings()
    {
        var table = FactorialTable<BillionSeven>.Build(7);

        Assert.Equal(210, table.Multinomial([3, 2, 2]));
        Assert.Equal(210, table.Multinomial([2, 0, 3, 2]));
        Assert.Equal(1, table.Multinomial([7]));
        Assert.Equal(1, table.Multinomial([]));
    }

    // It is the product of the choices made one sequence after another, also where the total passes the prime: every length
    // is below it then, and the count is a multiple of it.
    [Fact]
    public void Multinomial_IsAProductOfChoices_AlsoPastThePrime()
    {
        var table = FactorialTable<ModuloSeven>.Build(18);

        for (var first = 0; first < 7; first++)
        {
            for (var second = 0; second < 7; second++)
            {
                for (var third = 0; third < 7; third++)
                {
                    var byChoices = table.Choose(first + second, second) * table.Choose(first + second + third, third) % 7;
                    Assert.Equal(byChoices, table.Multinomial([first, second, third]));
                }
            }
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => table.Multinomial([7]));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.Multinomial([3, -1]));
    }

    private readonly struct ModuloSeven : IPrimeModulus
    {
        public static long Value => 7;
    }
}
