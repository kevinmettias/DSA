namespace DSAExperimentation.Domain.Mathematics.Convexity;

// A convex set over a finite sample model: containment and the midpoint operation, with the law that
// the midpoint of any two contained points is contained. The representation is the witness's own;
// the law suite checks midpoint closure on its samples.
/// <summary>A convex set's membership and midpoint operations.</summary>
/// <typeparam name="TVector">The point type.</typeparam>
public interface IConvexSet<TVector>
{
    /// <summary>Says whether a point belongs to the set.</summary>
    /// <param name="point">The point.</param>
    /// <returns>True when contained.</returns>
    bool Contains(TVector point);

    /// <summary>Returns the midpoint of two points.</summary>
    /// <param name="left">One point.</param>
    /// <param name="right">The other point.</param>
    /// <returns>Their midpoint.</returns>
    TVector Midpoint(TVector left, TVector right);
}

// A convex function over a finite sample model: a double-valued evaluation whose midpoint
// convexity law f((x+y)/2) <= (f(x)+f(y))/2 is checkable on every pair of sample points. Quadratic and
// piecewise-linear witnesses are compared with the finite Legendre-Fenchel conjugate engine.
/// <summary>A real-valued function whose midpoint convexity is checkable.</summary>
/// <typeparam name="TVector">The domain point type.</typeparam>
public interface IConvexFunction<TVector>
{
    /// <summary>Evaluates the function at a point.</summary>
    /// <param name="point">The domain point.</param>
    /// <returns>The value.</returns>
    double Evaluate(TVector point);
}
