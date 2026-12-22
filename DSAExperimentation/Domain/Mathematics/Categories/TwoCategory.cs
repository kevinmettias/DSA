namespace DSAExperimentation.Domain.Mathematics.Categories;

/// <summary>
/// A strict 2-category: objects, 1-morphisms with a U3 category structure, 2-cells between parallel
/// 1-morphisms, vertical and horizontal composition, and identity 2-cells. The interchange law is
/// checked by the law suite.
/// </summary>
/// <typeparam name="TObject">The object type.</typeparam>
/// <typeparam name="TOneMorphism">The 1-morphism type.</typeparam>
/// <typeparam name="TTwoCell">The 2-cell type.</typeparam>
public interface ITwoCategory<TObject, TOneMorphism, TTwoCell>
{
    /// <summary>The source object of a 1-morphism.</summary>
    /// <param name="morphism">The 1-morphism.</param>
    /// <returns>Its source object.</returns>
    static abstract TObject OneSource(TOneMorphism morphism);

    /// <summary>The target object of a 1-morphism.</summary>
    /// <param name="morphism">The 1-morphism.</param>
    /// <returns>Its target object.</returns>
    static abstract TObject OneTarget(TOneMorphism morphism);

    /// <summary>The identity 1-morphism at an object.</summary>
    /// <param name="value">The object.</param>
    /// <returns>The identity 1-morphism.</returns>
    static abstract TOneMorphism OneIdentity(TObject value);

    /// <summary>Composes two composable 1-morphisms.</summary>
    /// <param name="after">The second 1-morphism.</param>
    /// <param name="before">The first 1-morphism.</param>
    /// <returns>after ∘ before.</returns>
    static abstract TOneMorphism ComposeOne(TOneMorphism after, TOneMorphism before);

    /// <summary>The source 1-morphism of a 2-cell.</summary>
    /// <param name="cell">The 2-cell.</param>
    /// <returns>Its source 1-morphism.</returns>
    static abstract TOneMorphism TwoSource(TTwoCell cell);

    /// <summary>The target 1-morphism of a 2-cell.</summary>
    /// <param name="cell">The 2-cell.</param>
    /// <returns>Its target 1-morphism.</returns>
    static abstract TOneMorphism TwoTarget(TTwoCell cell);

    /// <summary>The identity 2-cell on a 1-morphism.</summary>
    /// <param name="morphism">The 1-morphism.</param>
    /// <returns>The identity 2-cell.</returns>
    static abstract TTwoCell TwoIdentity(TOneMorphism morphism);

    /// <summary>Vertical composition of composable 2-cells.</summary>
    /// <param name="after">The upper 2-cell.</param>
    /// <param name="before">The lower 2-cell.</param>
    /// <returns>after ∘ before.</returns>
    static abstract TTwoCell VerticalCompose(TTwoCell after, TTwoCell before);

    /// <summary>Horizontal composition of whisker-compatible 2-cells.</summary>
    /// <param name="left">The left 2-cell.</param>
    /// <param name="right">The right 2-cell.</param>
    /// <returns>left * right.</returns>
    static abstract TTwoCell HorizontalCompose(TTwoCell left, TTwoCell right);
}

/// <summary>A 2-cell in the locally posetal one-object 2-category with 1-morphisms natural numbers.</summary>
/// <param name="Source">The source natural number.</param>
/// <param name="Target">The target natural number.</param>
public readonly record struct MonotoneCell(int Source, int Target)
{
    /// <summary>Whether the cell exists: source ≤ target.</summary>
    public bool Exists => Source <= Target;
}

/// <summary>
/// A locally posetal one-object 2-category: 1-morphisms are natural numbers under addition, and a
/// 2-cell n ⇒ m exists exactly when n ≤ m. Vertical composition is transitive order; horizontal
/// composition is addition of cells and satisfies the interchange law.
/// </summary>
public readonly struct NaturalNumberTwoCategory : ITwoCategory<int, int, MonotoneCell>
{
    /// <inheritdoc/>
    public static int OneSource(int morphism) => 0;

    /// <inheritdoc/>
    public static int OneTarget(int morphism) => 0;

    /// <inheritdoc/>
    public static int OneIdentity(int value) => 0;

    /// <inheritdoc/>
    public static int ComposeOne(int after, int before) => after + before;

    /// <inheritdoc/>
    public static int TwoSource(MonotoneCell cell) => cell.Source;

    /// <inheritdoc/>
    public static int TwoTarget(MonotoneCell cell) => cell.Target;

    /// <inheritdoc/>
    public static MonotoneCell TwoIdentity(int morphism) => new(morphism, morphism);

    /// <inheritdoc/>
    public static MonotoneCell VerticalCompose(MonotoneCell after, MonotoneCell before) =>
        new(before.Source, after.Target);

    /// <inheritdoc/>
    public static MonotoneCell HorizontalCompose(MonotoneCell left, MonotoneCell right) =>
        new(left.Source + right.Source, left.Target + right.Target);
}
