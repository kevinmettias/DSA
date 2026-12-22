namespace DSAExperimentation.Domain.Mathematics.Categories;

// The single object of a one-object category: a monoid is exactly a category on this object with the
// monoid's elements as morphisms and Combine as composition. A value type with one value so every
// reference to it is the same object without identity machinery.
/// <summary>The one object of a one-object category.</summary>
public readonly struct OneObject;
