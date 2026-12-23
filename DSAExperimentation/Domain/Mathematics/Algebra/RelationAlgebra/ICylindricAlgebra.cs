using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

/// <summary>A cylindric algebra: a U2 Boolean algebra with existential quantifiers.</summary>
/// <typeparam name="TElement">The algebra element type.</typeparam>
public interface ICylindricAlgebra<TElement> : IBooleanAlgebra<TElement>
{
    /// <summary>Projects an element along the given variable/coordinate.</summary>
    /// <param name="variable">The coordinate index.</param>
    /// <param name="value">The element.</param>
    /// <returns>The existential projection.</returns>
    static abstract TElement Exists(int variable, TElement value);
}
