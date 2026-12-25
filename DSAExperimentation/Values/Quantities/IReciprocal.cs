namespace DSAExperimentation.Values.Quantities;

/// <summary>A kind of quantity that makes a plain number when multiplied by another, as a rate does by a duration.</summary>
/// <typeparam name="TKind">The other kind.</typeparam>
public interface IReciprocal<TKind> : IQuantityKind
    where TKind : IQuantityKind;
