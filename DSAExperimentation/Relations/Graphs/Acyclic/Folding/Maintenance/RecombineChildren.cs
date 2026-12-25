using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

/// <summary>Repairs a vertex by combining all of its children again, which works for any fold.</summary>
/// <typeparam name="TResult">The result of a vertex.</typeparam>
/// <typeparam name="TAlgebra">What a vertex makes of the results of its children.</typeparam>
/// <param name="algebra">The algebra.</param>
public sealed class RecombineChildren<TResult, TAlgebra>(TAlgebra algebra) : IVertexRepair<TResult>
    where TAlgebra : struct, IFoldAlgebra<int, TResult>
{
    /// <summary>Gets the default value, which is never read: a vertex is combined before anything is made of it.</summary>
    public TResult Unset => default!;

    /// <inheritdoc/>
    public void RowChanged(int vertex, int start, RowResults<TResult> removed, RowResults<TResult> added)
    {
    }

    /// <inheritdoc/>
    public void ChildChanged(int vertex, int slot, TResult before, TResult after)
    {
    }

    /// <inheritdoc/>
    public void Refresh(int vertex)
    {
    }

    /// <inheritdoc/>
    public TResult Repair(int vertex, TResult before, RowResults<TResult> children)
    {
        var results = new TResult[children.Count];

        for (var slot = 0; slot < results.Length; slot++)
        {
            results[slot] = children.Get(slot);
        }

        return algebra.Combine(vertex, results);
    }
}
