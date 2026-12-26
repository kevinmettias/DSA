using System.Buffers;
using System.Runtime.CompilerServices;

namespace DSAExperimentation.Relations.Graphs.Folding;

// A fold and the one that helps it as one fold, whose results are pairs. It is an algebra like any other, so everything that
// evaluates one evaluates this: by recursion or without it, over a graph that is no tree, or kept up to date after a change.
//
// A plain struct, not a readonly one: calling an algebra's members through a readonly
// field of a generic struct type makes a defensive copy on every Combine.
//
// Each algebra needs its own children as a contiguous span, and the pairs interleave them, so
// Combine must unzip into two buffers. Those are rented from the shared array pool and handed
// back after both Combines return - an algebra's Combine is pure and never keeps the span past
// its call (the contract FoldStack already relies on) - so the pair allocates no more per
// node than its two algebras do. A leaf needs no buffer at all. A Combine that throws leaves its
// buffers unreturned, which the pool tolerates, so there is no try/finally on the hot path.
/// <summary>A fold algebra that runs a fold together with the one it needs the results of, and pairs their results.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="THelp">The result of the fold that helps.</typeparam>
/// <typeparam name="TResult">The result of the fold that is helped.</typeparam>
/// <typeparam name="THelper">The fold that helps.</typeparam>
/// <typeparam name="TAssisted">The fold that is helped.</typeparam>
/// <param name="helper">The fold that helps.</param>
/// <param name="assisted">The fold that is helped.</param>
public struct AssistedFoldAlgebra<TVertex, THelp, TResult, THelper, TAssisted>(THelper helper, TAssisted assisted)
    : IFoldAlgebra<TVertex, (THelp Help, TResult Result)>
    where THelper : struct, IFoldAlgebra<TVertex, THelp>
    where TAssisted : struct, IAssistedFoldAlgebra<TVertex, THelp, TResult>
{
    private THelper _helper = helper;
    private TAssisted _assisted = assisted;

    /// <inheritdoc/>
    public (THelp Help, TResult Result) Empty => (_helper.Empty, _assisted.Empty);

    /// <inheritdoc/>
    public (THelp Help, TResult Result) Combine(TVertex node, ReadOnlySpan<(THelp Help, TResult Result)> children)
    {
        if (children.IsEmpty)
        {
            return Combine(node, [], []);
        }

        var helps = ArrayPool<THelp>.Shared.Rent(children.Length);
        var results = ArrayPool<TResult>.Shared.Rent(children.Length);

        for (var i = 0; i < children.Length; i++)
        {
            (helps[i], results[i]) = children[i];
        }

        var combined = Combine(node, helps.AsSpan(0, children.Length), results.AsSpan(0, children.Length));

        // Cleared only when the results hold references, so the pool keeps no node or result alive.
        ArrayPool<THelp>.Shared.Return(helps, RuntimeHelpers.IsReferenceOrContainsReferences<THelp>());
        ArrayPool<TResult>.Shared.Return(results, RuntimeHelpers.IsReferenceOrContainsReferences<TResult>());

        return combined;
    }

    private (THelp Help, TResult Result) Combine(TVertex node, ReadOnlySpan<THelp> helps, ReadOnlySpan<TResult> results)
    {
        var help = _helper.Combine(node, helps);

        return (help, _assisted.Combine(node, help, helps, results));
    }
}
