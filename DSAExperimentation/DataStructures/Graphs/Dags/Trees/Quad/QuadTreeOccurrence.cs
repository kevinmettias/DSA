namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Quad;

// The occurrence representation of a quad tree (program B's first item, option (c); the review of
// cc92615f): a vertex is a node at a position, and its identity is the position. Of the review's three
// readings of a quad tree this is the first, the tree of occurrences: a subtree hung in two quadrants -
// equal by value, or the very same object, as a compressed quad tree shares it - is two vertices, at two
// paths, where structural identity on QuadTreeNode makes equal subtrees one vertex (the compressed DAG)
// and reference identity makes one object one vertex. So a graph-tier walk over occurrences enters what
// the tree tier enters, whatever the tree shares.
//
// Equality is the path's alone. Within one tree a path names one node, so comparing the nodes too would
// add nothing but a structural comparison of whole subtrees; two occurrences compare as positions, as two
// int vertices do. Hashed property storage under the vertex type's own equality (StructuralIdentity, or
// the one-argument forms) therefore keeps occurrence identity with no witness of its own.
/// <summary>A quad tree node at a position: a vertex of the tree of occurrences, identified by its path.</summary>
public readonly struct QuadTreeOccurrence : IEquatable<QuadTreeOccurrence>
{
    /// <summary>Makes an occurrence of a node at a path.</summary>
    /// <param name="node">The node found at the path.</param>
    /// <param name="path">Where it is found.</param>
    public QuadTreeOccurrence(QuadTreeNode node, QuadTreePath path)
    {
        ArgumentNullException.ThrowIfNull(node);

        Node = node;
        Path = path;
    }

    /// <summary>Gets the node found at the path.</summary>
    public QuadTreeNode Node { get; }

    /// <summary>Gets where the node is found: the occurrence's identity.</summary>
    public QuadTreePath Path { get; }

    /// <summary>Tells whether two occurrences are equal.</summary>
    /// <param name="left">One occurrence.</param>
    /// <param name="right">The other.</param>
    /// <returns>True when both sit at the same path.</returns>
    public static bool operator ==(QuadTreeOccurrence left, QuadTreeOccurrence right) => left.Equals(right);

    /// <summary>Tells whether two occurrences differ.</summary>
    /// <param name="left">One occurrence.</param>
    /// <param name="right">The other.</param>
    /// <returns>True when they sit at different paths.</returns>
    public static bool operator !=(QuadTreeOccurrence left, QuadTreeOccurrence right) => !left.Equals(right);

    /// <summary>The root of a tree as an occurrence, at the root's path.</summary>
    /// <param name="root">The tree's root node.</param>
    /// <returns>The root occurrence.</returns>
    public static QuadTreeOccurrence RootOf(QuadTreeNode root) => new(root, QuadTreePath.Root);

    /// <inheritdoc/>
    public bool Equals(QuadTreeOccurrence other) => Path == other.Path;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is QuadTreeOccurrence other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Path.GetHashCode();
}
