namespace DSAExperimentation.Values.Quantities;

/// <summary>Says that the marked kind is a plain number divided by another kind.</summary>
/// <typeparam name="TKind">The other kind.</typeparam>
[AttributeUsage(AttributeTargets.Struct, AllowMultiple = true)]
public sealed class ReciprocalAttribute<TKind> : Attribute;
