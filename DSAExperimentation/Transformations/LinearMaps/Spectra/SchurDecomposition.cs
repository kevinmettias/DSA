using System.Numerics;
using DSAExperimentation.Domain.Computing.FloatingPoint;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Transformations.LinearMaps.Spectra;

// Every square matrix is upper triangular in some orthonormal basis (Schur, 1909), and the eigenvalues are
// then its diagonal. The QR iteration (Francis and Kublanovskaya, 1961) finds the basis by turns alone, so
// the triangle belongs exactly to a matrix that differs from the given one by a few units in the last place
// of its largest entry. An eigenvalue repeated k times can still move by the k-th root of that much: it is a
// property of the matrix and no method avoids it.
//
// The matrix is first brought to a form with one row of entries below the diagonal, which the iteration
// keeps. Each round then shifts by the eigenvalue of the last two rows nearest the corner, which soon leaves
// the last eigenvalue alone at the end. Complex numbers are used throughout, since a real matrix may turn.
/// <summary>A square matrix written as an upper triangular one in an orthonormal basis, and so its eigenvalues.</summary>
public sealed class SchurDecomposition
{
    private const int MostRounds = 60;
    private const int RoundsBeforeAnotherShift = 10;

    private readonly Complex[,] _triangle;
    private readonly Complex[,] _basis;

    private int Size => _triangle.GetLength(0);

    /// <summary>The eigenvalues, each as often as it occurs, in no particular order.</summary>
    public IReadOnlyList<Complex> Eigenvalues { get; }

    private SchurDecomposition(Complex[,] triangle, Complex[,] basis)
    {
        (_triangle, _basis) = (triangle, basis);
        Eigenvalues = [.. Enumerable.Range(0, Size).Select(index => triangle[index, index])];
    }

