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
    public void Times_AgreesWithTheMatricesWrittenOut()
    {
        var (left, right) = (Thinned(MatrixSamples.Random(6, 5, 8)), Thinned(MatrixSamples.Random(5, 7, 9)));
        var product = Sparse(left).Times(Sparse(right));

        Assert.Equal((6, 7), (product.Rows, product.Columns));
        Assert.True(MatrixSamples.Distance(MatrixSamples.Product(left, right), WrittenOut(product)) <= 5 * MatrixSamples.Roundoff);
        Assert.Throws<ArgumentException>(() => Sparse(left).Times(Sparse(left)));
    }

    // The differences along the edges of a graph, and back: the vertex degrees on the diagonal and −1 for each edge.
    [Fact]
    public void Times_OfDifferencesAlongEdges_IsTheLaplacian()
    {
        (int From, int To)[] edges = [(0, 1), (1, 2), (2, 0), (2, 3)];
        var differences = SparseMatrix.Of(4, 4, edges.SelectMany((edge, row) => new[] { (row, edge.From, -1.0), (row, edge.To, 1.0) }));
        var back = SparseMatrix.Of(4, 4, edges.SelectMany((edge, column) => new[] { (edge.From, column, -1.0), (edge.To, column, 1.0) }));

        Assert.Equal(new double[,] { { 2, -1, -1, 0 }, { -1, 2, -1, 0 }, { -1, -1, 3, -1 }, { 0, 0, -1, 1 } }, WrittenOut(back.Times(differences)));
    }

    // Written out, a matrix of this size would have ten thousand million entries.
    [Fact]
    public void Times_CostsItsEntriesAndNotItsShape()
    {
        const int size = 100_000;
        var shift = SparseMatrix.Of(size, size, Enumerable.Range(0, size - 1).Select(row => (row, row + 1, 1.0)));
        var twice = shift.Times(shift);
        var image = new double[size];
        twice.Apply([.. Enumerable.Range(0, size).Select(index => (double)index)], image);

        Assert.Equal(size - 2, twice.EntryCount);
        Assert.Equal([2.0, 3.0], image[..2]);
        Assert.Equal([size - 1.0, 0.0, 0.0], image[^3..]);
    }

    [Fact]
    public void Of_RefusesAnEntryOutside()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SparseMatrix.Of(2, 2, [(2, 0, 1)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => SparseMatrix.Of(2, 2, [(0, -1, 1)]));
    }

    private static double[,] Thinned(double[,] matrix) =>
        MatrixSamples.Tabulate(matrix.GetLength(0), matrix.GetLength(1), (row, column) => (row + (2 * column)) % 3 == 0 ? matrix[row, column] : 0);

    private static SparseMatrix Sparse(double[,] matrix) =>
        SparseMatrix.Of(matrix.GetLength(0), matrix.GetLength(1),
            from row in Enumerable.Range(0, matrix.GetLength(0))
            from column in Enumerable.Range(0, matrix.GetLength(1))
            select (row, column, matrix[row, column]));

    // Column by column, as the images of the unit vectors.
    private static double[,] WrittenOut(SparseMatrix matrix)
    {
        var columns = Enumerable.Range(0, matrix.Columns).Select(column =>
        {
            var image = new double[matrix.Rows];
            matrix.Apply([.. Enumerable.Range(0, matrix.Columns).Select(index => index == column ? 1.0 : 0.0)], image);

            return image;
        }).ToArray();

        return MatrixSamples.Tabulate(matrix.Rows, matrix.Columns, (row, column) => columns[column][row]);
    }
}
