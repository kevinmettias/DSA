namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The review's search-tree discussion (the architecture review of 2026-12-04) asks for rotations as
// the shared primitive every balancing configuration reuses, and observes that "a shared rotation or
// search primitive may be the correct level of reuse". A rotation needs exactly two positional links
// and nothing else, so this contract states that much: a node class whose left and right children can
// be read and replaced. A plain binary tree node, a search-tree node carrying a key, a treap node
// carrying a priority - all can rotate through the one primitive without sharing a node layout.
/// <summary>The two positional links a binary-tree rotation rewires, on any node class.</summary>
/// <typeparam name="TNode">The node class itself.</typeparam>
public interface IBinaryChildLinks<TNode>
    where TNode : class
{
    /// <summary>Gets or sets the left child, or null when there is none.</summary>
    TNode? Left { get; set; }

    /// <summary>Gets or sets the right child, or null when there is none.</summary>
    TNode? Right { get; set; }
}
