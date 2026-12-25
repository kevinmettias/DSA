namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

/// <summary>A Hindley-Milner term.</summary>
public abstract record HmTerm;

/// <summary>A term variable.</summary>
/// <param name="Name">The variable name.</param>
public sealed record HmVar(string Name) : HmTerm;

/// <summary>A lambda abstraction.</summary>
/// <param name="Parameter">The parameter name.</param>
/// <param name="Body">The body term.</param>
public sealed record HmLambda(string Parameter, HmTerm Body) : HmTerm;

/// <summary>An application.</summary>
/// <param name="Function">The function term.</param>
/// <param name="Argument">The argument term.</param>
public sealed record HmApply(HmTerm Function, HmTerm Argument) : HmTerm;

/// <summary>A let binding with let-polymorphism.</summary>
/// <param name="Name">The bound name.</param>
/// <param name="Value">The bound expression.</param>
/// <param name="Body">The body term.</param>
public sealed record HmLet(string Name, HmTerm Value, HmTerm Body) : HmTerm;
