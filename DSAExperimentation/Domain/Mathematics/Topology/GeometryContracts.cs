namespace DSAExperimentation.Domain.Mathematics.Topology;

// Finite geometry contracts: an affine space with a free transitive translation action, a symplectic
// vector space with an alternating nondegenerate form, and incidence structures whose projective
// plane axioms are checkable on finite point and line sets. Smooth manifolds and continuous
// projective spaces remain modeled.
/// <summary>An affine space with translation and difference operations.</summary>
/// <typeparam name="TPoint">The point type.</typeparam>
/// <typeparam name="TVector">The translation vector type.</typeparam>
public interface IAffineSpace<TPoint, TVector>
{
    /// <summary>The vector difference target - origin.</summary>
    /// <param name="target">The target point.</param>
    /// <param name="origin">The origin point.</param>
    /// <returns>The difference vector.</returns>
    TVector Difference(TPoint target, TPoint origin);

    /// <summary>Translates a point by a vector.</summary>
    /// <param name="point">The base point.</param>
    /// <param name="vector">The translation vector.</param>
    /// <returns>The translated point.</returns>
    TPoint Translate(TPoint point, TVector vector);

    /// <summary>Adds two translation vectors.</summary>
    /// <param name="left">One vector.</param>
    /// <param name="right">The other vector.</param>
    /// <returns>Their vector sum.</returns>
    TVector Add(TVector left, TVector right);
}

/// <summary>A finite symplectic vector space with an alternating bilinear form.</summary>
/// <typeparam name="TVector">The vector type.</typeparam>
public interface ISymplecticVectorSpace<TVector>
{
    /// <summary>The even vector-space dimension.</summary>
    int Dimension { get; }

    /// <summary>The symplectic pairing Ω(left, right).</summary>
    /// <param name="left">The left vector.</param>
    /// <param name="right">The right vector.</param>
    /// <returns>The pairing value.</returns>
    double Pair(TVector left, TVector right);
}

/// <summary>A finite point-line incidence structure.</summary>
/// <typeparam name="TPoint">The point type.</typeparam>
/// <typeparam name="TLine">The line type.</typeparam>
public interface IIncidenceStructure<TPoint, TLine>
{
    /// <summary>All points of the structure.</summary>
    IReadOnlyList<TPoint> Points { get; }

    /// <summary>All lines of the structure.</summary>
    IReadOnlyList<TLine> Lines { get; }

    /// <summary>Says whether a point lies on a line.</summary>
    /// <param name="point">The point.</param>
    /// <param name="line">The line.</param>
    /// <returns>True when incident.</returns>
    bool IsIncident(TPoint point, TLine line);
}

/// <summary>A finite projective space incidence structure.</summary>
/// <typeparam name="TPoint">The point type.</typeparam>
/// <typeparam name="TLine">The line type.</typeparam>
public interface IProjectiveSpace<TPoint, TLine> : IIncidenceStructure<TPoint, TLine>;
