using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Domain.Mathematics.Category;

// A topological field theory is a symmetric monoidal functor from a cobordism category to vector
// spaces; the finite computable witness is the unoriented 0+1-dimensional one, whose cobordisms are arcs and
// circles, mapped to finite-dimensional F_p vector spaces (U1 arithmetic, U42's monoidal content). Such a
// theory is a space V with a symmetric nondegenerate pairing: a point is V, an arc read as two points coming
// in is the pairing, and read as two points going out is its inverse. Here V is F_p^2 with the dot product, so
// n points have the 2^n-dimensional state space V ⊗ ... ⊗ V, an arc makes its two ends agree, and a circle,
// the pairing after its inverse, multiplies by the dimension of V.
/// <summary>The monoidal category of one-dimensional cobordisms: gluing composes and disjoint union is the tensor.</summary>
public readonly struct FiniteCobordismCategory : IMonoidalCategory<int, CobordismMorphism>
{
    /// <inheritdoc/>
    public static int Unit => 0;

    /// <inheritdoc/>
    public static int Source(CobordismMorphism morphism) => morphism.SourceBoundary;

    /// <inheritdoc/>
    public static int Target(CobordismMorphism morphism) => morphism.TargetBoundary;

    /// <inheritdoc/>
    public static CobordismMorphism Identity(int value) => CobordismMorphism.Identity(value);

    /// <inheritdoc/>
    public static CobordismMorphism Compose(CobordismMorphism after, CobordismMorphism before)
    {
        ArgumentNullException.ThrowIfNull(before);
        return before.Then(after);
    }

    /// <inheritdoc/>
    public static int TensorObject(int left, int right) => left + right;

    /// <inheritdoc/>
    public static CobordismMorphism TensorMorphism(CobordismMorphism left, CobordismMorphism right)
    {
        ArgumentNullException.ThrowIfNull(left);
        return left.Beside(right);
    }
}

/// <summary>A finite matrix over the prime field, with target rows and source columns.</summary>
public sealed class FiniteFieldMatrix : IEquatable<FiniteFieldMatrix>
{
    /// <summary>Builds a matrix from row-major entries.</summary>
    /// <param name="rows">The number of rows (target dimension).</param>
    /// <param name="columns">The number of columns (source dimension).</param>
    /// <param name="entries">The row-major entries.</param>
    public FiniteFieldMatrix(int rows, int columns, long[] entries)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rows);
        ArgumentOutOfRangeException.ThrowIfNegative(columns);
        ArgumentNullException.ThrowIfNull(entries);

        if (entries.Length != rows * columns)
        {
            throw new ArgumentException("The entry count must equal rows times columns.", nameof(entries));
        }

        Rows = rows;
        Columns = columns;
        Entries = (long[])entries.Clone();
    }

    /// <summary>The number of rows (target dimension).</summary>
    public int Rows { get; }

    /// <summary>The number of columns (source dimension).</summary>
    public int Columns { get; }

    /// <summary>The row-major entries.</summary>
    public long[] Entries { get; }

    /// <summary>Reads one entry.</summary>
    /// <param name="row">The row index.</param>
    /// <param name="column">The column index.</param>
    /// <returns>The matrix entry.</returns>
    public long this[int row, int column] => Entries[(row * Columns) + column];

    /// <inheritdoc/>
    public bool Equals(FiniteFieldMatrix? other) =>
        other is not null
        && Rows == other.Rows
        && Columns == other.Columns
        && Entries.AsSpan().SequenceEqual(other.Entries);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as FiniteFieldMatrix);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Rows);
        hash.Add(Columns);

        foreach (var entry in Entries)
        {
            hash.Add(entry);
        }

        return hash.ToHashCode();
    }
}

