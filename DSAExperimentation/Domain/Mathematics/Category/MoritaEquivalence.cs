using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Domain.Mathematics.Category;

// Two rings are Morita equivalent when their categories of modules are. The field k = F_p and its matrix ring
// M = M_2(k) are, through the space V = k^2 of columns, on which M acts on the left and k on the right: the
// functor V ⊗ - sends the k-space k^a to the M-module of a columns side by side. An M-module of dimension n is
// given here by the four n by n matrices its matrix units act by, which is all a module over M is. The functor
// is an equivalence because it is full and faithful - the M-linear maps from a columns to b columns are exactly
// the a·b-dimensional space of 1 ⊗ F, found by solving X ρ(E) = σ(E) X for X - and because every M-module comes
// from one: the elements E11 fixes form the k-space to start from, and E11, E21 carry it onto the two halves.
/// <summary>Morita equivalence of a prime field with its two by two matrices, computed on finite modules.</summary>
public static class MoritaEquivalence
{
    private const int Size = 2;

    /// <summary>Multiplies two matrices over the prime field.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="left">The left matrix.</param>
    /// <param name="right">The right matrix.</param>
    /// <returns>The resulting matrix.</returns>
    public static long[][] MultiplyMatrix<TModulus>(long[][] left, long[][] right)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Length == 0 || right.Length == 0 || left[0].Length != right.Length)
        {
            throw new ArgumentException("Matrix dimensions are not composable.");
        }

        var columns = right[0].Length;
        var result = new long[left.Length][];

        for (var row = 0; row < left.Length; row++)
        {
            result[row] = new long[columns];

            for (var column = 0; column < columns; column++)
            {
                var sum = PrimeField<TModulus>.Identity;

                for (var inner = 0; inner < right.Length; inner++)
                {
                    sum = PrimeField<TModulus>.Combine(
                        sum,
                        PrimeField<TModulus>.Multiply(left[row][inner], right[inner][column]));
                }

                result[row][column] = sum;
            }
        }

        return result;
    }

    /// <summary>Builds the identity matrix of a given size.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="size">The matrix size.</param>
    /// <returns>The identity matrix.</returns>
    public static long[][] IdentityMatrix<TModulus>(int size)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        return Matrix(size, size, (row, column) => row == column ? PrimeField<TModulus>.One : PrimeField<TModulus>.Identity);
    }

    /// <summary>Builds the matrix unit E_row,col.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="size">The matrix size.</param>
    /// <param name="row">The row index.</param>
    /// <param name="column">The column index.</param>
    /// <returns>The elementary matrix.</returns>
    public static long[][] MatrixUnit<TModulus>(int size, int row, int column)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfNegative(column);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, size);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column, size);
        return Matrix(
            size,
            size,
            (currentRow, currentColumn) => currentRow == row && currentColumn == column ? PrimeField<TModulus>.One : PrimeField<TModulus>.Identity);
    }

    /// <summary>The functor on objects: V ⊗ k^copies, as the matrices that E11, E12, E21 and E22 act by.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="copies">The dimension of the k-space.</param>
    /// <returns>The four actions, in that order, each of twice the dimension.</returns>
    public static long[][][] TensorModule<TModulus>(int copies)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentOutOfRangeException.ThrowIfNegative(copies);
        return
        [
            .. Enumerable.Range(0, Size * Size)
                .Select(unit => TensorMap(MatrixUnit<TModulus>(Size, unit / Size, unit % Size), IdentityMatrix<TModulus>(copies))),
        ];
    }

    /// <summary>The functor on maps: 1 ⊗ F, the same map on each coordinate of the column.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="map">F, a matrix over the field.</param>
    /// <returns>The matrix of 1 ⊗ F.</returns>
    public static long[][] TensorMap<TModulus>(long[][] map)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentNullException.ThrowIfNull(map);
        return TensorMap(IdentityMatrix<TModulus>(Size), map);
    }

    /// <summary>Whether four matrices are an action of M_2(k): E_ij E_kl is E_il when j = k and 0 otherwise, and E11 + E22 is 1.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="action">The matrices that E11, E12, E21 and E22 act by.</param>
    /// <returns>True when they make the space a module.</returns>
    public static bool IsModule<TModulus>(long[][][] action)
        where TModulus : struct, IPrimeModulus
    {
        var dimension = Dimension(action);

        if (dimension == 0)
        {
            return true;
        }

        for (var left = 0; left < action.Length; left++)
        {
            for (var right = 0; right < action.Length; right++)
            {
                var product = MultiplyMatrix<TModulus>(action[left], action[right]);
                var expected = left % Size == right / Size
                    ? action[(left / Size * Size) + (right % Size)]
                    : Matrix(dimension, dimension, (_, _) => PrimeField<TModulus>.Identity);

                if (!AreEqual<TModulus>(product, expected))
                {
                    return false;
                }
            }
        }

        var sum = Matrix(dimension, dimension, (row, column) => PrimeField<TModulus>.Combine(action[0][row][column], action[^1][row][column]));

        return AreEqual<TModulus>(sum, IdentityMatrix<TModulus>(dimension));
    }

    /// <summary>The functor back: the dimension of the k-space that E11 fixes, which is Hom from V into the module.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="action">A module, as the matrices that E11, E12, E21 and E22 act by.</param>
    /// <returns>How many copies of V the module holds.</returns>
    public static int CornerDimension<TModulus>(long[][][] action)
        where TModulus : struct, IPrimeModulus =>
        Dimension(action) == 0 ? 0 : ModularLinearSystem<TModulus>.Rank(action[0]);

    /// <summary>Whether V tensored with what E11 fixes maps isomorphically onto the module, by sending e_i ⊗ m to E_i1 m.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="action">A module, as the matrices that E11, E12, E21 and E22 act by.</param>
    /// <returns>True when the module is, up to isomorphism, one the functor makes.</returns>
    public static bool ComesFromAFieldSpace<TModulus>(long[][][] action)
        where TModulus : struct, IPrimeModulus
    {
        var dimension = Dimension(action);

        if (dimension == 0)
        {
            return true;
        }

        var carried = MultiplyMatrix<TModulus>(action[Size], action[0]);
        var images = Matrix(dimension, Size * dimension, (row, column) => column < dimension ? action[0][row][column] : carried[row][column - dimension]);

        return Size * CornerDimension<TModulus>(action) == dimension && ModularLinearSystem<TModulus>.Rank(images) == dimension;
    }

    /// <summary>The dimension of the space of M-linear maps between two modules.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="source">The source module, as the matrices that E11, E12, E21 and E22 act by.</param>
    /// <param name="target">The target module, likewise.</param>
    /// <returns>The dimension over the field of the solutions X of X ρ(E) = σ(E) X for the four units E.</returns>
    public static int HomDimension<TModulus>(long[][][] source, long[][][] target)
        where TModulus : struct, IPrimeModulus
    {
        var columns = Dimension(source);
        var rows = Dimension(target);

        if (rows == 0 || columns == 0)
        {
            return 0;
        }

        var equations = new List<long[]>();

        for (var unit = 0; unit < source.Length; unit++)
        {
            for (var row = 0; row < rows; row++)
            {
                for (var column = 0; column < columns; column++)
                {
                    var equation = new long[rows * columns];

                    for (var inner = 0; inner < columns; inner++)
                    {
                        equation[(row * columns) + inner] += source[unit][inner][column];
                    }

                    for (var inner = 0; inner < rows; inner++)
                    {
                        equation[(inner * columns) + column] -= target[unit][row][inner];
                    }

                    equations.Add(equation);
                }
            }
        }

        return (rows * columns) - ModularLinearSystem<TModulus>.Rank([.. equations]);
    }

    /// <summary>Checks that the functor is an equivalence on the modules of a few copies of V.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="maxCopies">The largest number of copies to check.</param>
    /// <returns>True when each is a module the functor back recovers, and the maps 1 ⊗ F are all the linear maps between any two.</returns>
    public static bool EquivalentModuleCategoriesOnSmallExample<TModulus>(int maxCopies = 2)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxCopies);
        var modules = Enumerable.Range(0, maxCopies + 1).Select(TensorModule<TModulus>).ToArray();

        for (var source = 0; source <= maxCopies; source++)
        {
            if (!IsModule<TModulus>(modules[source])
                || CornerDimension<TModulus>(modules[source]) != source
                || !ComesFromAFieldSpace<TModulus>(modules[source]))
            {
                return false;
            }

            for (var target = 0; target <= maxCopies; target++)
            {
                if (HomDimension<TModulus>(modules[source], modules[target]) != source * target
                    || !ElementaryMapsAreLinear<TModulus>(modules[source], modules[target], source, target))
                {
                    return false;
                }
            }
        }

        return true;
    }

    // 1 ⊗ F for the maps F with a single 1 are independent, so once they are linear and as many as the dimension
    // of the linear maps, they are a basis of them.
    private static bool ElementaryMapsAreLinear<TModulus>(long[][][] source, long[][][] target, int columns, int rows)
        where TModulus : struct, IPrimeModulus
    {
        for (var entry = 0; entry < rows * columns; entry++)
        {
            var map = TensorMap<TModulus>(Matrix(rows, columns, (row, column) => (row * columns) + column == entry ? PrimeField<TModulus>.One : PrimeField<TModulus>.Identity));

            for (var unit = 0; unit < source.Length; unit++)
            {
                if (!AreEqual<TModulus>(MultiplyMatrix<TModulus>(map, source[unit]), MultiplyMatrix<TModulus>(target[unit], map)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static int Dimension(long[][][] action)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (action.Length != Size * Size || action.Any(matrix => matrix.Length != action[0].Length || matrix.Any(row => row.Length != action[0].Length)))
        {
            throw new ArgumentException("A module needs four square matrices of one size.", nameof(action));
        }

        return action[0].Length;
    }

    // Entries are 0 or 1 in one factor, so the products need no reduction.
    private static long[][] TensorMap(long[][] left, long[][] right)
    {
        var rightColumns = right.Length == 0 ? 0 : right[0].Length;
        return Matrix(
            left.Length * right.Length,
            left[0].Length * rightColumns,
            (row, column) => left[row / right.Length][column / rightColumns] * right[row % right.Length][column % rightColumns]);
    }

    private static bool AreEqual<TModulus>(long[][] left, long[][] right)
        where TModulus : struct, IPrimeModulus =>
        left.Zip(right).All(rows => rows.First.Zip(rows.Second).All(pair => (pair.First - pair.Second) % TModulus.Value == 0));

    private static long[][] Matrix(int rows, int columns, Func<int, int, long> entry) =>
        [.. Enumerable.Range(0, rows).Select(row => Enumerable.Range(0, columns).Select(column => entry(row, column)).ToArray())];
}
