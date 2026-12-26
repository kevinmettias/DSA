using DSAExperimentation.Learning.Library;
using DSAExperimentation.Learning.Tests.Library.Fixtures;
using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Learning.Tests.Library;

public sealed class TestReachTests
{
    private static readonly Lazy<TestReach> Reach = new(() => TestReach.Read(typeof(PartitionSamples).Assembly));

    // One of these runs a single version and one only asks about the second, so neither is among the tests that run both.
    [Fact]
    public void Together_NamesTheTestsThatRunBothHoweverTheyGetThere() =>
        Assert.Equal(
            [
                "PartitionLaw.RunsWhatTheOverrideMakes",
                "PartitionLaw.RunsWhatTheTypeParameterNames",
                "PartitionSamples.RunsBothByACall",
                "PartitionSamples.RunsBothFromATable",
            ],
            Reach.Value.Together(typeof(DisjointSet), typeof(QuickFind)));

    [Fact]
    public void TestsOf_NamesEveryTestThatRunsTheType()
    {
        var tests = Reach.Value.TestsOf(typeof(DisjointSet)).Select(test => test.Name).ToHashSet();

        Assert.Contains(nameof(PartitionSamples.RunsOne), tests);
        Assert.Contains(nameof(PartitionSamples.RunsOneAndAsksAboutTheOther), tests);
        Assert.DoesNotContain(nameof(PartitionSamples.RunsOne), Reach.Value.TestsOf(typeof(QuickFind)).Select(test => test.Name));
    }
}
