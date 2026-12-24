using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Monoids.Groups;

// The two extensions of C2 by C2, and one sequence broken at each place exactness can fail.
public sealed partial class ShortExactSequenceTests
{
    private static readonly FiniteGroup<int> C2 = Cyclic(2);
    private static readonly FiniteGroup<int> C4 = Cyclic(4);

    private static readonly FiniteGroup<(int, int)> Klein = new(
        [(0, 0), (0, 1), (1, 0), (1, 1)], (left, right) => (left.Item1 ^ right.Item1, left.Item2 ^ right.Item2));

    [Fact]
    public void IsExact_BothExtensionsOfC2ByC2()
    {
        Assert.True(ShortExactSequence.IsExact(C2, C4, C2, value => 2 * value, value => value % 2));
        Assert.True(ShortExactSequence.IsExact(C2, Klein, C2, value => (value, 0), value => value.Item2));
    }

    [Fact]
    public void IsExact_BrokenAtEachPlace_IsNot()
    {
        // Not injective; not a homomorphism; not onto; an image smaller than the kernel; the right sizes, but another subgroup.
        Assert.False(ShortExactSequence.IsExact(C4, C4, C2, value => 2 * value % 4, value => value % 2));
        Assert.False(ShortExactSequence.IsExact(C2, C4, C2, value => value, value => value % 2));
        Assert.False(ShortExactSequence.IsExact(C2, C4, C2, value => 2 * value, value => value / 2));
        Assert.False(ShortExactSequence.IsExact(C2, C2, C2, value => value, _ => 0));
        Assert.False(ShortExactSequence.IsExact(Cyclic(1), C4, C2, _ => 0, value => value % 2));
        Assert.False(ShortExactSequence.IsExact(C2, Klein, C2, value => (value, 0), value => value.Item1));
    }

    // Every size and image is right in these two, and only one map fails to respect the products.
    [Fact]
    public void IsExact_AOneToOneMapThatIsNoHomomorphism_IsNot()
    {
        Assert.False(ShortExactSequence.IsExact(Klein, C4, Cyclic(1), value => (2 * value.Item1) + value.Item2, _ => 0));
        Assert.False(ShortExactSequence.IsExact(Cyclic(1), C4, Klein, _ => 0, value => (value / 2, value % 2)));
    }

    private static FiniteGroup<int> Cyclic(int order) => new([.. Enumerable.Range(0, order)], (left, right) => (left + right) % order);
}
