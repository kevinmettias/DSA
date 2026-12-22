namespace DSAExperimentation.Domain.Mathematics.Categories;

// A functor between two categories: a map on objects and a map on morphisms that sends each identity
// to the target identity and preserves composition. The category witnesses are supplied by the
// consumer's law suite; this contract states the two maps, and the laws are checked there.
/// <summary>A functor's maps on objects and morphisms.</summary>
/// <typeparam name="TSourceObject">The source category's object type.</typeparam>
/// <typeparam name="TSourceMorphism">The source category's morphism type.</typeparam>
/// <typeparam name="TTargetObject">The target category's object type.</typeparam>
/// <typeparam name="TTargetMorphism">The target category's morphism type.</typeparam>
public interface IFunctor<TSourceObject, TSourceMorphism, TTargetObject, TTargetMorphism>
{
    /// <summary>Maps a source object to a target object.</summary>
    /// <param name="value">The source object.</param>
    /// <returns>The image object.</returns>
    static abstract TTargetObject MapObject(TSourceObject value);

    /// <summary>Maps a source morphism to a target morphism.</summary>
    /// <param name="value">The source morphism.</param>
    /// <returns>The image morphism.</returns>
    static abstract TTargetMorphism MapMorphism(TSourceMorphism value);
}
