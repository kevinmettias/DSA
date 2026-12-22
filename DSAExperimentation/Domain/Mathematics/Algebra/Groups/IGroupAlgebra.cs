namespace DSAExperimentation.Domain.Mathematics.Algebra.Groups;

// The group algebra K[G] over a field witness and a finite group G: linear combinations of group
// elements with multiplication extending the group multiplication bilinearly. The contract marker
// names the construction; SymmetricGroupThreeAlgebra below is the noncommutative IRing witness for
// S_3, and its units include the embedded group basis, so a representation is a module over it.
/// <summary>The group algebra of a finite group over a field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
/// <typeparam name="TGroup">The group witness.</typeparam>
public interface IGroupAlgebra<TField, TGroup>
    where TField : struct
    where TGroup : struct;
