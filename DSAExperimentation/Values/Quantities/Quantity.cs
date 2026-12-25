namespace DSAExperimentation.Values.Quantities;

// A unit is a quantity like any other: 5 * Kilometre is a length, and the length divided by a mile is how many miles it is.
// So the number inside always counts the same unit, the kind's own, and nothing records which unit a value was given in.
/// <summary>An amount of one kind of quantity.</summary>
/// <typeparam name="TKind">What it is an amount of.</typeparam>
/// <typeparam name="TNumber">The numbers it is counted with.</typeparam>
/// <param name="Value">How many of the kind's own unit.</param>
public readonly record struct Quantity<TKind, TNumber>(TNumber Value)
    where TKind : IQuantityKind
{
    /// <summary>The number and the unit.</summary>
    /// <returns>Such as 9.8 m·s⁻².</returns>
    public override string ToString() => $"{Value} {TKind.Unit}";
}
