namespace DSAExperimentation.Domain.Mathematics.Relation;

// A distributive lattice whose Meet has a right adjoint: Implies(y, z) is the greatest x with
// Meet(x, y) ≤ z, so x ∧ y ≤ z exactly when x ≤ (y ⇒ z) for the order derived from Meet. It adds
// Implies to IDistributiveLattice and no other member.
// algebra-dimension: a Heyting algebra is the intuitionistic variant of the Boolean reading —
// implication in place of an involutive complement; the algebraic reading is a residuated lattice.
/// <summary>A distributive lattice with an implication that is right-adjoint to Meet.</summary>
/// <typeparam name="Element">The Heyting algebra's value type.</typeparam>
public interface IHeytingAlgebra<Element> : IDistributiveLattice<Element>
{
    /// <summary>The right adjoint of Meet by the antecedent: x ∧ y ≤ z exactly when x ≤ (y ⇒ z).</summary>
    /// <param name="antecedent">The element on the left of the implication.</param>
    /// <param name="consequent">The element on the right of the implication.</param>
    /// <returns>The implication antecedent ⇒ consequent.</returns>
    static abstract Element Implies(Element antecedent, Element consequent);
}