/// <summary>The monoidal category of finite-dimensional F_p vector spaces and linear maps.</summary>
/// <typeparam name="TModulus">The prime modulus.</typeparam>
public readonly struct FiniteFieldVectorCategory<TModulus> : IMonoidalCategory<int, FiniteFieldMatrix>
    where TModulus : struct, IPrimeModulus
{
    /// <inheritdoc/>
    public static int Unit => 1;

    /// <inheritdoc/>
    public static int Source(FiniteFieldMatrix matrix) => matrix.Columns;

    /// <inheritdoc/>
    public static int Target(FiniteFieldMatrix matrix) => matrix.Rows;

    /// <inheritdoc/>
    public static FiniteFieldMatrix Identity(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        var entries = new long[value * value];

        for (var index = 0; index < value; index++)
        {
            entries[(index * value) + index] = PrimeField<TModulus>.One;
        }

        return new FiniteFieldMatrix(value, value, entries);
    }

    /// <inheritdoc/>
    public static FiniteFieldMatrix Compose(FiniteFieldMatrix after, FiniteFieldMatrix before)
    {
        ArgumentNullException.ThrowIfNull(after);
        ArgumentNullException.ThrowIfNull(before);

        if (after.Columns != before.Rows)
        {
            throw new ArgumentException("The matrices are not composable.");
        }

        var entries = new long[after.Rows * before.Columns];

        for (var row = 0; row < after.Rows; row++)
        {
            for (var column = 0; column < before.Columns; column++)
            {
                var sum = PrimeField<TModulus>.Identity;

                for (var inner = 0; inner < before.Rows; inner++)
                {
                    sum = PrimeField<TModulus>.Combine(
                        sum,
                        PrimeField<TModulus>.Multiply(after[row, inner], before[inner, column]));
                }

                entries[(row * before.Columns) + column] = sum;
            }
        }

        return new FiniteFieldMatrix(after.Rows, before.Columns, entries);
    }

    /// <inheritdoc/>
    public static int TensorObject(int left, int right) => left * right;

    /// <inheritdoc/>
    public static FiniteFieldMatrix TensorMorphism(FiniteFieldMatrix left, FiniteFieldMatrix right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var rows = left.Rows * right.Rows;
        var columns = left.Columns * right.Columns;
        var entries = new long[rows * columns];

        for (var leftRow = 0; leftRow < left.Rows; leftRow++)
        {
            for (var rightRow = 0; rightRow < right.Rows; rightRow++)
            {
                for (var leftColumn = 0; leftColumn < left.Columns; leftColumn++)
                {
                    for (var rightColumn = 0; rightColumn < right.Columns; rightColumn++)
                    {
                        var row = (leftRow * right.Rows) + rightRow;
                        var column = (leftColumn * right.Columns) + rightColumn;
                        entries[(row * columns) + column] = PrimeField<TModulus>.Multiply(
                            left[leftRow, leftColumn],
                            right[rightRow, rightColumn]);
                    }
                }
            }
        }

        return new FiniteFieldMatrix(rows, columns, entries);
    }
}

/// <summary>A symmetric monoidal functor between two U42 monoidal categories.</summary>
/// <typeparam name="TSourceObject">The source object type.</typeparam>
/// <typeparam name="TSourceMorphism">The source morphism type.</typeparam>
/// <typeparam name="TTargetObject">The target object type.</typeparam>
/// <typeparam name="TTargetMorphism">The target morphism type.</typeparam>
/// <typeparam name="TSourceCategory">The source monoidal category witness.</typeparam>
/// <typeparam name="TTargetCategory">The target monoidal category witness.</typeparam>
public interface ISymmetricMonoidalFunctor<TSourceObject, TSourceMorphism, TTargetObject, TTargetMorphism, TSourceCategory, TTargetCategory>
    : IFunctor<TSourceObject, TSourceMorphism, TTargetObject, TTargetMorphism>
    where TSourceCategory : struct, IMonoidalCategory<TSourceObject, TSourceMorphism>
    where TTargetCategory : struct, IMonoidalCategory<TTargetObject, TTargetMorphism>
{
}

