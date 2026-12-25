using DSAExperimentation.Transformations.LinearMaps;

namespace DSAExperimentation.Tests.Transformations.LinearMaps;

public sealed class SparseMatrixTests
{
    // The same rule as every other map: as many entries in as there are columns, as many out as rows.
    [Fact]
    public void AWorkspaceOfTheWrongLength_IsRefused()
    {
        var sparse = SparseMatrix.Of(2, 3, [(0, 1, 2.0), (1, 2, 3.0)]);

        Assert.Throws<ArgumentException>(() => sparse.Apply([1, 1, 1], new double[1]));
        Assert.Throws<ArgumentException>(() => sparse.Apply([1, 1, 1], new double[3]));
        Assert.Throws<ArgumentException>(() => sparse.Apply([1, 1], new double[2]));
    }

    [Fact]
    public void Apply_AgreesWithTheMatrixWrittenOut()
    {
        var matrix = MatrixSamples.Random(7, 5, 4);
        var entries = new List<(int, int, double)>();

        for (var row = 6; row >= 0; row--)
        {
            for (var column = 4; column >= 0; column--)
            {
                matrix[row, column] = (row + column) % 3 == 0 ? matrix[row, column] : 0;
                entries.Add((row, column, matrix[row, column]));
            }
        }

        var sparse = SparseMatrix.Of(7, 5, entries);
        double[] vector = [1, -2, 3, 0.5, 4];
        var (sparseImage, denseImage) = (new double[7], new double[7]);
        sparse.Apply(vector, sparseImage);
        new DenseMap(matrix).Apply(vector, denseImage);

        Assert.True(MatrixSamples.Distance(denseImage, sparseImage) < 1e-14);
        Assert.Equal(matrix.Cast<double>().Count(entry => entry != 0), sparse.EntryCount);
        Assert.Equal(Enumerable.Range(0, 5).Select(index => matrix[index, index]), sparse.Diagonal());
    }

    [Fact]
    public void Of_AddsUpEntriesAtOnePlace()
    {
        var sparse = SparseMatrix.Of(2, 2, [(1, 0, 2), (0, 1, 5), (1, 0, 3), (0, 0, 1), (0, 0, -1)]);
        var image = new double[2];
        sparse.Apply([1, 10], image);

        Assert.Equal([50.0, 5.0], image);
        Assert.Equal(2, sparse.EntryCount);
        Assert.Equal([0.0, 0.0], sparse.Diagonal());
    }

    [Fact]
    public void Of_RefusesAnEntryOutside()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SparseMatrix.Of(2, 2, [(2, 0, 1)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => SparseMatrix.Of(2, 2, [(0, -1, 1)]));
    }
}
