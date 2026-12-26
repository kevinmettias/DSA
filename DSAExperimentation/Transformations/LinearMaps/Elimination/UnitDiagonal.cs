namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// The multipliers of an elimination are the entries beneath such a diagonal. That it is 1 is known, so its place is free,
// and the other factor's diagonal is kept there.
/// <summary>A diagonal on which every entry is 1.</summary>
/// <typeparam name="Element">The type of the entries.</typeparam>
public readonly struct UnitDiagonal<Element> : IDiagonal<Element>
{
    /// <inheritdoc/>
    public Element Undo(Element value, int row) => value;
}
