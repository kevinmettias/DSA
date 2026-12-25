using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// Every term of a family with a given number of nodes, over three names. The third is what renaming the first gives, so
// that a new name can already be taken.
internal static class AllTerms
{
    public static readonly string[] Names = ["x", "y", "x'"];

    private static readonly SimpleType Base = new BaseType("A");

    public static IReadOnlyList<LambdaTerm> Lambda(int nodes) => UpTo<LambdaTerm>(nodes, smaller =>
    [
        .. smaller.Count == 1 ? Names.Select(name => new Variable(name)) : [],
        .. from name in Names from body in smaller[^1] select new Abstraction(name, Base, body),
        .. from pair in Pairs(smaller) select new Application(pair.First, pair.Second),
    ]);

    // The constant has the name of a variable, and is none.
    public static IReadOnlyList<PolyType> Poly(int nodes) => UpTo<PolyType>(nodes, smaller =>
    [
        .. smaller.Count == 1 ? [new PolyConstant("x"), .. Names.Select(name => new PolyVariable(name))] : Array.Empty<PolyType>(),
        .. from name in Names from body in smaller[^1] select new PolyForall(name, body),
        .. from pair in Pairs(smaller) select new PolyArrow(pair.First, pair.Second),
    ]);

    public static IReadOnlyList<DependentTerm> Dependent(int nodes) => UpTo<DependentTerm>(nodes, smaller =>
    [
        .. smaller.Count == 1 ? [new Universe(0), .. Names.Select(name => new DependentVariable(name))] : Array.Empty<DependentTerm>(),
        .. from name in Names from only in smaller[^1] select new CoinductiveType(name, [only]),
        .. from pair in Pairs(smaller) from name in Names select new DependentPi(name, pair.First, pair.Second),
        .. from pair in Pairs(smaller) from name in Names select new DependentLambda(name, pair.First, pair.Second),
        .. from pair in Pairs(smaller) from name in Names select new InductionPrinciple(name, [pair.First, pair.Second], 1),
        .. from pair in Pairs(smaller) select new DependentApply(pair.First, pair.Second),
    ]);

    // The terms by their number of nodes, each list made from the shorter ones. The list for no node at all is empty.
    private static IReadOnlyList<TTerm> UpTo<TTerm>(int nodes, Func<IReadOnlyList<IReadOnlyList<TTerm>>, IReadOnlyList<TTerm>> next)
    {
        var bySize = new List<IReadOnlyList<TTerm>> { Array.Empty<TTerm>() };
        for (var size = 1; size <= nodes; size++)
        {
            bySize.Add(next(bySize));
        }

        return [.. bySize.SelectMany(terms => terms)];
    }

    // Every pair of terms that together have one node less than the terms being made.
    private static IEnumerable<(TTerm First, TTerm Second)> Pairs<TTerm>(IReadOnlyList<IReadOnlyList<TTerm>> bySize) =>
        from first in Enumerable.Range(1, Math.Max(0, bySize.Count - 2))
        from left in bySize[first]
        from right in bySize[bySize.Count - 1 - first]
        select (left, right);
}
