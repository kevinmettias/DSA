namespace DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

// Algebraic logic over finite carriers: a relation algebra with identity, composition, converse
// and Boolean operations; a cylindric algebra adding existential quantifiers to U2's Boolean
// algebra; and the finite Lindenbaum-Tarski truth-table quotient (a U16-style quotient of formulas
// by logical equivalence). Stone duality and first-order validity remain documented relationships.
/// <summary>A relation algebra on a finite carrier type.</summary>
/// <typeparam name="TRelation">The relation representation.</typeparam>
public interface IRelationAlgebra<TRelation>
{
    /// <summary>The identity (diagonal) relation.</summary>
    static abstract TRelation Identity { get; }

    /// <summary>Composes two relations.</summary>
    /// <param name="left">The first relation.</param>
    /// <param name="right">The second relation.</param>
    /// <returns>The relational composition.</returns>
    static abstract TRelation Compose(TRelation left, TRelation right);

    /// <summary>The converse relation.</summary>
    /// <param name="value">The relation.</param>
    /// <returns>The transpose relation.</returns>
    static abstract TRelation Converse(TRelation value);

    /// <summary>The relational union.</summary>
    /// <param name="left">One relation.</param>
    /// <param name="right">The other relation.</param>
    /// <returns>Their union.</returns>
    static abstract TRelation Union(TRelation left, TRelation right);

    /// <summary>The relational intersection.</summary>
    /// <param name="left">One relation.</param>
    /// <param name="right">The other relation.</param>
    /// <returns>Their intersection.</returns>
    static abstract TRelation Intersect(TRelation left, TRelation right);

    /// <summary>The relational complement.</summary>
    /// <param name="value">The relation.</param>
    /// <returns>The complement relation.</returns>
    static abstract TRelation Complement(TRelation value);
}
