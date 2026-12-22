namespace DSAExperimentation.Domain.Mathematics.Algebra.Lattices;

// A lattice over Element: two commutative, associative, idempotent operations Meet and Join linked by
// the absorption laws x ∧ (x ∨ y) = x and x ∨ (x ∧ y) = x. The order is derived from them: x ≤ y
// exactly when Meet(x, y) = x (equivalently Join(x, y) = y). These are the order-theoretic lattices
// under Algebra; the geometric lattice folder beside Arc/Mathematics/Lattices is unrelated.
/// <summary>A lattice: meet and join linked by absorption.</summary>
/// <typeparam name="Element">The lattice's value type.</typeparam>
public interface ILattice<Element>
{
    /// <summary>The greatest lower bound of two elements.</summary>
    /// <param name="left">One element.</param>
    /// <param name="right">The other element.</param>
    /// <returns>Their meet.</returns>
    static abstract Element Meet(Element left, Element right);

    /// <summary>The least upper bound of two elements.</summary>
    /// <param name="left">One element.</param>
    /// <param name="right">The other element.</param>
    /// <returns>Their join.</returns>
    static abstract Element Join(Element left, Element right);
}
