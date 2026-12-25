namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

// A vertex hears of each change below it before it is repaired: a run of its slots got other children, a child's result came
// out different, or something of its own changed. What it does with the news is the strategy. It may ignore it and combine
// all of its children again, keep only the sum of the differences, or keep the children's results in a tree of its own.
//
// Law: a repair gives what the algebra makes of the results the children have at that moment.
/// <summary>How the result of one vertex is brought up to date when something it is made from has changed.</summary>
/// <typeparam name="TResult">The result of a vertex.</typeparam>
public interface IVertexRepair<TResult>
{
    /// <summary>Gets the result kept for a vertex that has not been repaired yet.</summary>
    TResult Unset { get; }

    /// <summary>Hears that a run of a vertex's slots has other children.</summary>
    /// <param name="vertex">The vertex. One that was not heard of before is new.</param>
    /// <param name="start">The first slot of the run.</param>
    /// <param name="removed">The results kept for the children that went.</param>
    /// <param name="added">The results kept for the children that came.</param>
    void RowChanged(int vertex, int start, RowResults<TResult> removed, RowResults<TResult> added);

    /// <summary>Hears that the result of a child came out different.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="slot">The slot of the child; a child in two slots is told of twice.</param>
    /// <param name="before">The result the child had.</param>
    /// <param name="after">The result it has now.</param>
    void ChildChanged(int vertex, int slot, TResult before, TResult after);

    /// <summary>Hears that something of the vertex's own changed.</summary>
    /// <param name="vertex">The vertex.</param>
    void Refresh(int vertex);

    /// <summary>Computes the result of a vertex from all it has heard since the last time.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="before">The result kept for it.</param>
    /// <param name="children">The results of its children, all of them up to date.</param>
    /// <returns>Its result now.</returns>
    TResult Repair(int vertex, TResult before, RowResults<TResult> children);
}
