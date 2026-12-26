using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Learning.Tests.Library.Fixtures;

// Tests for TestReach to read. Each says in its name which partitions it runs and how it gets to them, and each holds.
public sealed class PartitionSamples
{
    private static readonly Dictionary<string, Func<IDisjointSets>> Table = new()
    {
        ["ranks"] = () => new DisjointSet(2),
        ["names"] = () => new QuickFind(2),
    };

    public static TheoryData<string> Names => [.. Table.Keys];

    [Fact]
    public void RunsOne() => AssertJoins(new DisjointSet(2));

    [Fact]
    public void RunsOneAndAsksAboutTheOther()
    {
        AssertJoins(new DisjointSet(2));
        Assert.True(typeof(QuickFind).IsClass);
    }

    [Fact]
    public void RunsBothByACall()
    {
        AssertJoins(new DisjointSet(2));
        AssertJoins(new QuickFind(2));
    }

    [Theory]
    [MemberData(nameof(Names))]
    public void RunsBothFromATable(string name) => AssertJoins(Table[name]());

    internal static void AssertJoins(IDisjointSets sets)
    {
        Assert.False(sets.IsConnected(0, 1));
        sets.Union(0, 1);
        Assert.True(sets.IsConnected(0, 1));
    }
}

/// <summary>A law that is stated once and run by a class for each version, which says what the version is by an override.</summary>
public abstract class PartitionLaw
{
    [Fact]
    public void RunsWhatTheOverrideMakes() => PartitionSamples.AssertJoins(Create());

    protected abstract IDisjointSets Create();
}

public sealed class RankPartitionLaw : PartitionLaw
{
    protected override DisjointSet Create() => new(2);
}

public sealed class NamePartitionLaw : PartitionLaw
{
    protected override IDisjointSets Create() => new QuickFind(2);
}

/// <summary>The same law with the version as a type parameter.</summary>
/// <typeparam name="TSets">The version.</typeparam>
public abstract class PartitionLaw<TSets>(Func<int, TSets> create)
    where TSets : IDisjointSets
{
    [Fact]
    public void RunsWhatTheTypeParameterNames() => PartitionSamples.AssertJoins(create(2));
}

public sealed class RankPartitionLawOfT() : PartitionLaw<DisjointSet>(count => new(count));

public sealed class NamePartitionLawOfT() : PartitionLaw<QuickFind>(count => new(count));
