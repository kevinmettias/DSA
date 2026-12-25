using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

public sealed class PivotRuleTests
{
    [Fact]
    public void FirstPivot_SkipsZerosAndTheRowsThatAreDoneWith()
    {
        double[][] rows = [[7.0], [0.0], [1.0], [9.0]];

        Assert.Equal(2, default(FirstPivot<double, RoundedArithmetic<double>>).RowIn(rows, 1, 0));
        Assert.Null(default(FirstPivot<double, RoundedArithmetic<double>>).RowIn(rows[..2], 1, 0));
    }

    [Fact]
    public void LargestPivot_ComparesSizesWithoutTheirSign()
    {
        double[][] rows = [[99.0], [3.0], [-5.0], [4.0]];

        Assert.Equal(2, default(LargestPivot<double>).RowIn(rows, 1, 0));
        Assert.Null(default(LargestPivot<double>).RowIn([[0.0], [-0.0]], 0, 0));
    }

    // Passed over, a NaN would leave a determinant or a solution that looks like a number.
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void LargestPivot_MeetsANaN_ChoosesIt(int place)
    {
        double[][] rows = [[1.0], [0.0], [2.0]];
        rows[place][0] = double.NaN;

        Assert.Equal(place, default(LargestPivot<double>).RowIn(rows, 0, 0));
    }

    [Fact]
    public void LargestRemainingPivot_BringsTheColumnOfTheLargestEntryToTheFront()
    {
        double[][] rows = [[50.0, 60.0, 70.0], [40.0, 1.0, 2.0], [30.0, 3.0, -8.0]];

        Assert.Equal(2, new LargestRemainingPivot<double>(0.0).RowIn(rows, 1, 1));
        Assert.Equal([[50.0, 70.0, 60.0], [40.0, 2.0, 1.0], [30.0, -8.0, 3.0]], rows);
    }

    [Fact]
    public void LargestRemainingPivot_OnlyNoiseIsLeft_FindsNoneAndLeavesTheColumns()
    {
        double[][] rows = [[1e-17, -2e-17], [0.0, 1e-17]];

        Assert.Null(new LargestRemainingPivot<double>(2e-17).RowIn(rows, 0, 0));
        Assert.Equal([1e-17, -2e-17], rows[0]);
    }
}
