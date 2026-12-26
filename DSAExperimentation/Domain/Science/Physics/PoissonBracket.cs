using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Domain.Science.Physics;

// The bracket of two observables is an observable, so it can stand in a bracket itself. That is what Jacobi's identity
// {f,{g,h}} + {g,{h,f}} + {h,{f,g}} = 0 is about.
/// <summary>The canonical Poisson bracket {f,g} = ∂_q f ∂_p g − ∂_p f ∂_q g of two functions of (q, p).</summary>
/// <typeparam name="TFirst">The type of the first observable.</typeparam>
/// <typeparam name="TSecond">The type of the second observable.</typeparam>
/// <param name="first">The first observable f(q, p).</param>
/// <param name="second">The second observable g(q, p).</param>
public readonly struct PoissonBracket<TFirst, TSecond>(TFirst first, TSecond second) : ISmoothFunction
    where TFirst : ISmoothFunction
    where TSecond : ISmoothFunction
{
    /// <inheritdoc/>
    public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
        where TNumber : struct, ISmoothNumber<TNumber> =>
        (first.DerivativeIn(0).At(point) * second.DerivativeIn(1).At(point))
        - (first.DerivativeIn(1).At(point) * second.DerivativeIn(0).At(point));
}
