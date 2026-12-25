using System.Collections.Immutable;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

// A signature says how to make a new value of a type from given data and from earlier values of the same type. Each
// constructor is written as a Π chain that ends in the type's own name: zero : N and succ : Π(n : N). N for the naturals.
// The type may stand only where a value of it is handed over, alone or as the result of a function, and never where a
// function would ask for one. Under this rule the signature is a monotone map on types, and it has two fixed points:
// the least one, whose values are built up from nothing, and the greatest one, whose values can be taken apart forever.
/// <summary>A term that belongs to a fixed point of a signature.</summary>
/// <param name="Self">The name of the type within its own signature.</param>
/// <param name="Constructors">The constructors, each a Π chain that ends in the name of the type.</param>
public abstract record FixedPointTerm([Binds(nameof(Constructors))] string Self, ImmutableArray<DependentTerm> Constructors) : DependentTerm;

/// <summary>An inductive type: the least fixed point of a signature.</summary>
/// <param name="Self">The name of the type within its own signature.</param>
/// <param name="Constructors">The constructors, each a Π chain that ends in the name of the type.</param>
public sealed record InductiveType(string Self, ImmutableArray<DependentTerm> Constructors)
    : FixedPointTerm(Self, Constructors)
{
    /// <summary>One of the constructors, a function from its arguments to the type.</summary>
    /// <param name="index">The place of the constructor in the signature.</param>
    /// <returns>The constructor.</returns>
    public InductiveConstructor Constructor(int index) => new(Self, Constructors, index);

    /// <summary>The induction principle for families of types in one universe.</summary>
    /// <param name="level">The level of the universe that the family is in.</param>
    /// <returns>
    /// A function of the family, of one case for each constructor, and of a value. A case gets the arguments of its
    /// constructor and then the result for each argument that is itself of the type.
    /// </returns>
    public InductionPrinciple Induction(int level) => new(Self, Constructors, level);
}

/// <summary>A constructor of an inductive type.</summary>
/// <param name="Self">The name of the type within its own signature.</param>
/// <param name="Constructors">The constructors of the type.</param>
/// <param name="Index">Which of them this is.</param>
public sealed record InductiveConstructor(string Self, ImmutableArray<DependentTerm> Constructors, int Index)
    : FixedPointTerm(Self, Constructors);

/// <summary>The induction principle of an inductive type, which is also its rule for recursion.</summary>
/// <param name="Self">The name of the type within its own signature.</param>
/// <param name="Constructors">The constructors of the type.</param>
/// <param name="Level">The level of the universe that the family of types is in.</param>
public sealed record InductionPrinciple(string Self, ImmutableArray<DependentTerm> Constructors, int Level)
    : FixedPointTerm(Self, Constructors);

/// <summary>A coinductive type: the greatest fixed point of a signature with one constructor.</summary>
/// <param name="Self">The name of the type within its own signature.</param>
/// <param name="Constructors">The one constructor. A choice between several is an argument on which later ones depend.</param>
public sealed record CoinductiveType(string Self, ImmutableArray<DependentTerm> Constructors)
    : FixedPointTerm(Self, Constructors)
{
    /// <summary>What a value shows of one argument of the constructor.</summary>
    /// <param name="index">The place of the argument.</param>
    /// <returns>A function from the type to the argument.</returns>
    public CoinductiveObservation Observation(int index) => new(Self, Constructors, index);

    /// <summary>The rule that makes a value out of a state and the way that the state moves on.</summary>
    /// <param name="level">The level of the universe that the type of the states is in.</param>
    /// <returns>A function of the type of the states, of what each observation of a state is, and of a state.</returns>
    public CoinductiveUnfolding Unfolding(int level) => new(Self, Constructors, level);
}

/// <summary>An observation of a coinductive type.</summary>
/// <param name="Self">The name of the type within its own signature.</param>
/// <param name="Constructors">The one constructor of the type.</param>
/// <param name="Index">Which argument of it is observed.</param>
public sealed record CoinductiveObservation(string Self, ImmutableArray<DependentTerm> Constructors, int Index)
    : FixedPointTerm(Self, Constructors);

/// <summary>The rule that unfolds a state into a value of a coinductive type.</summary>
/// <param name="Self">The name of the type within its own signature.</param>
/// <param name="Constructors">The one constructor of the type.</param>
/// <param name="Level">The level of the universe that the type of the states is in.</param>
public sealed record CoinductiveUnfolding(string Self, ImmutableArray<DependentTerm> Constructors, int Level)
    : FixedPointTerm(Self, Constructors);
