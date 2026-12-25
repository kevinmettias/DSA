namespace DSAExperimentation.Values.Quantities;

// The first of these marks on a kind, or of the two beside it, is its definition. The others state further relations, and
// the build fails when the units of one do not agree with the definition.
/// <summary>Says that the marked kind is the product of two others.</summary>
/// <typeparam name="TLeft">One factor.</typeparam>
/// <typeparam name="TRight">The other factor.</typeparam>
[AttributeUsage(AttributeTargets.Struct, AllowMultiple = true)]
public sealed class ProductAttribute<TLeft, TRight> : Attribute;
