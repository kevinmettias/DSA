namespace DSAExperimentation.Operations.Semirings.Rings.Fields;

// A commutative ring in which every nonzero element has a multiplicative inverse. The caller must not
// ask for the inverse of the additive identity; for every other value, Multiply(value,
// MultiplicativeInverse(value)) and the reverse both equal One. Whether a particular representation
// refuses zero by throwing or leaves it outside its domain is the witness's choice, stated in its own
// documentation.
/// <summary>A commutative ring with a multiplicative inverse for every nonzero element.</summary>
/// <typeparam name="Element">The field's value type.</typeparam>
public interface IField<Element> : ICommutativeRing<Element>
{
    /// <summary>Finds the multiplicative inverse of a nonzero element.</summary>
    /// <param name="value">A nonzero element.</param>
    /// <returns>The value that multiplies it to One on either side.</returns>
    static abstract Element MultiplicativeInverse(Element value);
}
