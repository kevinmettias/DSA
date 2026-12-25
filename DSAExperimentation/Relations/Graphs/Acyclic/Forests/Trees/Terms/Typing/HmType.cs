using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

/// <summary>A type in the Hindley-Milner system.</summary>
[TermFamily]
public abstract partial record HmType;

/// <summary>A unification type variable.</summary>
/// <param name="Id">The variable identity.</param>
public sealed record HmVariable([Occurrence] int Id) : HmType;

/// <summary>A ground type constant.</summary>
/// <param name="Name">The constant name.</param>
public sealed record HmConstant(string Name) : HmType;

/// <summary>A function type.</summary>
/// <param name="From">The argument type.</param>
/// <param name="To">The result type.</param>
public sealed record HmFunction(HmType From, HmType To) : HmType;
