using DSAExperimentation.Operations.Modules;
using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using Module = DSAExperimentation.Operations.Modules.Free.FreeModule<string, int,
    DSAExperimentation.Operations.Semirings.Rings.CheckedInteger<int>>;

namespace DSAExperimentation.Tests.Operations.Modules.Free;

public sealed class FreeModuleTests
{
    private static readonly FormalSum<string, int>[] Sample =
    [
        Module.Identity,
        Module.Of("a"),
        Module.Sum((2, "a"), (-3, "b")),
        Module.Sum((-2, "a"), (1, "c")),
        Module.Sum((5, "")),
    ];

    [Fact]
    public void Terms_ThatAddUpToZero_AreGone()
    {
        var sum = Module.Sum((1, "a"), (2, "b"), (-1, "a"), (0, "c"), (3, "b"));

        Assert.Equal([KeyValuePair.Create("b", 5)], sum.Terms);
        Assert.Equal((0, 5), (Module.CoefficientOf(sum, "a"), Module.CoefficientOf(sum, "b")));
        Assert.Empty(Module.Scale(sum, 0).Terms);
        Assert.Equal("0", Module.Identity.ToString());
        Assert.Equal("5·b", sum.ToString());
    }

    // In the whole numbers modulo 6, 2 and 3 are not zero but their product is.
    [Fact]
    public void Multiples_ThatBecomeZero_AreGone()
    {
        var sum = FreeModule<string, long, ModuloSix>.Sum((3, "a"), (1, "b"));

        Assert.Equal([KeyValuePair.Create("b", 2L)], FreeModule<string, long, ModuloSix>.Scale(sum, 2).Terms);
    }

    [Fact]
    public void Equality_DoesNotDependOnTheOrderOfTheTerms()
    {
        var (first, second) = (Module.Sum((1, "a"), (2, "b"), (3, "c")), Module.Sum((3, "c"), (2, "b"), (1, "a")));

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, Module.Sum((1, "a"), (2, "b"), (4, "c")));
        Assert.NotEqual(first, Module.Sum((1, "a"), (2, "b"), (3, "d")));
        Assert.NotEqual(first, Module.Sum((1, "a"), (2, "b")));
        Assert.False(first.Equals(null));
    }

    [Fact]
    public void Sums_HoldTheLawsOfAModule()
    {
        Assert.All(Sample, value =>
        {
            Assert.Equal(value, Module.Combine(value, Module.Identity));
            Assert.Equal(Module.Identity, Module.Combine(value, Module.Invert(value)));
            Assert.Equal(value, Module.Scale(value, 1));
        });
        Assert.All(Sample.SelectMany(_ => Sample, (left, right) => (left, right)), pair =>
        {
            Assert.Equal(Module.Combine(pair.left, pair.right), Module.Combine(pair.right, pair.left));
            Assert.Equal(
                Module.Scale(Module.Combine(pair.left, pair.right), 3),
                Module.Combine(Module.Scale(pair.left, 3), Module.Scale(pair.right, 3)));
            Assert.Equal(Module.Scale(pair.left, 2 + 3), Module.Combine(Module.Scale(pair.left, 2), Module.Scale(pair.left, 3)));
            Assert.Equal(Module.Scale(pair.left, 2 * 3), Module.Scale(Module.Scale(pair.left, 3), 2));
        });
    }

    // Any function on the basis is the restriction of one linear map, here into the whole numbers and into the module itself.
    [Fact]
    public void Extend_IsLinearAndKeepsTheValuesOnTheBasis()
    {
        static int Length(FormalSum<string, int> value) =>
            Module.Extend<int, RingModule<int, CheckedInteger<int>>>(value, basis => basis.Length);
        static FormalSum<string, int> Doubled(FormalSum<string, int> value) =>
            Module.Extend<FormalSum<string, int>, Module>(value, basis => Module.Sum((1, basis), (-1, basis + basis)));

        Assert.Equal(1, Length(Module.Of("a")));
        Assert.Equal(-1, Length(Module.Sum((2, "a"), (-3, "b"))));
        Assert.Equal(Module.Sum((2, "ab"), (-2, "abab")), Doubled(Module.Sum((2, "ab"))));
        Assert.Equal(Module.Identity, Doubled(Module.Of("")));
        Assert.All(Sample.SelectMany(_ => Sample, (left, right) => (left, right)), pair =>
        {
            Assert.Equal(Length(pair.left) + Length(pair.right), Length(Module.Combine(pair.left, pair.right)));
            Assert.Equal(Module.Combine(Doubled(pair.left), Doubled(pair.right)), Doubled(Module.Combine(pair.left, pair.right)));
            Assert.Equal(Module.Scale(Doubled(pair.left), 7), Doubled(Module.Scale(pair.left, 7)));
        });
    }

    // The value of a pair may be a multiple, and the multiple may be zero.
    [Fact]
    public void ExtendBilinearly_IsLinearInEachArgument()
    {
        static FormalSum<string, int> Product(FormalSum<string, int> left, FormalSum<string, int> right) =>
            Module.ExtendBilinearly(left, right, (first, second) => (first.Length - second.Length, first + second));

        Assert.Equal(
            Module.Sum((2, "aab"), (4, "aa"), (-3, "b")),
            Product(Module.Sum((2, "aa"), (3, "")), Module.Sum((1, "b"), (1, ""))));
        Assert.Empty(Product(Module.Of("a"), Module.Of("b")).Terms);
        Assert.All(Sample.SelectMany(_ => Sample, (left, right) => (left, right)), pair => Assert.All(Sample, third =>
        {
            Assert.Equal(
                Product(Module.Combine(pair.left, pair.right), third),
                Module.Combine(Product(pair.left, third), Product(pair.right, third)));
            Assert.Equal(
                Product(third, Module.Combine(pair.left, pair.right)),
                Module.Combine(Product(third, pair.left), Product(third, pair.right)));
            Assert.Equal(Module.Scale(Product(pair.left, third), 6), Product(Module.Scale(pair.left, 2), Module.Scale(third, 3)));
        }));
    }

    private readonly struct ModuloSix : ICommutativeRing<long>
    {
        public static long Identity => 0;

        public static long One => 1;

        public static long Combine(long left, long right) => (left + right) % 6;

        public static long Invert(long value) => (6 - value) % 6;

        public static long Multiply(long left, long right) => left * right % 6;
    }
}
