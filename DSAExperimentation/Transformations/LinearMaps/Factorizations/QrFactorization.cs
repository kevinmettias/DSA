using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Transformations.LinearMaps.Factorizations;

// Householder's reflections (1958). Each one turns a column into a multiple of an axis and leaves the axes
// already done alone; being orthogonal, they change no length, so rounding is not made worse on the way. To
// fit more equations than unknowns by least squares is then to solve the triangular part, and what is left
// over in the other coordinates is the misfit. The normal equations get there with half the work and lose
// twice the digits.
/// <summary>A matrix with at least as many rows as columns, as orthonormal columns times an upper triangular matrix.</summary>
public sealed class QrFactorization
{
    // The columns hold the mirrors' normals from the diagonal down, and above it the triangular factor.
    private readonly double[,] _work;
    private readonly double[] _diagonal;

    /// <summary>The number of rows, equations when fitting.</summary>
    public int Rows => _work.GetLength(0);

    /// <summary>The number of columns, unknowns when fitting.</summary>
    public int Columns => _work.GetLength(1);

    /// <summary>Whether, up to rounding, no column is a combination of the others.</summary>
    public bool HasIndependentColumns
    {
        get
        {
            var negligible = Rows * Binary64.MachineEpsilon * _diagonal.Select(Math.Abs).DefaultIfEmpty(0).Max();

            return _diagonal.All(entry => Math.Abs(entry) > negligible);
        }
    }

    private QrFactorization(double[,] work, double[] diagonal) => (_work, _diagonal) = (work, diagonal);

    /// <summary>Factors a matrix.</summary>
    /// <param name="matrix">The matrix, which is left as it is.</param>
    /// <returns>The factors.</returns>
    /// <exception cref="ArgumentException">There are fewer rows than columns.</exception>
    public static QrFactorization Of(double[,] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        if (matrix.GetLength(0) < matrix.GetLength(1))
        {
            throw new ArgumentException("There must be at least as many rows as columns.", nameof(matrix));
        }

        var work = (double[,])matrix.Clone();
        var factorization = new QrFactorization(work, new double[matrix.GetLength(1)]);

        for (var column = 0; column < factorization.Columns; column++)
        {
            factorization.Reflect(column);
        }

        return factorization;
    }

    /// <summary>Finds the unknowns whose equations are missed by the least sum of squares.</summary>
    /// <param name="right">The right-hand sides, one a row.</param>
    /// <param name="misfit">The length of what is left: 0, but for rounding, when every equation is met.</param>
    /// <returns>The unknowns, one a column.</returns>
    /// <exception cref="InvalidOperationException">The columns depend on one another, so no one answer is best.</exception>
    public double[] SolveLeastSquares(ReadOnlySpan<double> right, out double misfit)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(right.Length, Rows, nameof(right));

        if (!HasIndependentColumns)
        {
            throw new InvalidOperationException("The columns are dependent; singular values give the shortest of the best answers.");
        }

        var turned = right.ToArray();

        for (var column = 0; column < Columns; column++)
        {
            Mirror(turned, column);
        }

        misfit = Vectors.Length(turned.AsSpan(Columns));

        var solution = turned[..Columns];
        TriangularSystem<double, RoundedArithmetic<double>>.SolveUpper(
            new ArrayWeights<double>(_work), new DiagonalBeside(_diagonal), solution);

        return solution;
    }

    /// <summary>Writes out the triangular factor.</summary>
    /// <returns>R, as many rows as columns.</returns>
    public double[,] Upper()
    {
        var upper = new double[Columns, Columns];

        for (var row = 0; row < Columns; row++)
        {
            upper[row, row] = _diagonal[row];

            for (var column = row + 1; column < Columns; column++)
            {
                upper[row, column] = _work[row, column];
            }
        }

        return upper;
    }

    /// <summary>Writes out the orthonormal columns.</summary>
    /// <returns>Q, the shape of the matrix.</returns>
    public double[,] Orthonormal()
    {
        var orthonormal = new double[Rows, Columns];

        for (var column = 0; column < Columns; column++)
        {
            var axis = new double[Rows];
            axis[column] = 1;

            for (var mirror = Columns - 1; mirror >= 0; mirror--)
            {
                Mirror(axis, mirror);
            }

            for (var row = 0; row < Rows; row++)
            {
                orthonormal[row, column] = axis[row];
            }
        }

        return orthonormal;
    }

    // Away from the axis on the side the column is on, so that nothing cancels.
    private void Reflect(int column)
    {
        var entries = Vectors.ColumnOf(_work, column).AsSpan(column);
        var length = Vectors.Length(entries);
        _diagonal[column] = entries[0] > 0 ? -length : length;
        entries[0] -= _diagonal[column];
        var normalLength = Vectors.Length(entries);

        for (var row = column; row < Rows; row++)
        {
            _work[row, column] = normalLength > 0 ? entries[row - column] / normalLength : 0;
        }

        for (var later = column + 1; later < Columns; later++)
        {
            var target = Vectors.ColumnOf(_work, later);
            Mirror(target, column);

            for (var row = column; row < Rows; row++)
            {
                _work[row, later] = target[row];
            }
        }
    }

    private void Mirror(double[] vector, int column)
    {
        var along = 0.0;

        for (var row = column; row < Rows; row++)
        {
            along += _work[row, column] * vector[row];
        }

        for (var row = column; row < Rows; row++)
        {
            vector[row] -= 2 * along * _work[row, column];
        }
    }

    // The mirrors' normals reach up to the diagonal, so the triangle's own entries on it are kept beside the table.
    private readonly struct DiagonalBeside(double[] entries) : IDiagonal<double>
    {
        public double Undo(double value, int row) => value / entries[row];
    }
}
