using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

/// <summary>
/// An MV-algebra: a U2 distributive lattice equipped with Łukasiewicz negation, strong join and
/// strong meet, the algebraic semantics of Łukasiewicz many-valued logic.
/// </summary>
/// <typeparam name="TElement">The algebra element type.</typeparam>
public interface IMVAlgebra<TElement> : IDistributiveLattice<TElement>
{
    /// <summary>The bottom element 0.</summary>
    static abstract TElement Zero { get; }

    /// <summary>The top element 1.</summary>
    static abstract TElement One { get; }

    /// <summary>The Łukasiewicz negation.</summary>
    /// <param name="value">The element.</param>
    /// <returns>¬value.</returns>
    static abstract TElement Negate(TElement value);

    /// <summary>Strong disjunction (Łukasiewicz sum).</summary>
    /// <param name="left">One element.</param>
    /// <param name="right">The other element.</param>
    /// <returns>left ⊕ right.</returns>
    static abstract TElement StrongJoin(TElement left, TElement right);

    /// <summary>Strong conjunction (Łukasiewicz product).</summary>
    /// <param name="left">One element.</param>
    /// <param name="right">The other element.</param>
    /// <returns>left ⊗ right.</returns>
    static abstract TElement StrongMeet(TElement left, TElement right);
}
