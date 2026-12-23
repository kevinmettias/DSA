namespace DSAExperimentation.Domain.Mathematics.Category;

// Morita theory ties U1's modules and U3's category equivalences together: a bimodule is an abelian
// group with commuting left and right actions, and two rings are Morita equivalent when their module
// categories are equivalent. The finite computable witness takes A = F_p and B = M_2(F_p): the
// bimodule F_p^2 is acted on by B on the left and A on the right, and the functor M ⊗_A - maps the
// d-dimensional A-module to the d-copy B-module S^d (ambient dimension 2d), preserving Hom dimensions
// and composing with its inverse on the finite truncation.
/// <summary>A bimodule: a module with commuting left and right actions.</summary>
/// <typeparam name="TElement">The module element type.</typeparam>
/// <typeparam name="TLeftScalar">The left scalar type.</typeparam>
/// <typeparam name="TRightScalar">The right scalar type.</typeparam>
public interface IBimodule<TElement, TLeftScalar, TRightScalar>
{
    /// <summary>Acts on the left.</summary>
    /// <param name="left">The left scalar.</param>
    /// <param name="value">The module element.</param>
    /// <returns>The left action.</returns>
    TElement LeftAct(TLeftScalar left, TElement value);

    /// <summary>Acts on the right.</summary>
    /// <param name="value">The module element.</param>
    /// <param name="right">The right scalar.</param>
    /// <returns>The right action.</returns>
    TElement RightAct(TElement value, TRightScalar right);
}
