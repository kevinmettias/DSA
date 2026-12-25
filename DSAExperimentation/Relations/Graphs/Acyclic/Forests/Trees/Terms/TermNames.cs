using System.Collections.Immutable;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Cursors;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// Free names, replacing a name, and equality that ignores what bound names are called, once for every family that says
// which node binds a name and over which parts.
//
// Replacing goes down once, with everything there is to replace at that place: at first the one name, and below a binder
// that had to be renamed its old name too. Two things are needed at each node, both of them questions about free names:
// whether anything to replace occurs below it, for otherwise the part is kept as the object it is, and whether the name it
// binds is free in something that will be put below it, for then it takes a new name. So the free names of every node are
// found first, in one fold.
/// <summary>Free names, substitution and equality up to bound names, for every family of terms with names.</summary>
public static class TermNames
{
    /// <summary>Finds the names that occur in a term outside every node that binds them.</summary>
    /// <param name="term">The term.</param>
    /// <returns>The free names.</returns>
    public static ImmutableHashSet<TName> Free<TTerm, TName>(TTerm term)
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull => TermRecursion.Fold<TTerm, FreeNames<TTerm, TName>, ImmutableHashSet<TName>>(term, default);

    /// <summary>Puts a term in the place of every free occurrence of a name.</summary>
    /// <param name="term">The term that is changed.</param>
    /// <param name="name">The name that is replaced.</param>
    /// <param name="replacement">What takes its place. None of its free names becomes bound.</param>
    /// <returns>The changed term, or the same object when the name is not free in it.</returns>
    public static TTerm Substitute<TTerm, TName>(TTerm term, TName name, TTerm replacement)
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(replacement);
        return Substitute(term, new Dictionary<TName, TTerm> { [name] = replacement });
    }

    /// <summary>Puts terms in the places of several names at once.</summary>
    /// <param name="term">The term that is changed.</param>
    /// <param name="replacements">What takes the place of each name. A name inside a replacement is not replaced again.</param>
    /// <returns>The changed term, or the same object when none of the names is free in it.</returns>
    public static TTerm Substitute<TTerm, TName>(TTerm term, IReadOnlyDictionary<TName, TTerm> replacements)
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull
    {
        ArgumentNullException.ThrowIfNull(term);
        ArgumentNullException.ThrowIfNull(replacements);

        var scoped = TermRecursion.Fold<TTerm, Scoping<TTerm, TName>, Scoped<TTerm, TName>>(term, default);
        var changes = replacements.Where(pair => scoped.Free.Contains(pair.Key)).ToImmutableDictionary(
            pair => pair.Key, pair => new Replacement<TTerm, TName>(pair.Value, Free<TTerm, TName>(pair.Value)));
        return TreeFold.FoldByCursor<Descent<TTerm, TName>, Place<TTerm, TName>, Places<TTerm, TName>, IndexedFrameCursor<Place<TTerm, TName>, Descent<TTerm, TName>, Places<TTerm, TName>>, Rebuilding<TTerm, TName>, TTerm>(
            default, Place<TTerm, TName>.Enter(scoped, changes), default);
    }

    /// <summary>Whether two terms differ at most in the names of what they bind.</summary>
    /// <param name="left">One term.</param>
    /// <param name="right">The other term.</param>
    /// <returns>True when renaming bound names makes one term the other.</returns>
    public static bool AreEqualUpToBoundNames<TTerm, TName>(TTerm left, TTerm right)
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        // The binders around each side, by name, each with the number of the pair it belongs to. An inner binder of the
        // same name replaces the outer one, which it hides.
        var none = ImmutableDictionary<TName, int>.Empty;
        var pending = new Stack<(TTerm Left, TTerm Right, ImmutableDictionary<TName, int> InLeft, ImmutableDictionary<TName, int> InRight)>();
        pending.Push((left, right, none, none));
        var binders = 0;

        while (pending.TryPop(out var pair))
        {
            var isName = pair.Left.TryGetOccurrence(out var first);
            if (isName != pair.Right.TryGetOccurrence(out var second))
            {
                return false;
            }

            if (isName)
            {
                var isBound = pair.InLeft.TryGetValue(first!, out var firstBinder);
                if (isBound != pair.InRight.TryGetValue(second!, out var secondBinder)
                    || (isBound ? firstBinder != secondBinder : !first!.Equals(second)))
                {
                    return false;
                }

                continue;
            }

            if (!pair.Left.HasSameLabel(pair.Right))
            {
                return false;
            }

            var (inLeft, inRight) = (pair.InLeft, pair.InRight);
            if (pair.Left.TryGetBinder(out var leftBinder) && pair.Right.TryGetBinder(out var rightBinder))
            {
                (inLeft, inRight) = (inLeft.SetItem(leftBinder, binders), inRight.SetItem(rightBinder, binders));
                binders++;
            }

            for (var index = 0; index < pair.Left.PartCount; index++)
            {
                pending.Push(pair.Left.BindsIn(index)
                    ? (pair.Left.Part(index), pair.Right.Part(index), inLeft, inRight)
                    : (pair.Left.Part(index), pair.Right.Part(index), pair.InLeft, pair.InRight));
            }
        }

        return true;
    }

    // A name that is not taken: the given one, with as many primes as it needs.
    public static string Fresh(string name, IReadOnlySet<string> taken)
    {
        while (taken.Contains(name))
        {
            name += "'";
        }

        return name;
    }

    // The free names of a node, from those of its parts. The smaller set is always added to the larger, and a set that adds
    // nothing gives the larger one back, so a long chain of nodes shares one set.
    private static ImmutableHashSet<TName> FreeOf<TTerm, TName, TPart>(
        TTerm node, ReadOnlySpan<TPart> parts, Func<TPart, ImmutableHashSet<TName>> freeOf)
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull
    {
        if (node.TryGetOccurrence(out var name))
        {
            return [name];
        }

        var free = ImmutableHashSet<TName>.Empty;
        var binds = node.TryGetBinder(out var binder);
        for (var index = 0; index < parts.Length; index++)
        {
            var own = freeOf(parts[index]);
            own = binds && node.BindsIn(index) ? own.Remove(binder!) : own;
            free = own.Count > free.Count ? own.Union(free) : free.Union(own);
        }

        return free;
    }

    private readonly struct FreeNames<TTerm, TName> : IFoldAlgebra<TTerm, ImmutableHashSet<TName>>
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull
    {
        public ImmutableHashSet<TName> Empty => [];

        public ImmutableHashSet<TName> Combine(TTerm node, ReadOnlySpan<ImmutableHashSet<TName>> children) =>
            FreeOf(node, children, static free => free);
    }

    // A node with the free names of the term below it.
    private sealed record Scoped<TTerm, TName>(TTerm Node, ImmutableHashSet<TName> Free, Scoped<TTerm, TName>[] Parts)
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull;

    private readonly struct Scoping<TTerm, TName> : IFoldAlgebra<TTerm, Scoped<TTerm, TName>>
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull
    {
        public Scoped<TTerm, TName> Empty => null!;

        public Scoped<TTerm, TName> Combine(TTerm node, ReadOnlySpan<Scoped<TTerm, TName>> children) =>
            new(node, FreeOf(node, children, static part => part.Free), children.ToArray());
    }

    private readonly record struct Replacement<TTerm, TName>(TTerm Term, ImmutableHashSet<TName> Free)
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull;

    // One node on the way down: what is replaced outside the scope of the node's binder and what is replaced inside it. A
    // place where nothing is left to replace has no parts to visit.
    private sealed class Place<TTerm, TName>
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull
    {
        private readonly Scoped<TTerm, TName>[] _parts;
        private readonly ImmutableDictionary<TName, Replacement<TTerm, TName>> _outside;
        private readonly ImmutableDictionary<TName, Replacement<TTerm, TName>> _inside;

        private Place(
            TTerm node,
            Scoped<TTerm, TName>[] parts,
            ImmutableDictionary<TName, Replacement<TTerm, TName>> outside,
            ImmutableDictionary<TName, Replacement<TTerm, TName>> inside)
        {
            (Node, _parts, _outside, _inside) = (node, parts, outside, inside);
        }

        // The node with its binder already renamed, or the finished term when there are no parts to visit.
        public TTerm Node { get; }

        public int PartCount => _parts.Length;

        public static Place<TTerm, TName> Enter(
            Scoped<TTerm, TName> scoped, ImmutableDictionary<TName, Replacement<TTerm, TName>> changes)
        {
            var node = scoped.Node;
            if (!changes.Keys.Any(scoped.Free.Contains))
            {
                return new(node, [], changes, changes);
            }

            if (node.TryGetOccurrence(out var name))
            {
                return new(changes[name].Term, [], changes, changes);
            }

            if (!node.TryGetBinder(out var binder))
            {
                return new(node, scoped.Parts, changes, changes);
            }

            var free = FreeInScope(scoped, node);
            var inside = changes.RemoveRange(changes.Keys.Where(changed => changed.Equals(binder) || !free.Contains(changed)));
            if (!inside.Values.Any(change => change.Free.Contains(binder)))
            {
                return new(node, scoped.Parts, changes, inside);
            }

            var taken = inside.Values.Aggregate(free, static (names, change) => names.Union(change.Free));
            var fresh = TTerm.Fresh(binder, taken);
            return new(node.WithBinder(fresh), scoped.Parts, changes, inside.Add(binder, new(TTerm.Occurrence(fresh), [fresh])));
        }

        public Place<TTerm, TName> Part(int index) => Enter(_parts[index], Node.BindsIn(index) ? _inside : _outside);

        private static ImmutableHashSet<TName> FreeInScope(Scoped<TTerm, TName> scoped, TTerm node)
        {
            var free = ImmutableHashSet<TName>.Empty;
            for (var index = 0; index < scoped.Parts.Length; index++)
            {
                free = node.BindsIn(index) ? scoped.Parts[index].Free.Union(free) : free;
            }

            return free;
        }
    }

    private readonly struct Descent<TTerm, TName> : ITreeSuccessors<Place<TTerm, TName>, Places<TTerm, TName>>
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull
    {
        public Places<TTerm, TName> Successors(Place<TTerm, TName> vertex) => new(vertex);
    }

    private readonly struct Places<TTerm, TName>(Place<TTerm, TName> place) : IChildren<Place<TTerm, TName>>
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull
    {
        public int Count => place.PartCount;

        public Place<TTerm, TName> Get(int index) => place.Part(index);
    }

    private readonly struct Rebuilding<TTerm, TName> : IFoldAlgebra<Place<TTerm, TName>, TTerm>
        where TTerm : class, INamedTerm<TTerm, TName>
        where TName : notnull
    {
        public TTerm Empty => null!;

        public TTerm Combine(Place<TTerm, TName> node, ReadOnlySpan<TTerm> children) =>
            children.IsEmpty ? node.Node : node.Node.WithParts(children);
    }
}
