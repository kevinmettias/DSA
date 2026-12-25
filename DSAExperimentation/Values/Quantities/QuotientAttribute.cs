namespace DSAExperimentation.Values.Quantities;

/// <summary>Says that the marked kind is one kind divided by another.</summary>
/// <typeparam name="TDividend">The kind that is divided.</typeparam>
/// <typeparam name="TDivisor">The kind it is divided by.</typeparam>
[AttributeUsage(AttributeTargets.Struct, AllowMultiple = true)]
public sealed class QuotientAttribute<TDividend, TDivisor> : Attribute;
