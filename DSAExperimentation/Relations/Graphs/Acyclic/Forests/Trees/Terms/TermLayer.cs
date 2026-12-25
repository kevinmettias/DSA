using System.Collections.Immutable;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// What one step of an unfolding gives: the node on top, still without its parts, and for each part the seed it grows from.
/// <summary>One node of a term that is being grown, with a seed in the place of each part.</summary>
/// <typeparam name="TTerm">The family of terms.</typeparam>
/// <typeparam name="TSeed">What a part grows from.</typeparam>
/// <param name="Top">The node. Its own parts are replaced by those that the seeds grow into, unless there are no seeds.</param>
/// <param name="Seeds">The seeds of the parts in order, or none when the node is finished as it is.</param>
public readonly record struct TermLayer<TTerm, TSeed>(TTerm Top, ImmutableArray<TSeed> Seeds)
    where TTerm : class, ITerm<TTerm>;
