namespace DSAExperimentation.DataStructures.Sequences.Linked;

// One member of a SkipList and its tower: Next[k] is the following node in lane k, null at the lane's end.
// The tower's height is fixed when the member is inserted.
/// <summary>A skip-list node: a member and its successor in each lane it stands in.</summary>
/// <typeparam name="TValue">The member type.</typeparam>
/// <param name="value">The member.</param>
/// <param name="height">How many lanes the node stands in, at least 1.</param>
internal sealed class SkipListNode<TValue>(TValue value, int height)
{
    /// <summary>The member.</summary>
    public TValue Value { get; } = value;

    /// <summary>The following node in each lane, from the base list up.</summary>
    public SkipListNode<TValue>?[] Next { get; } = new SkipListNode<TValue>?[height];
}
