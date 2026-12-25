using System.Numerics;
using DSAExperimentation.Values.Numbers.Integers.Binomials;

namespace DSAExperimentation.Tests.Values.Numbers.Integers.Binomials;

// Row 4 is 1 4 6 4 1; every row through 66 agrees with PascalTriangle's longs, which build by
// addition rather than by multiplying and dividing; past them, row 200 sums to 2^200, and C(100, 50)
// is 100,891,344,545,564,193,334,812,497,256, which Python's math.comb also gives.
public sealed partial class BinomialRowTests
{
    private const int RowsALongHolds = 66;
    private const int FarRow = 200;

    [Fact]
    public void Exact_Four_IsOneFourSixFourOne() =>
        Assert.Equal([1, 4, 6, 4, 1], BinomialRow.Exact(4));

    [Fact]
    public void Exact_Zero_IsOne() =>
        Assert.Equal([BigInteger.One], BinomialRow.Exact(0));

    [Fact]
    public void Exact_EveryRowALongHolds_AgreesWithPascalsTriangle()
    {
        var triangle = PascalTriangle.Exact(RowsALongHolds);

        for (var row = 0; row <= RowsALongHolds; row++)
        {
            Assert.Equal(triangle.Row(row).ToArray().Select(coefficient => new BigInteger(coefficient)), BinomialRow.Exact(row));
        }
    }

    [Fact]
    public void Exact_RowTwoHundred_SumsToTwoToTheTwoHundred() =>
        Assert.Equal(BigInteger.Pow(2, FarRow), BinomialRow.Exact(FarRow).Aggregate(BigInteger.Add));

    [Fact]
    public void Exact_OneHundredChooseFifty_IsTheKnownValue() =>
        Assert.Equal(BigInteger.Parse("100891344545564193334812497256"), BinomialRow.Exact(100)[50]);

    [Fact]
    public void Exact_ANegativeRow_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BinomialRow.Exact(-1));
}
