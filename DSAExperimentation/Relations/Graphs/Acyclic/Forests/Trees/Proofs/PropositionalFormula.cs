namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>An implicational propositional formula.</summary>
public abstract record PropositionalFormula;

/// <summary>An atomic proposition.</summary>
/// <param name="Name">The atom name.</param>
public sealed record PropositionalAtom(string Name) : PropositionalFormula;

/// <summary>A material implication.</summary>
/// <param name="Left">The antecedent.</param>
/// <param name="Right">The consequent.</param>
public sealed record PropositionalImplies(PropositionalFormula Left, PropositionalFormula Right) : PropositionalFormula;
