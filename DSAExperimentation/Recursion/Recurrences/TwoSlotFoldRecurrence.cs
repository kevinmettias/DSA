using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Recursion.Recurrences;

// Not written by hand: dotnet run --project DSAExperimentation.Learning -- specialize
//
// It is what FoldRecurrence does at a vertex with two places for children, after each way they can be taken. The list
// of the children is gone, with the loop over it and the array for the results. The general fold looks 5 times
// whether a place is taken; 2 of those are different questions, and those are asked here.
//
// The algebra is any, and the recursion is handed in as before, so this can stand wherever the general recurrence can:
// under Memoizer for a graph with shared vertices, in one layer of a LayeredRecurrence, or handed to itself for a tree.
/// <summary>The fold over the two places of a vertex, as a recurrence over the vertices.</summary>
/// <typeparam name="TSource">Finds the places of a vertex.</typeparam>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSlots">The places of one vertex.</typeparam>
/// <typeparam name="TAlgebra">How a vertex's result follows from its children's results.</typeparam>
/// <typeparam name="TResult">The result type.</typeparam>
/// <param name="source">Finds the places of a vertex.</param>
/// <param name="algebra">The algebra.</param>
public sealed class TwoSlotFoldRecurrence<TSource, TVertex, TSlots, TAlgebra, TResult>(TSource source, TAlgebra algebra)
    : IRecurrence<TVertex, TResult>
    where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
    where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
{
    /// <inheritdoc/>
    public TResult Replay(TVertex state, IRecurrence<TVertex, TResult> rest)
    {
        var slots = source.SlotsOf(state);

        if (slots.HasChildIn(BinaryChildSlot.Left))
        {
            var left = rest.Replay(slots.ChildIn(BinaryChildSlot.Left)!, rest);

            if (slots.HasChildIn(BinaryChildSlot.Right))
            {
                var right = rest.Replay(slots.ChildIn(BinaryChildSlot.Right)!, rest);

                return algebra.Combine(state, [left, right]);
            }

            return algebra.Combine(state, [left]);
        }

        if (slots.HasChildIn(BinaryChildSlot.Right))
        {
            var right = rest.Replay(slots.ChildIn(BinaryChildSlot.Right)!, rest);

            return algebra.Combine(state, [right]);
        }

        return algebra.Combine(state, []);
    }
}
