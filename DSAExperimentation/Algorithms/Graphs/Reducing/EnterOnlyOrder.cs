namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// What the orders with no moment at which a subtree is finished share: they raise Enter alone, so an
// algebra whose answer comes from Exit would get its seed back, which reads as an answer. Each such order
// asks here once per entry, before the walk, and refuses. NeedsExit is a member rather than a constraint
// because C# has no constraint for "leaves this member at its default".
/// <summary>The check an order that raises Enter alone makes before it walks.</summary>
internal static class EnterOnlyOrder
{
    private const string NeedsExitMessage =
        "The reduce's algebra needs Exit, and this order raises Enter alone, so its answer would be wrong. Use a depth-first order.";

    /// <summary>Refuses an algebra whose answer depends on Exit.</summary>
    /// <exception cref="NotSupportedException">The algebra says it needs Exit.</exception>
    internal static void Admit<TNode, TState, TAlgebra>()
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
    {
        if (TAlgebra.NeedsExit)
        {
            throw new NotSupportedException(NeedsExitMessage);
        }
    }
}
