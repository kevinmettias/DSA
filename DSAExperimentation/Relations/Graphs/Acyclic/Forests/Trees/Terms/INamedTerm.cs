using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// What a fold needs to know about names, beside the parts. Without it a fold would call x free in λx. x. A node stands
// for a name, or binds one over some of its parts, or does neither. No family here has a node that binds two names.
/// <summary>A node of a term in which names stand for terms and may be bound.</summary>
/// <typeparam name="TSelf">The family of terms the node belongs to.</typeparam>
/// <typeparam name="TName">The type of the names.</typeparam>
public interface INamedTerm<TSelf, TName> : ITerm<TSelf>
    where TSelf : class, INamedTerm<TSelf, TName>
    where TName : notnull
{
    /// <summary>Reads the name the node stands for.</summary>
    /// <param name="name">The name, when the node is an occurrence of one.</param>
    /// <returns>True when the node is an occurrence of a name.</returns>
    bool TryGetOccurrence([MaybeNullWhen(false)] out TName name);

    /// <summary>Reads the name the node binds.</summary>
    /// <param name="name">The name, when the node binds one.</param>
    /// <returns>True when the node binds a name.</returns>
    bool TryGetBinder([MaybeNullWhen(false)] out TName name);

    /// <summary>Whether the name the node binds is bound in one of its parts.</summary>
    /// <param name="index">The place of the part.</param>
    /// <returns>True when an occurrence of the name in that part belongs to this node.</returns>
    bool BindsIn(int index);

    /// <summary>Makes the same node with another name for its binder. The parts stay as they are.</summary>
    /// <param name="name">The new name.</param>
    /// <returns>The node that binds the new name.</returns>
    TSelf WithBinder(TName name);

    /// <summary>The term that stands for a name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>An occurrence of the name.</returns>
    static abstract TSelf Occurrence(TName name);

    /// <summary>A name near a given one that is not taken. Only a family with a node that binds a name needs one.</summary>
    /// <param name="name">The name to stay near to.</param>
    /// <param name="taken">The names that may not be chosen.</param>
    /// <returns>The name itself when it is not taken, and otherwise a new one.</returns>
    static virtual TName Fresh(TName name, IReadOnlySet<TName> taken) =>
        throw new NotSupportedException("No node of this family binds a name.");
}
