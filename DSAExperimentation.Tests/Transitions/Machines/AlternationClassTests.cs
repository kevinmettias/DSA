using DSAExperimentation.Transitions.Machines;
using DSAExperimentation.Transitions.Machines.Reductions;

namespace DSAExperimentation.Tests.Transitions.Machines;

// The arithmetical and the polynomial hierarchy keep the same promises, each over its own base.
public sealed class AlternationClassTests
{
    [Fact]
    public void ArithmeticalHierarchy_KeepsThePromises() => KeepsThePromises<DecidableRelations>();

    [Fact]
    public void PolynomialHierarchy_KeepsThePromises() => KeepsThePromises<PolynomialTimeRelations>();

    [Fact]
    public void NamedClasses_StandWhereTheirPrefixesPutThem()
    {
        Assert.Equal(new(AlternationKind.Delta, 1), ArithmeticalHierarchy.Decidable);
        Assert.Equal(new(AlternationKind.Sigma, 1), ArithmeticalHierarchy.Halting);
        Assert.Equal(new(AlternationKind.Delta, 1), PolynomialHierarchy.Deterministic);
        Assert.Equal(new(AlternationKind.Sigma, 1), PolynomialHierarchy.Nondeterministic);
        Assert.Equal(new(AlternationKind.Pi, 1), PolynomialHierarchy.CoNondeterministic);
    }

    [Fact]
    public void ToString_NamesTheBase()
    {
        Assert.Equal("the decidable relations", ArithmeticalHierarchy.Decidable.ToString());
        Assert.Equal("Sigma 1 over the polynomial-time relations", PolynomialHierarchy.Nondeterministic.ToString());
    }

    private static void KeepsThePromises<TBase>()
        where TBase : struct, IAlternationBase
    {
        // With no quantifier the three kinds are the same class, and Delta-1 is that class again.
        AlternationClass<TBase>[] bases =
        [
            default, new(AlternationKind.Sigma, 0), new(AlternationKind.Pi, 0), new(AlternationKind.Delta, 0), new(AlternationKind.Delta, 1),
        ];
        Assert.Single(bases.Distinct());

        AlternationClass<TBase>[] classes =
        [
            .. (from level in Enumerable.Range(0, 5) from kind in Enum.GetValues<AlternationKind>() select new AlternationClass<TBase>(kind, level)).Distinct(),
        ];

        // Each class lies in every class of a higher level, and in its own level only Delta lies in the two others.
        Assert.All(classes, left => Assert.All(classes, right => Assert.Equal(
            left == right || left.Level < right.Level || (left.Level == right.Level && left.Kind == AlternationKind.Delta),
            AlternationClass<TBase>.LessThanOrEqual(left, right))));
        Assert.Equal(1 + 2 + (3 * 3), classes.Length);
        Assert.Throws<ArgumentOutOfRangeException>(() => new AlternationClass<TBase>(AlternationKind.Pi, -1));
    }
}
