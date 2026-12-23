namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A finite first-order or monadic-second-order formula AST.</summary>
public abstract record FiniteFormula;

/// <summary>An atomic edge relation E(left, right).</summary>
/// <param name="Left">The left variable name.</param>
/// <param name="Right">The right variable name.</param>
public sealed record FiniteEdgeFormula(string Left, string Right) : FiniteFormula;

/// <summary>Set membership X(variable) for a monadic set variable.</summary>
/// <param name="SetName">The set variable name.</param>
/// <param name="Variable">The element variable name.</param>
public sealed record FiniteMemberFormula(string SetName, string Variable) : FiniteFormula;

/// <summary>Variable equality.</summary>
/// <param name="Left">The left variable name.</param>
/// <param name="Right">The right variable name.</param>
public sealed record FiniteEqualFormula(string Left, string Right) : FiniteFormula;

/// <summary>Logical negation.</summary>
/// <param name="Inner">The negated formula.</param>
public sealed record FiniteNotFormula(FiniteFormula Inner) : FiniteFormula;

/// <summary>Logical conjunction.</summary>
/// <param name="Left">The left conjunct.</param>
/// <param name="Right">The right conjunct.</param>
public sealed record FiniteAndFormula(FiniteFormula Left, FiniteFormula Right) : FiniteFormula;

/// <summary>Logical disjunction.</summary>
/// <param name="Left">The left disjunct.</param>
/// <param name="Right">The right disjunct.</param>
public sealed record FiniteOrFormula(FiniteFormula Left, FiniteFormula Right) : FiniteFormula;

/// <summary>Existential first-order quantification.</summary>
/// <param name="Variable">The bound variable name.</param>
/// <param name="Body">The formula body.</param>
public sealed record FiniteExistsFormula(string Variable, FiniteFormula Body) : FiniteFormula;

/// <summary>Universal first-order quantification.</summary>
/// <param name="Variable">The bound variable name.</param>
/// <param name="Body">The formula body.</param>
public sealed record FiniteForallFormula(string Variable, FiniteFormula Body) : FiniteFormula;

/// <summary>Existential monadic second-order quantification over subsets.</summary>
/// <param name="SetName">The bound set variable name.</param>
/// <param name="Body">The formula body.</param>
public sealed record FiniteExistsSetFormula(string SetName, FiniteFormula Body) : FiniteFormula;

/// <summary>Universal monadic second-order quantification over subsets.</summary>
/// <param name="SetName">The bound set variable name.</param>
/// <param name="Body">The formula body.</param>
public sealed record FiniteForallSetFormula(string SetName, FiniteFormula Body) : FiniteFormula;
