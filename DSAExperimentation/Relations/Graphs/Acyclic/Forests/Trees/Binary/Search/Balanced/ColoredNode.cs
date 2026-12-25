namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

/// <summary>A node of a left-leaning red-black tree: the color of the link that leads to it.</summary>
/// <typeparam name="TSelf">The node class itself.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
/// <param name="value">The value the node holds.</param>
internal abstract class ColoredNode<TSelf, TValue>(TValue value) : BinaryNode<TSelf, TValue>(value)
    where TSelf : ColoredNode<TSelf, TValue>
{
    // A new node hangs from a red link, which leaves every black height as it was.
    /// <summary>Gets or sets whether the link to this node is red.</summary>
    public bool IsRed { get; set; } = true;
}
