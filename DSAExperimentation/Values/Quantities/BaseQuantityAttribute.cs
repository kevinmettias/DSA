namespace DSAExperimentation.Values.Quantities;

/// <summary>Marks a kind of quantity that is not defined by others.</summary>
/// <param name="unit">The symbol of its unit, which no other base quantity has.</param>
[AttributeUsage(AttributeTargets.Struct)]
public sealed class BaseQuantityAttribute(string unit) : Attribute
{
    /// <summary>The symbol of its unit.</summary>
    public string Unit { get; } = unit;
}
