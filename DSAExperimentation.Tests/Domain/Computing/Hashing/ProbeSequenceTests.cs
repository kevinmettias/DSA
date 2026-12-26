using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.Tests.Domain.Computing.Hashing;

public sealed class ProbeSequenceTests
{
    [Fact]
    public void At_AnyProbe_LiesInsideTheTable()
    {
        foreach (var item in Enumerable.Range(0, 200))
        {
            var probes = ProbeSequence.Of(item);

            Assert.All(Enumerable.Range(0, 50), probe => Assert.InRange(probes.At(probe, places: 7), 0, 6));
        }
    }

    // The step is odd, so it has no factor in common with the table's length.
    [Fact]
    public void At_AsManyProbesAsPlacesOfAPowerOfTwo_VisitsEveryPlace()
    {
        const int Places = 64;

        foreach (var item in Enumerable.Range(0, 200))
        {
            var probes = ProbeSequence.Of($"item {item}");

            Assert.Equal(Places, Enumerable.Range(0, Places).Select(probe => probes.At(probe, Places)).Distinct().Count());
        }
    }

    [Fact]
    public void At_TheFirstProbe_IsTheHashItself()
    {
        var probes = ProbeSequence.Of("abc");

        Assert.Equal(StableHash.Of("abc"), probes.Hash);
        Assert.Equal((int)(StableHash.Of("abc") % 1000), probes.At(probe: 0, places: 1000));
    }

    // Items that share their first place must not share the rest, which one hash alone could not promise.
    [Fact]
    public void At_ItemsThatMeetAtTheFirstPlace_MostlyPartAtTheSecond()
    {
        const int Places = 16;
        var meeting = Enumerable.Range(0, 2000)
            .Select(item => ProbeSequence.Of(item))
            .Where(probes => probes.At(0, Places) == 0)
            .ToList();

        Assert.True(meeting.Count > 50);
        Assert.Equal(Places / 2, meeting.Select(probes => probes.At(1, Places)).Distinct().Count());
    }
}
