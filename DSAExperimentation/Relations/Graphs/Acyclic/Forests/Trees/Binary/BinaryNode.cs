namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// What every node of a binary tree is before anything is kept in it: a value and two children of its own kind. A height, a
// color, a priority or a size is what a configuration adds, and a class that adds one derives from this. The members are
// the class's own and not an interface's, so a loop written once over every kind of node reads the fields themselves.
/// <summary>A value with an optional left and right child of the node's own kind.</summary>
/// <typeparam name="TSelf">The node class itself.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
/// <param name="value">The value the node starts with.</param>
public abstract class BinaryNode<TSelf, TValue>(TValue value) : IBinaryChildLinks<TSelf>
    where TSelf : BinaryNode<TSelf, TValue>
{
    /// <summary>Gets the value this node holds. A tree that moves values between its nodes replaces it.</summary>
    public TValue Value { get; internal set; } = value;

    /// <summary>Gets or sets the left child, or null when there is none.</summary>
    public TSelf? Left { get; set; }

    /// <summary>Gets or sets the right child, or null when there is none.</summary>
    public TSelf? Right { get; set; }
}