/// <summary>Checks that a functor preserves identities, composition, units, tensors and endpoint maps.</summary>
public static class MonoidalFunctorLaws
{
    /// <summary>Checks the functor and monoidal-functor laws on the supplied samples.</summary>
    /// <typeparam name="TFunctor">The functor witness.</typeparam>
    /// <typeparam name="TSourceObject">The source object type.</typeparam>
    /// <typeparam name="TSourceMorphism">The source morphism type.</typeparam>
    /// <typeparam name="TTargetObject">The target object type.</typeparam>
    /// <typeparam name="TTargetMorphism">The target morphism type.</typeparam>
    /// <typeparam name="TSourceCategory">The source monoidal category witness.</typeparam>
    /// <typeparam name="TTargetCategory">The target monoidal category witness.</typeparam>
    /// <param name="objects">Sample source objects.</param>
    /// <param name="morphisms">Sample source morphisms.</param>
    /// <param name="objectComparer">Optional object equality.</param>
    /// <param name="morphismComparer">Optional morphism equality.</param>
    /// <returns>True when every functor and monoidal law holds on the samples.</returns>
    public static bool Satisfies<TFunctor, TSourceObject, TSourceMorphism, TTargetObject, TTargetMorphism, TSourceCategory, TTargetCategory>(
        IReadOnlyList<TSourceObject> objects,
        IReadOnlyList<TSourceMorphism> morphisms,
        IEqualityComparer<TTargetObject>? objectComparer = null,
        IEqualityComparer<TTargetMorphism>? morphismComparer = null)
        where TFunctor : struct, ISymmetricMonoidalFunctor<TSourceObject, TSourceMorphism, TTargetObject, TTargetMorphism, TSourceCategory, TTargetCategory>
        where TSourceCategory : struct, IMonoidalCategory<TSourceObject, TSourceMorphism>
        where TTargetCategory : struct, IMonoidalCategory<TTargetObject, TTargetMorphism>
    {
        ArgumentNullException.ThrowIfNull(objects);
        ArgumentNullException.ThrowIfNull(morphisms);
        objectComparer ??= EqualityComparer<TTargetObject>.Default;
        morphismComparer ??= EqualityComparer<TTargetMorphism>.Default;
        var sourceObjectComparer = EqualityComparer<TSourceObject>.Default;

        if (!objectComparer.Equals(TFunctor.MapObject(TSourceCategory.Unit), TTargetCategory.Unit))
        {
            return false;
        }

        foreach (var value in objects)
        {
            if (!morphismComparer.Equals(
                TFunctor.MapMorphism(TSourceCategory.Identity(value)),
                TTargetCategory.Identity(TFunctor.MapObject(value))))
            {
                return false;
            }
        }

        foreach (var left in objects)
        {
            foreach (var right in objects)
            {
                if (!objectComparer.Equals(
                    TFunctor.MapObject(TSourceCategory.TensorObject(left, right)),
                    TTargetCategory.TensorObject(TFunctor.MapObject(left), TFunctor.MapObject(right))))
                {
                    return false;
                }
            }
        }

        foreach (var morphism in morphisms)
        {
            var image = TFunctor.MapMorphism(morphism);

            if (!objectComparer.Equals(TTargetCategory.Source(image), TFunctor.MapObject(TSourceCategory.Source(morphism)))
                || !objectComparer.Equals(TTargetCategory.Target(image), TFunctor.MapObject(TSourceCategory.Target(morphism))))
            {
                return false;
            }
        }

        foreach (var after in morphisms)
        {
            foreach (var before in morphisms)
            {
                if (!sourceObjectComparer.Equals(TSourceCategory.Source(after), TSourceCategory.Target(before)))
                {
                    continue;
                }

                var composed = TFunctor.MapMorphism(TSourceCategory.Compose(after, before));
                var targetComposed = TTargetCategory.Compose(TFunctor.MapMorphism(after), TFunctor.MapMorphism(before));

                if (!morphismComparer.Equals(composed, targetComposed))
                {
                    return false;
                }
            }
        }

        foreach (var left in morphisms)
        {
            foreach (var right in morphisms)
            {
                var tensor = TFunctor.MapMorphism(TSourceCategory.TensorMorphism(left, right));
                var targetTensor = TTargetCategory.TensorMorphism(TFunctor.MapMorphism(left), TFunctor.MapMorphism(right));

                if (!morphismComparer.Equals(tensor, targetTensor))
                {
                    return false;
                }
            }
        }

        return true;
    }
}

/// <summary>The finite 0+1-dimensional TQFT functor from one-dimensional cobordisms to F_p vector spaces.</summary>
/// <typeparam name="TModulus">The prime modulus.</typeparam>
public readonly struct CobordismVectorTqft<TModulus>
    : ISymmetricMonoidalFunctor<int, CobordismMorphism, int, FiniteFieldMatrix, FiniteCobordismCategory, FiniteFieldVectorCategory<TModulus>>
    where TModulus : struct, IPrimeModulus
{
    /// <inheritdoc/>
    public static int MapObject(int value)
    {
        if (value < 0 || value > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        return 1 << value;
    }

    // A basis vector of V ⊗ ... ⊗ V is a bit for each point, the first point's the most significant, as the
    // tensor of two matrices orders its rows and columns.
    /// <inheritdoc/>
    public static FiniteFieldMatrix MapMorphism(CobordismMorphism value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var points = value.SourceBoundary + value.TargetBoundary;
        ArgumentOutOfRangeException.ThrowIfGreaterThan(points, 24, nameof(value));
        var rows = MapObject(value.TargetBoundary);
        var columns = MapObject(value.SourceBoundary);
        var entries = new long[rows * columns];
        var circles = PrimeField<TModulus>.One;

        for (var circle = 0; circle < value.ClosedCircles; circle++)
        {
            circles = PrimeField<TModulus>.Combine(circles, circles);
        }

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var states = ((long)column << value.TargetBoundary) | (long)row;

                if (Enumerable.Range(0, points).All(point => StateAt(states, point) == StateAt(states, value.Partners[point])))
                {
                    entries[(row * columns) + column] = circles;
                }
            }
        }

        return new FiniteFieldMatrix(rows, columns, entries);

        long StateAt(long states, int point) => (states >> (points - 1 - point)) & 1;
    }
}
