using DSAExperimentation.Algorithms.Symbolic;
using DSAExperimentation.DataStructures.Symbolic;

namespace DSAExperimentation.Tests.Algorithms.Symbolic;

public sealed class UnionFindUnifierTests
{
    private static readonly Term[] Variables = [Term.Variable("x"), Term.Variable("y"), Term.Variable("z")];
    private static readonly Term[] Constants = [Term.Constant("a"), Term.Constant("b")];

    [Fact]
    public void Unify_KeepsDistinctConstantsApart()
    {
        var ((x, y), (a, b)) = ((Variables[0], Variables[1]), (Constants[0], Constants[1]));

        Assert.False(UnionFindUnifier.Unify([(a, b)]).Success);
        Assert.False(UnionFindUnifier.Unify([(x, a), (y, b), (x, y)]).Success);
        Assert.True(UnionFindUnifier.Unify([(a, a)]).Success);
        Assert.True(UnionFindUnifier.Unify([]).Success);
    }

    [Fact]
    public void Unify_RefusesTermsThatAreNotFlat() =>
        Assert.Throws<ArgumentException>(() => UnionFindUnifier.Unify(
            [(Term.Function("f", Constants[0]), Term.Function("f", Constants[1]))]));

    // The most general unifier says exactly which values solve the equations. That is checked for every assignment
    // of the two constants and a third value to the three variables.
    [Fact]
    public void Unify_DescribesEverySolutionOfRandomEquations()
    {
        var random = new Random(20261223);
        Term[] terms = [.. Variables, .. Constants];
        var solvable = 0;

        for (var sample = 0; sample < 1000; sample++)
        {
            var pairs = Enumerable.Range(0, random.Next(1, 6))
                .Select(_ => (First: terms[random.Next(terms.Length)], Second: terms[random.Next(terms.Length)]))
                .ToArray();
            var solutions = Assignments()
                .Where(assignment => pairs.All(pair => Value(pair.First, assignment) == Value(pair.Second, assignment)))
                .ToHashSet();

            var result = UnionFindUnifier.Unify(pairs);

            Assert.Equal(solutions.Count > 0, result.Success);
            if (result.Success)
            {
                solvable++;
                Assert.True(Unifier.IsIdempotent(result.Substitution));
                Assert.All(Assignments(), assignment => Assert.Equal(
                    solutions.Contains(assignment),
                    Variables.All(variable =>
                        Value(variable, assignment) == Value(Unifier.Apply(variable, result.Substitution), assignment))));
            }
        }

        Assert.InRange(solvable, 200, 900);
    }

    private static IEnumerable<int> Assignments() => Enumerable.Range(0, 27);

    // An assignment is three digits in base three, one for each variable; the constants are the digits 0 and 1.
    private static int Value(Term term, int assignment) => Array.IndexOf(Variables, term) switch
    {
        0 => assignment % 3,
        1 => assignment / 3 % 3,
        2 => assignment / 9,
        _ => Array.IndexOf(Constants, term),
    };
}
