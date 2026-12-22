namespace DSAExperimentation.Domain.Mathematics.Categories;

// A category: objects, morphisms with source and target objects, an identity morphism at every
// object, and composition of composable morphisms, associative with the identities on both sides.
// Compose(after, before) is after ∘ before, so before runs first. The laws are stated here and checked
// by the category law suite, not enforced by the interface. A category's underlying graph is stated
// by a graph witness (ISuccessors) in this folder, never by making this interface extend ISuccessors.
/// <summary>A category: objects, morphisms, identities and associative composition.</summary>
/// <typeparam name="TObject">The category's object type.</typeparam>
/// <typeparam name="TMorphism">The category's morphism type.</typeparam>
public interface ICategory<TObject, TMorphism>
{
    /// <summary>The source object of a morphism.</summary>
    /// <param name="morphism">The morphism.</param>
    /// <returns>The object the morphism leaves.</returns>
    static abstract TObject Source(TMorphism morphism);

    /// <summary>The target object of a morphism.</summary>
    /// <param name="morphism">The morphism.</param>
    /// <returns>The object the morphism reaches.</returns>
    static abstract TObject Target(TMorphism morphism);

    /// <summary>The identity morphism at an object.</summary>
    /// <param name="value">The object.</param>
    /// <returns>The identity morphism from the object to itself.</returns>
    static abstract TMorphism Identity(TObject value);

    /// <summary>
    /// Composes two composable morphisms: <paramref name="after"/> ∘ <paramref name="before"/>.
    /// </summary>
    /// <param name="after">The morphism applied second; its source is <paramref name="before"/>'s target.</param>
    /// <param name="before">The morphism applied first.</param>
    /// <returns>The composite morphism from before's source to after's target.</returns>
    static abstract TMorphism Compose(TMorphism after, TMorphism before);
}
