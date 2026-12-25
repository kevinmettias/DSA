using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The augmentation that keeps nothing (program S, R6): the trivial monoid, whose identity, combination and lift all
// give the one empty summary.
public sealed partial class NoAugmentationTests
{
    [Fact]
    public void Identity_IsTheEmptySummary() => Assert.Equal(default(EmptySummary), NoAugmentation<int>.Identity);

    [Fact]
    public void Combine_GivesTheEmptySummary() =>
        Assert.Equal(default(EmptySummary), NoAugmentation<int>.Combine(default, default));

    [Fact]
    public void Lift_GivesTheEmptySummary() => Assert.Equal(default(EmptySummary), NoAugmentation<int>.Lift(42));
}
