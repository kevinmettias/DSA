using System.Collections;
using System.Reflection;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// What has to be true of a description of a family, whoever wrote it. The parts come from the declaration itself: the
// record's constructor says which parameters there are and in which order, and reflection reads it without the generator.
internal static class TermLaws
{
    public static void AssertAll<TTerm>(IReadOnlyList<TTerm> terms)
        where TTerm : class, ITerm<TTerm>
    {
        Assert.NotEmpty(terms);
        foreach (var term in terms)
        {
            AssertPartsAreInTheOrderOfTheDeclaration(term);
            AssertMappingKeepsIdentityAndComposition(term, terms);
            AssertFoldIsTheAlgebraOverTheFoldedParts(term);
            AssertGrowingFromATermGivesTheTerm(term);
        }
    }

    public static void AssertPartsAreInTheOrderOfTheDeclaration<TTerm>(TTerm term)
        where TTerm : class, ITerm<TTerm>
    {
        var declared = term.GetType().GetConstructors().Single().GetParameters()
            .Select(parameter => term.GetType().GetProperty(parameter.Name!, BindingFlags.Public | BindingFlags.Instance)!.GetValue(term))
            .SelectMany(value => value is TTerm part ? [part] : value is IEnumerable<TTerm> parts ? parts : Enumerable.Empty<TTerm>());

        Assert.Equal(declared, PartsOf(term), ReferenceEqualityComparer.Instance);
    }

    // Changing every part with nothing changes nothing, and two changes one after the other are one change that does both.
    private static void AssertMappingKeepsIdentityAndComposition<TTerm>(TTerm term, IReadOnlyList<TTerm> others)
        where TTerm : class, ITerm<TTerm>
    {
        TTerm First(TTerm part) => others[(Place(part, others) + 1) % others.Count];
        TTerm Second(TTerm part) => others[(Place(part, others) + 5) % others.Count];

        var same = Mapped(term, part => part);
        Assert.True(same.HasSameLabel(term));
        Assert.Equal(PartsOf(term), PartsOf(same), ReferenceEqualityComparer.Instance);

        var twice = Mapped(Mapped(term, First), Second);
        var once = Mapped(term, part => Second(First(part)));
        Assert.True(twice.HasSameLabel(once));
        Assert.Equal(PartsOf(once), PartsOf(twice), ReferenceEqualityComparer.Instance);
        Assert.Equal(PartsOf(term).Select(First), PartsOf(Mapped(term, First)), ReferenceEqualityComparer.Instance);
    }

    private static void AssertFoldIsTheAlgebraOverTheFoldedParts<TTerm>(TTerm term)
        where TTerm : class, ITerm<TTerm>
    {
        var parts = PartsOf(term).Select(part => TermRecursion.Fold<TTerm, Listing<TTerm>, string>(part, default)).ToArray();

        Assert.Equal(default(Listing<TTerm>).Combine(term, parts), TermRecursion.Fold<TTerm, Listing<TTerm>, string>(term, default));
    }

    private static void AssertGrowingFromATermGivesTheTerm<TTerm>(TTerm term)
        where TTerm : class, ITerm<TTerm>
    {
        var grown = TermRecursion.Unfold<TTerm, TTerm>(term, TermRecursion.Open);

        Assert.Equal(TermRecursion.Fold<TTerm, Listing<TTerm>, string>(term, default), TermRecursion.Fold<TTerm, Listing<TTerm>, string>(grown, default));
    }

    private static TTerm Mapped<TTerm>(TTerm term, Func<TTerm, TTerm> change)
        where TTerm : class, ITerm<TTerm> => term.WithParts([.. PartsOf(term).Select(change)]);

    private static List<TTerm> PartsOf<TTerm>(TTerm term)
        where TTerm : class, ITerm<TTerm> => [.. Enumerable.Range(0, term.PartCount).Select(term.Part)];

    // A number for any term, the same for the same object, so that a change of parts is a function.
    private static int Place<TTerm>(TTerm part, IReadOnlyList<TTerm> others)
        where TTerm : class => Math.Max(0, ((IList)others.ToArray()).IndexOf(part));

    // The kinds of the nodes with their parts in brackets, in the order in which the family gives them.
    private readonly struct Listing<TTerm> : IFoldAlgebra<TTerm, string>
        where TTerm : class, ITerm<TTerm>
    {
        public string Empty => "";

        public string Combine(TTerm node, ReadOnlySpan<string> children) => $"{node.GetType().Name}({string.Join(',', children.ToArray())})";
    }
}
