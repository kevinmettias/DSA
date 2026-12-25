using DSAExperimentation.Transformations.LinearMaps;

namespace DSAExperimentation.Tests.Transformations.LinearMaps;

public sealed class DenseMapTests
{
    [Fact]
    public void Apply_MultipliesRowsByTheVector()
    {
        var map = new DenseMap(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });
        var image = new double[2];
        map.Apply([1, 0, -1], image);

        Assert.Equal([-2.0, -2.0], image);
        Assert.Equal((2, 3), (map.Rows, map.Columns));
    }

    // A map of two rows about three columns answers in two numbers about three, and a workspace of any
    // other length is the caller's mistake: a map that filled as much as it was given would answer a
    // different question without saying so.
    [Fact]
    public void AWorkspaceOfTheWrongLength_IsRefused()
    {
        var map = new DenseMap(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });

        Assert.Throws<ArgumentException>(() => map.Apply([1, 0, -1], new double[1]));
        Assert.Throws<ArgumentException>(() => map.Apply([1, 0, -1], new double[3]));
        Assert.Throws<ArgumentException>(() => map.Apply([1, 0], new double[2]));
    }
}
