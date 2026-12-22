namespace DSAExperimentation.Domain.Mathematics.Categories;

// An adjunction between a left adjoint F and a right adjoint G: the unit η_A : A -> G(F(A)) and counit
// ε_B : F(G(B)) -> B, subject to the triangle identities ε_{F(A)} ∘ F(η_A) = id_{F(A)} and
// G(ε_B) ∘ η_{G(B)} = id_{G(B)}. The category witnesses are supplied by the law suite, which checks
// the endpoints and the triangle laws.
/// <summary>An adjunction with its unit and counit components.</summary>
/// <typeparam name="TSourceObject">The source category's object type.</typeparam>
/// <typeparam name="TSourceMorphism">The source category's morphism type.</typeparam>
/// <typeparam name="TTargetObject">The target category's object type.</typeparam>
/// <typeparam name="TTargetMorphism">The target category's morphism type.</typeparam>
/// <typeparam name="TLeftAdjoint">The left adjoint functor.</typeparam>
/// <typeparam name="TRightAdjoint">The right adjoint functor.</typeparam>
public interface IAdjunction<TSourceObject, TSourceMorphism, TTargetObject, TTargetMorphism, TLeftAdjoint, TRightAdjoint>
    where TLeftAdjoint : IFunctor<TSourceObject, TSourceMorphism, TTargetObject, TTargetMorphism>
    where TRightAdjoint : IFunctor<TTargetObject, TTargetMorphism, TSourceObject, TSourceMorphism>
{
    /// <summary>The unit component at a source object: A -> G(F(A)).</summary>
    /// <param name="source">The source object.</param>
    /// <returns>The unit morphism.</returns>
    static abstract TSourceMorphism Unit(TSourceObject source);

    /// <summary>The counit component at a target object: F(G(B)) -> B.</summary>
    /// <param name="target">The target object.</param>
    /// <returns>The counit morphism.</returns>
    static abstract TTargetMorphism Counit(TTargetObject target);
}
