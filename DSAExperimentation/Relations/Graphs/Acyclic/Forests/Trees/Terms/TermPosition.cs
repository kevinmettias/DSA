namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// A position is the node that stands there and the way back up: the position around it and which part of that one it is.
// It belongs to one term; a way into any term, said before there is one, is an OptionalPlace. Putting another term at a
// position makes new nodes along the way up and keeps every other part as the object it was.
//
// Names are not looked at. A term put below a node that binds a name can have that name free, and it is then bound; a
// caller who wants names kept apart substitutes (TermNames).
/// <summary>A position inside a term: what stands there, and the whole with something else in its place.</summary>
/// <typeparam name="TTerm">The family of terms.</typeparam>
public sealed class TermPosition<TTerm>
    where TTerm : class, ITerm<TTerm>
{
    private readonly TermPosition<TTerm>? _around;
    private readonly int _index;

    private TermPosition(TTerm node, TermPosition<TTerm>? around, int index)
    {
        Node = node;
        _around = around;
        _index = index;
    }

    /// <summary>The term that stands at the position.</summary>
    public TTerm Node { get; }

    /// <summary>Lists every position in a term, each one before the positions inside it and those from left to right.</summary>
    /// <param name="term">The whole term.</param>
    /// <returns>The positions, beginning with the whole term's own.</returns>
    public static IEnumerable<TermPosition<TTerm>> In(TTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        var open = new Stack<TermPosition<TTerm>>([new(term, null, 0)]);
        while (open.TryPop(out var position))
        {
            yield return position;
            for (var index = position.Node.PartCount - 1; index >= 0; index--)
            {
                open.Push(new(position.Node.Part(index), position, index));
            }
        }
    }

    /// <summary>Makes the whole term with another term at this position.</summary>
    /// <param name="term">What to put there.</param>
    /// <returns>The whole term with only this position changed.</returns>
    public TTerm Replace(TTerm term)
    {
        ArgumentNullException.ThrowIfNull(term);
        for (var position = this; position._around is { } around; position = around)
        {
            var parts = new TTerm[around.Node.PartCount];
            for (var index = 0; index < parts.Length; index++)
            {
                parts[index] = index == position._index ? term : around.Node.Part(index);
            }

            term = around.Node.WithParts(parts);
        }

        return term;
    }
}
