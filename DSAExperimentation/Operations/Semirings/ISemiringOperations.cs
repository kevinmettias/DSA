namespace DSAExperimentation.Operations.Semirings;

// The operations of a semiring without its laws: Add with its Zero, Multiply with its One. That Zero changes nothing
// under Add, and One nothing under Multiply, is all that is promised. It is what a computation asks for that adds in one
// fixed order, as one step along the edges of a graph does (WeightedStep).
//
// The laws come on top, in two strengths. IRoundedSemiring has them up to rounding, with a stated bound for each
// operation, and ISemiring (Domain/Mathematics/Algebra/Semirings) has them exactly.
//
// A static-abstract witness, as IMagma is: each operation is a stateless pure function of its inputs.
/// <summary>The two operations of a semiring, choosing (Add) and extending (Multiply), with no law promised.</summary>
/// <typeparam name="Element">The value combined: a distance, a capacity, a reachability flag.</typeparam>
public interface ISemiringOperations<Element>
{
    /// <summary>The identity of Add: "no way".</summary>
    static abstract Element Zero { get; }

    /// <summary>The identity of Multiply: "the empty way".</summary>
    static abstract Element One { get; }

    /// <summary>Chooses between two values, or adds them up.</summary>
    /// <param name="left">One value.</param>
    /// <param name="right">The other value.</param>
    /// <returns>The chosen combination.</returns>
    static abstract Element Add(Element left, Element right);

    /// <summary>Extends one value by another.</summary>
    /// <param name="left">The value extended.</param>
    /// <param name="right">The value it is extended by.</param>
    /// <returns>The extended value.</returns>
    static abstract Element Multiply(Element left, Element right);
}