    /// <summary>Decomposes a real matrix.</summary>
    /// <param name="matrix">The square matrix, which is left as it is.</param>
    /// <returns>Its triangular form.</returns>
    public static SchurDecomposition Of(double[,] matrix)
    {
        var size = Vectors.SideOf(matrix);
        var complex = new Complex[size, size];

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                complex[row, column] = matrix[row, column];
            }
        }

        return Of(complex);
    }

    /// <summary>Decomposes a complex matrix.</summary>
    /// <param name="matrix">The square matrix, which is left as it is.</param>
    /// <returns>Its triangular form.</returns>
    /// <exception cref="ArgumentException">The matrix is not square and finite.</exception>
    public static SchurDecomposition Of(Complex[,] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var size = matrix.GetLength(0);

        if (matrix.GetLength(1) != size || matrix.Cast<Complex>().Any(entry => !Complex.IsFinite(entry)))
        {
            throw new ArgumentException("The matrix must be square and finite.", nameof(matrix));
        }

        var work = (Complex[,])matrix.Clone();
        var basis = new Complex[size, size];

        for (var index = 0; index < size; index++)
        {
            basis[index, index] = 1;
        }

        for (var column = 0; column < size - 2; column++)
        {
            ClearBelow(work, basis, column);
        }

        var largest = size == 0 ? 0 : LargestOf(work);

        for (var last = size - 1; last > 0; last--)
        {
            Isolate(work, basis, last, largest);
        }

        return new(work, basis);
    }

    /// <summary>Finds a vector the matrix only multiplies by an eigenvalue.</summary>
    /// <param name="index">Which eigenvalue, in the order of <see cref="Eigenvalues"/>.</param>
    /// <returns>A vector of length 1. Equal eigenvalues may have only one between them, and it is then given for each.</returns>
    public Complex[] Eigenvector(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Size);
        var smallest = Binary64.MachineEpsilon * Math.Max(LargestOf(_triangle), double.Epsilon / Binary64.MachineEpsilon);

        // The triangle less the eigenvalue takes the vector to 0. Its own coordinate there is free, so it is 1, and the ones
        // before it solve the equations above.
        Complex[] inBasis = [.. Enumerable.Range(0, index + 1).Select(row => row < index ? -_triangle[row, index] : 1)];
        TriangularSystem<Complex, RoundedArithmetic<Complex>>.SolveUpper(
            new ArrayWeights<Complex>(_triangle), new Gaps(Eigenvalues, Eigenvalues[index], smallest), inBasis.AsSpan(0, index));
        Complex[] vector = [.. Enumerable.Range(0, Size).Select(row => Enumerable.Range(0, index + 1).Aggregate(Complex.Zero, (sum, column) => sum + (_basis[row, column] * inBasis[column])))];
        var largest = vector.Max(entry => entry.Magnitude);
        var length = largest * Math.Sqrt(vector.Sum(entry => Square(entry / largest)));

        return [.. vector.Select(entry => entry / length)];
    }

    private static double Square(Complex value) => (value.Real * value.Real) + (value.Imaginary * value.Imaginary);

    private static double LargestOf(Complex[,] matrix) => matrix.Cast<Complex>().Max(entry => entry.Magnitude);

    // A mirror that leaves one entry below the diagonal of a column, and the same mirror on the other side.
    private static void ClearBelow(Complex[,] work, Complex[,] basis, int column)
    {
        var size = work.GetLength(0);
        var normal = new Complex[size];

        for (var row = column + 1; row < size; row++)
        {
            normal[row] = work[row, column];
        }

        var length = Math.Sqrt(normal.Sum(Square));

        if (length == 0)
        {
            return;
        }

        var first = normal[column + 1];
        normal[column + 1] += first == 0 ? length : first / first.Magnitude * length;
        var normalLength = Math.Sqrt(normal.Sum(Square));

        for (var row = column + 1; row < size; row++)
        {
            normal[row] /= normalLength;
        }

        MirrorRows(work, normal);
        MirrorColumns(work, normal);
        MirrorColumns(basis, normal);

        for (var row = column + 2; row < size; row++)
        {
            work[row, column] = 0;
        }
    }

    private static void MirrorRows(Complex[,] matrix, Complex[] normal)
    {
        for (var column = 0; column < normal.Length; column++)
        {
            var along = Complex.Zero;

            for (var row = 0; row < normal.Length; row++)
            {
                along += Complex.Conjugate(normal[row]) * matrix[row, column];
            }

            for (var row = 0; row < normal.Length; row++)
            {
                matrix[row, column] -= 2 * along * normal[row];
            }
        }
    }

    private static void MirrorColumns(Complex[,] matrix, Complex[] normal)
    {
        for (var row = 0; row < normal.Length; row++)
        {
            var along = Complex.Zero;

            for (var column = 0; column < normal.Length; column++)
            {
                along += matrix[row, column] * normal[column];
            }

            for (var column = 0; column < normal.Length; column++)
            {
                matrix[row, column] -= 2 * along * Complex.Conjugate(normal[column]);
            }
        }
    }

    // Rounds until nothing is left between the last row and the one above it. At first an entry is negligible only beside the diagonal
    // entries next to it, which keeps small eigenvalues exact. An eigenvalue 0 repeated many times is left as entries far smaller than
    // the rounding of the large ones around them, and these can keep the entry below them from ever getting that small. After some rounds
    // it is therefore enough that the entry is negligible beside the whole matrix, which costs no more than the rounding does.
    private static void Isolate(Complex[,] work, Complex[,] basis, int last, double largest)
    {
        for (var round = 1; round <= MostRounds; round++)
        {
            var first = StartOfBlock(work, last, round <= RoundsBeforeAnotherShift ? 0 : largest, largest);

            if (first == last)
            {
                return;
            }

            Turn(work, basis, new(first, last), ShiftFor(work, last, round));
        }

        throw new InvalidOperationException("The QR iteration did not converge.");
    }

    // Up from the last row to where the matrix falls apart, an entry below the diagonal being negligible.
    private static int StartOfBlock(Complex[,] work, int last, double least, double largest)
    {
        for (var row = last; row > 0; row--)
        {
            var beside = work[row - 1, row - 1].Magnitude + work[row, row].Magnitude;
            beside = beside == 0 ? largest : Math.Max(beside, least);

            if (work[row, row - 1].Magnitude <= Binary64.MachineEpsilon * beside)
            {
                work[row, row - 1] = 0;
                return row;
            }
        }

        return 0;
    }

    // Wilkinson's shift, and now and then another, since a matrix that only turns can stand still under it.
    private static Complex ShiftFor(Complex[,] work, int last, int round)
    {
        if (round % RoundsBeforeAnotherShift == 0)
        {
            return work[last, last] + work[last, last - 1].Magnitude;
        }

        var half = (work[last - 1, last - 1] - work[last, last]) / 2;
        var product = work[last - 1, last] * work[last, last - 1];
        var root = Complex.Sqrt((half * half) + product);
        var larger = (half + root).Magnitude >= (half - root).Magnitude ? half + root : half - root;

        return larger == 0 ? work[last, last] : work[last, last] - (product / larger);
    }

    private static void Turn(Complex[,] work, Complex[,] basis, Block block, Complex shift)
    {
        var turns = new (double Cosine, Complex Sine)[block.Last - block.First];
        AddToDiagonal(work, block, -shift);

        for (var row = block.First; row < block.Last; row++)
        {
            var (upper, lower) = (work[row, row], work[row + 1, row]);
            var length = double.Hypot(upper.Magnitude, lower.Magnitude);
            var phase = upper == 0 ? Complex.One : upper / upper.Magnitude;
            var (cosine, sine) = length == 0 ? (1.0, Complex.Zero) : (upper.Magnitude / length, phase * Complex.Conjugate(lower) / length);
            turns[row - block.First] = (cosine, sine);

            for (var column = row; column < work.GetLength(1); column++)
            {
                (upper, lower) = (work[row, column], work[row + 1, column]);
                work[row, column] = (cosine * upper) + (sine * lower);
                work[row + 1, column] = (cosine * lower) - (Complex.Conjugate(sine) * upper);
            }
        }

        for (var column = block.First; column < block.Last; column++)
        {
            TurnColumns(work, column, Math.Min(column + 2, block.Last), turns[column - block.First]);
            TurnColumns(basis, column, basis.GetLength(0) - 1, turns[column - block.First]);
        }

        AddToDiagonal(work, block, shift);
    }

    private static void TurnColumns(Complex[,] matrix, int column, int lastRow, (double Cosine, Complex Sine) turn)
    {
        for (var row = 0; row <= lastRow; row++)
        {
            var (left, right) = (matrix[row, column], matrix[row, column + 1]);
            matrix[row, column] = (turn.Cosine * left) + (Complex.Conjugate(turn.Sine) * right);
            matrix[row, column + 1] = (turn.Cosine * right) - (turn.Sine * left);
        }
    }

    private static void AddToDiagonal(Complex[,] work, Block block, Complex value)
    {
        for (var index = block.First; index <= block.Last; index++)
        {
            work[index, index] += value;
        }
    }

    private readonly record struct Block(int First, int Last);

    // How far the eigenvalues lie from a chosen one. Where one is as good as equal to it, the smallest gap that can be told
    // from rounding is taken instead.
    private readonly struct Gaps(IReadOnlyList<Complex> eigenvalues, Complex chosen, double smallest) : IDiagonal<Complex>
    {
        public Complex Undo(Complex value, int row)
        {
            var gap = eigenvalues[row] - chosen;

            return value / (gap.Magnitude > smallest ? gap : -smallest);
        }
    }
}
