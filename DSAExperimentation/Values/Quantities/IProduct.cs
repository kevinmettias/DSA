namespace DSAExperimentation.Values.Quantities;

// The generator declares this for every relation that a kind states with a mark, once it has checked the units, so code
// that is generic over the kinds can ask for the relation it multiplies by.
/// <summary>A kind of quantity that is the product of two others.</summary>
/// <typeparam name="TLeft">One factor.</typeparam>
/// <typeparam name="TRight">The other factor.</typeparam>
public interface IProduct<TLeft, TRight> : IQuantityKind
    where TLeft : IQuantityKind
    where TRight : IQuantityKind;
