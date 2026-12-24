using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A finite direct sum of S_3 irreducibles: trivial, sign and standard multiplicities.</summary>
/// <param name="Trivial">The trivial multiplicity.</param>
/// <param name="Sign">The sign multiplicity.</param>
/// <param name="Standard">The standard two-dimensional multiplicity.</param>
public readonly record struct S3Representation(int Trivial, int Sign, int Standard)
{
    /// <summary>The dimension of the representation: a + b + 2c.</summary>
    public int Dimension => Trivial + Sign + (2 * Standard);
}

/// <summary>The commutative monoid of S_3 representations under direct sum.</summary>
public readonly struct S3RepresentationMonoid : ICommutativeMonoid<S3Representation>
{
    /// <inheritdoc/>
    public static S3Representation Identity => new(0, 0, 0);

    /// <inheritdoc/>
    public static S3Representation Combine(S3Representation left, S3Representation right) =>
        new(
            left.Trivial + right.Trivial,
            left.Sign + right.Sign,
            left.Standard + right.Standard);
}

/// <summary>The representation ring of S_3, built on direct sums and tensor products.</summary>
public static class S3RepresentationRing
{
    /// <summary>The tensor product of two S_3 representations decomposed into irreducibles.</summary>
    /// <param name="left">The left representation.</param>
    /// <param name="right">The right representation.</param>
    /// <returns>The irreducible decomposition of their tensor product.</returns>
    public static S3Representation TensorProduct(S3Representation left, S3Representation right)
    {
        var a = left.Trivial;
        var b = left.Sign;
        var c = left.Standard;
        var d = right.Trivial;
        var e = right.Sign;
        var f = right.Standard;
        return new S3Representation(
            (a * d) + (b * e) + (c * f),
            (a * e) + (b * d) + (c * f),
            (a * f) + (b * f) + (c * d) + (c * e) + (c * f));
    }

    /// <summary>
    /// The tensor product extended bilinearly to formal differences:
    /// (a - b)(c - d) = (ac + bd) - (ad + bc).
    /// </summary>
    /// <param name="left">The left formal difference.</param>
    /// <param name="right">The right formal difference.</param>
    /// <returns>The product as a formal difference.</returns>
    public static (S3Representation Positive, S3Representation Negative) TensorProductFormal(
        (S3Representation Positive, S3Representation Negative) left,
        (S3Representation Positive, S3Representation Negative) right) =>
        (
            S3RepresentationMonoid.Combine(
                TensorProduct(left.Positive, right.Positive),
                TensorProduct(left.Negative, right.Negative)),
            S3RepresentationMonoid.Combine(
                TensorProduct(left.Positive, right.Negative),
                TensorProduct(left.Negative, right.Positive)));
}
