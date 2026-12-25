namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

/// <summary>A node of a treap: the priority that decides which of two nodes stands above the other.</summary>
/// <typeparam name="TSelf">The node class itself.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
/// <param name="value">The value the node holds.</param>
internal abstract class PriorityNode<TSelf, TValue>(TValue value) : BinaryNode<TSelf, TValue>(value)
    where TSelf : PriorityNode<TSelf, TValue>
{
    /// <summary>Gets or sets the priority, the smaller of two standing above.</summary>
    public int Priority { get; set; }
}
