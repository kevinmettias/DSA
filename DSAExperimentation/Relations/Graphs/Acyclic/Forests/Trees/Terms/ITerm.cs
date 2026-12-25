namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// C# cannot take "any container" as a type parameter, so one fold cannot be written over every family of formulas by
// naming the family. It can be written over this contract, which says of one node what a family's declaration already
// says: how many parts it has, which they are, and how to make the same node from other parts. A family marked
// TermFamily gets its answers from the generator; Term, whose nodes are not cases of a closed family, gives its own.
//
// Terms are immutable, so a node's parts exist before it does and no term contains itself. That is what makes every
// term a tree when it is walked by position, although two positions may hold one object.
/// <summary>A node of a term, seen as a label and its parts in order.</summary>
/// <typeparam name="TSelf">The family of terms the node and its parts belong to.</typeparam>
public interface ITerm<TSelf>
    where TSelf : class, ITerm<TSelf>
{
    /// <summary>How many parts of the same family the node has.</summary>
    int PartCount { get; }

    /// <summary>Returns one part, counted in the order in which the node declares them.</summary>
    /// <param name="index">The place of the part, from 0 to <see cref="PartCount"/> - 1.</param>
    /// <returns>The part.</returns>
    TSelf Part(int index);

    /// <summary>Makes the same node with other parts.</summary>
    /// <param name="parts">The new parts, as many as the node has and in the same order.</param>
    /// <returns>The node with those parts and with everything else as it was.</returns>
    TSelf WithParts(ReadOnlySpan<TSelf> parts);

    /// <summary>Whether another node is the same but for its parts and the names it binds or stands for.</summary>
    /// <param name="other">The other node.</param>
    /// <returns>True when both are one case with equal constants and equally many parts.</returns>
    bool HasSameLabel(TSelf other);
}
