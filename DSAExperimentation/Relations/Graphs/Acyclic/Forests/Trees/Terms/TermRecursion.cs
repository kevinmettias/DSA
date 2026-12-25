using System.Collections.Immutable;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Cursors;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// The recursions over a term, written once over ITerm. Each is the library's tree fold on explicit frames, so the depth of
// a term is limited by memory and not by the call stack. Growing is a fold too: its tree has the layers for vertices, a
// layer's children are the layers its seeds give, and combining a layer puts the finished parts in their places.
/// <summary>Taking terms apart and growing them, without recursion on the call stack.</summary>
public static class TermRecursion
{
    /// <summary>Folds a term from its leaves up.</summary>
    /// <param name="term">The term.</param>
    /// <param name="algebra">What a node comes to, given what its parts came to.</param>
    /// <returns>What the whole term comes to.</returns>
    public static TResult Fold<TTerm, TAlgebra, TResult>(TTerm term, TAlgebra algebra)
        where TTerm : class, ITerm<TTerm>
        where TAlgebra : struct, IFoldAlgebra<TTerm, TResult>
    {
        ArgumentNullException.ThrowIfNull(term);
        return TreeFold.FoldByCursor<TermTree<TTerm>, TTerm, TermParts<TTerm>, IndexedFrameCursor<TTerm, TermTree<TTerm>, TermParts<TTerm>>, TAlgebra, TResult>(
            default, term, algebra);
    }

    /// <summary>Grows a term from a seed, from the top down.</summary>
    /// <param name="seed">What the whole term grows from.</param>
    /// <param name="grow">The top node a seed gives, with the seeds of its parts. It is called once for each seed.</param>
    /// <returns>The term. Growing ends when no seed is left, and never when each one gives another.</returns>
    public static TTerm Unfold<TTerm, TSeed>(TSeed seed, Func<TSeed, TermLayer<TTerm, TSeed>> grow)
        where TTerm : class, ITerm<TTerm>
    {
        ArgumentNullException.ThrowIfNull(grow);
        return TreeFold.FoldByCursor<Growth<TTerm, TSeed>, TermLayer<TTerm, TSeed>, Layers<TTerm, TSeed>, IndexedFrameCursor<TermLayer<TTerm, TSeed>, Growth<TTerm, TSeed>, Layers<TTerm, TSeed>>, Completion<TTerm, TSeed>, TTerm>(
            new(grow), grow(seed), default);
    }

    /// <summary>The layer that leaves a node as it is and goes on with each of its parts.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The node with its own parts for seeds.</returns>
    public static TermLayer<TTerm, TTerm> Open<TTerm>(TTerm node)
        where TTerm : class, ITerm<TTerm>
    {
        ArgumentNullException.ThrowIfNull(node);
        var parts = ImmutableArray.CreateBuilder<TTerm>(node.PartCount);
        for (var index = 0; index < node.PartCount; index++)
        {
            parts.Add(node.Part(index));
        }

        return new(node, parts.MoveToImmutable());
    }

    /// <summary>The layer that ends the growth with a finished term.</summary>
    /// <param name="term">The finished term.</param>
    /// <returns>The term without seeds.</returns>
    public static TermLayer<TTerm, TTerm> Finished<TTerm>(TTerm term)
        where TTerm : class, ITerm<TTerm> => new(term, []);

    private readonly struct Growth<TTerm, TSeed>(Func<TSeed, TermLayer<TTerm, TSeed>> grow)
        : ITreeSuccessors<TermLayer<TTerm, TSeed>, Layers<TTerm, TSeed>>
        where TTerm : class, ITerm<TTerm>
    {
        public Layers<TTerm, TSeed> Successors(TermLayer<TTerm, TSeed> vertex) => new(vertex.Seeds, grow);
    }

    private readonly struct Layers<TTerm, TSeed>(ImmutableArray<TSeed> seeds, Func<TSeed, TermLayer<TTerm, TSeed>> grow)
        : IChildren<TermLayer<TTerm, TSeed>>
        where TTerm : class, ITerm<TTerm>
    {
        public int Count => seeds.Length;

        public TermLayer<TTerm, TSeed> Get(int index) => grow(seeds[index]);
    }

    private readonly struct Completion<TTerm, TSeed> : IFoldAlgebra<TermLayer<TTerm, TSeed>, TTerm>
        where TTerm : class, ITerm<TTerm>
    {
        public TTerm Empty => null!;

        public TTerm Combine(TermLayer<TTerm, TSeed> node, ReadOnlySpan<TTerm> children) =>
            children.IsEmpty ? node.Top : node.Top.WithParts(children);
    }
}
