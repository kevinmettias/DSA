using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Graphs;

// Sequential access to one node's children (program B; the review of cc92615f, item 2): each child once,
// in the view's own order, by advancing - the access a hash map, a linked list or a computed neighbourhood
// gives naturally. IChildren's indexed Get promises no cost, and for some views a fetch by index is a walk:
// a hashed trie node finds its child of rank r by walking its map, so an indexed sweep of k children
// examines O(k^2) entries where one pass examines k. A cursor may be a ref struct - the hashed trie's
// rides on HashMap's live view - so it lives no longer than the sweep that made it.
/// <summary>Advances through one node's children, each once, in its view's order.</summary>
/// <typeparam name="TNode">The child type.</typeparam>
public interface IChildCursor<TNode>
{
    /// <summary>Moves to the next child.</summary>
    /// <param name="child">The child moved to, when one remains.</param>
    /// <returns>True while a child remains; false once every child has been given.</returns>
    bool TryNext([MaybeNullWhen(false)] out TNode child);
}
