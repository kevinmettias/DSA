namespace DSAExperimentation.Operations.Monoids;

// IMagma for an operation that is known only while the program runs: a product modulo a number that was passed in, or the
// addition on one curve. A static witness has no place to keep such a number, and a value of this type does. It is passed as a struct
// type argument, so the call is still merged into the loop that makes it.
/// <summary>Combines two elements into one, by an operation that is a value and can hold what it needs.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface IBinaryOperation<Element>
{
    /// <summary>Combines two elements.</summary>
    /// <param name="left">The element on the left.</param>
    /// <param name="right">The element on the right.</param>
    /// <returns>Their combination.</returns>
    Element Combine(Element left, Element right);
}
