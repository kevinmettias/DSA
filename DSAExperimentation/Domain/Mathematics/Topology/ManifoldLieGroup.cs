using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>A finite-dimensional manifold, represented by its dimension contract.</summary>
public interface IManifold
{
    /// <summary>The manifold dimension.</summary>
    int Dimension { get; }
}

/// <summary>An abstract Lie group: a group object with an underlying manifold.</summary>
/// <typeparam name="TElement">The group element type.</typeparam>
public interface ILieGroup<TElement>
{
    /// <summary>The underlying manifold.</summary>
    IManifold UnderlyingManifold { get; }

    /// <summary>The group identity element.</summary>
    TElement Identity { get; }

    /// <summary>The group multiplication.</summary>
    /// <param name="left">The left element.</param>
    /// <param name="right">The right element.</param>
    /// <returns>Their product.</returns>
    TElement Multiply(TElement left, TElement right);

    /// <summary>The group inverse.</summary>
    /// <param name="value">The element.</param>
    /// <returns>Its inverse.</returns>
    TElement Inverse(TElement value);
}

/// <summary>A real two-by-two matrix.</summary>
/// <param name="A">Top-left entry.</param>
/// <param name="B">Top-right entry.</param>
/// <param name="C">Bottom-left entry.</param>
/// <param name="D">Bottom-right entry.</param>
public readonly record struct Matrix2(double A, double B, double C, double D)
{
    /// <summary>The determinant ad - bc.</summary>
    public double Determinant => (A * D) - (B * C);

    /// <summary>Matrix multiplication.</summary>
    /// <param name="left">The left factor.</param>
    /// <param name="right">The right factor.</param>
    /// <returns>The matrix product.</returns>
    public static Matrix2 operator *(Matrix2 left, Matrix2 right) =>
        new(
            (left.A * right.A) + (left.B * right.C),
            (left.A * right.B) + (left.B * right.D),
            (left.C * right.A) + (left.D * right.C),
            (left.C * right.B) + (left.D * right.D));
}

/// <summary>An open Euclidean chart of R^4, the underlying manifold of GL_2(R).</summary>
/// <param name="dimension">The chart dimension.</param>
public sealed class EuclideanManifold(int dimension) : IManifold
{
    /// <inheritdoc/>
    public int Dimension { get; } = dimension;
}

/// <summary>GL_2(R) as a four-dimensional real Lie group.</summary>
public readonly struct Gl2RealLieGroup : ILieGroup<Matrix2>
{
    /// <inheritdoc/>
    public IManifold UnderlyingManifold => new EuclideanManifold(4);

    /// <inheritdoc/>
    public Matrix2 Identity => new(1, 0, 0, 1);

    /// <inheritdoc/>
    public Matrix2 Multiply(Matrix2 left, Matrix2 right) => left * right;

    /// <inheritdoc/>
    public Matrix2 Inverse(Matrix2 value)
    {
        // Dividing by the largest entry leaves the group element the same up to a scale, so the size of the determinant
        // then says how far the matrix is from singular and not in which unit it was written.
        var size = Math.Max(Math.Max(Math.Abs(value.A), Math.Abs(value.B)), Math.Max(Math.Abs(value.C), Math.Abs(value.D)));
        var (a, b, c, d) = (value.A / size, value.B / size, value.C / size, value.D / size);
        var determinant = (a * d) - (b * c);

        if (!(Math.Abs(determinant) > 4.0 * Binary64.MachineEpsilon))
        {
            throw new InvalidOperationException("A singular matrix has no inverse in GL_2(R).");
        }

        var scale = determinant * size;
        return new Matrix2(d / scale, -b / scale, -c / scale, a / scale);
    }
}

/// <summary>Documented smooth-Lie-group laws outside the finite matrix shadow.</summary>
public static class LieGroupTheorems
{
    /// <summary>Smoothness of multiplication and inversion is documented, not checked by finite code.</summary>
    public const string Smoothness = "Multiplication and inversion of a Lie group are smooth maps of the underlying manifold.";
}
