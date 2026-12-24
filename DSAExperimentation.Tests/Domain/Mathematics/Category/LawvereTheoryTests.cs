using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// Z/3 under addition satisfies the monoid and group equations, a malformed subtraction model fails
// associativity, and the free monoid/free group products match their known normal forms.
public sealed class LawvereTheoryTests
{
    [Fact]
    public void AdditiveZ3_ModelsMonoidAndGroupTheories()
    {
        var monoid = new LawvereModel<int>(
            [0, 1, 2],
            [
                _ => 0,
                arguments => (arguments[0] + arguments[1]) % 3,
            ]);
        var group = new LawvereModel<int>(
            [0, 1, 2],
            [
                _ => 0,
                arguments => (arguments[0] + arguments[1]) % 3,
                arguments => (3 - arguments[0]) % 3,
            ]);

        Assert.True(LawvereModels.Satisfies(MonoidTheory.Instance, monoid));
        Assert.True(LawvereModels.Satisfies(GroupTheory.Instance, group));
    }

    [Fact]
    public void NonAssociativeModel_FailsTheEquations()
    {
        var badModel = new LawvereModel<int>(
            [0, 1, 2],
            [
                _ => 0,
                arguments => (arguments[0] - arguments[1] + 3) % 3,
            ]);

        Assert.False(LawvereModels.Satisfies(MonoidTheory.Instance, badModel));
    }

    [Fact]
    public void FreeMonoid_AndFreeGroup_MatchKnownNormalForms()
    {
        Assert.Equal("abc", FreeMonoid.Multiply(FreeMonoid.Multiply("a", "b"), "c"));
        Assert.Equal("abc", FreeMonoid.Multiply("a", FreeMonoid.Multiply("b", "c")));
        Assert.Equal(string.Empty, FreeGroup.Multiply("a", "A"));
        Assert.Equal(string.Empty, FreeGroup.Multiply("a", FreeGroup.Inverse("a")));
        Assert.Equal("ab", FreeGroup.Multiply("a", "b"));
        Assert.Equal("aa", FreeGroup.Multiply("a", "a"));
    }

    // Integer addition on {0, 1} satisfies the equations wherever they are tried, but 1 + 1 is not in the carrier.
    [Fact]
    public void Satisfies_AnOperationThatLeavesTheCarrier_IsNotAModel()
    {
        var addition = new LawvereModel<int>([0, 1], [_ => 0, arguments => arguments[0] + arguments[1]]);
        var signs = new LawvereModel<int>([-1, 0, 1], [_ => 0, arguments => arguments[0] + arguments[1], arguments => -arguments[0]]);

        Assert.False(LawvereModels.Satisfies(MonoidTheory.Instance, addition));
        Assert.False(LawvereModels.Satisfies(GroupTheory.Instance, signs));
    }
}
