namespace DSAExperimentation.Domain.Mathematics.Categories;

// A natural transformation between two parallel functors: one component morphism per source object,
// natural in every source morphism. The functors and categories are supplied by the law suite, which
// checks the naturality square; this contract states the component map.
/// <summary>A natural transformation's component at each source object.</summary>
/// <typeparam name="TSourceObject">The source category's object type.</typeparam>
/// <typeparam name="TSourceMorphism">The source category's morphism type.</typeparam>
/// <typeparam name="TTargetObject">The target category's object type.</typeparam>
/// <typeparam name="TTargetMorphism">The target category's morphism type.</typeparam>
public interface INaturalTransformation<TSourceObject, TSourceMorphism, TTargetObject, TTargetMorphism>
{
    /// <summary>The component morphism at a source object, from the first functor's image to the second's.</summary>
    /// <param name="source">The source object.</param>
    /// <returns>The component at <paramref name="source"/>.</returns>
    static abstract TTargetMorphism Component(TSourceObject source);
}
