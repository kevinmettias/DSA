namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>A small linear/substructural formula language.</summary>
public abstract record LinearFormula;

/// <summary>An atomic proposition resource.</summary>
/// <param name="Name">The proposition name.</param>
public sealed record LinearAtom(string Name) : LinearFormula;

/// <summary>A tensor conjunction of resources.</summary>
/// <param name="Left">The left factor.</param>
/// <param name="Right">The right factor.</param>
public sealed record TensorFormula(LinearFormula Left, LinearFormula Right) : LinearFormula;

/// <summary>Linear implication.</summary>
/// <param name="Antecedent">The consumed antecedent.</param>
/// <param name="Consequent">The produced consequent.</param>
public sealed record LollipopFormula(LinearFormula Antecedent, LinearFormula Consequent) : LinearFormula;
