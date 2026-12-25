using System.Text;
using DSAExperimentation.Relations.Maps.Assignments;
using DSAExperimentation.Relations.Orders.Prefixes;
using DSAExperimentation.Transformations.Codes;
using DSAExperimentation.Transitions.Protocols;

namespace DSAExperimentation.Tests.Relations.Maps.Assignments;

// W21: CRC-32 matches the standard check value, CIDR blocks contain their addresses, consistent
// hashing keeps most key mappings when a node joins, and sliding-window simulation respects its
// window and delivers all frames.
public sealed class W21NetworkingTests
{
    [Fact]
    public void ConsistentHashRing_RemapsOnlyKeysOwnedByRemovedNode()
    {
        var ring = new ConsistentHashRing<string>(8);
        ring.Add("a");
        ring.Add("b");
        ring.Add("c");
        var before = Enumerable.Range(0, 30).Select(index => ring.OwnerOf($"key-{index}")).ToArray();

        ring.Remove("c");
        var after = Enumerable.Range(0, 30).Select(index => ring.OwnerOf($"key-{index}")).ToArray();

        for (var index = 0; index < before.Length; index++)
        {
            if (before[index] != "c")
            {
                Assert.Equal(before[index], after[index]);
            }
        }
    }

    [Fact]
    public void Crc32_MatchesStandardCheckValue()
    {
        Assert.Equal(0xCBF43926u, Crc32.Compute(Encoding.ASCII.GetBytes("123456789")));
    }

    [Fact]
    public void CidrBlock_ParsesAndContainsAddresses()
    {
        var block = CidrBlock.Parse("192.168.1.0/24");

        Assert.True(block.Contains("192.168.1.42"));
        Assert.False(block.Contains("192.168.2.1"));
        Assert.Equal(0xFFFFFF00u, block.Mask);
        Assert.Equal(CidrBlock.ParseAddress("192.168.1.255"), block.Broadcast);
    }

    [Fact]
    public void SlidingWindow_DeliversAllFramesAndRetransmitsLosses()
    {
        var sent = SlidingWindow.Simulate(5, 2, (frame, attempt) => true);
        Assert.Equal(5, sent);

        var lossy = SlidingWindow.Simulate(3, 2, (frame, attempt) => !(frame == 1 && attempt == 1));
        Assert.True(lossy > 3);
    }

    [Fact]
    public void RendezvousAndMaglev_AreDeterministicAndCoverNodes()
    {
        string[] nodes = ["a", "b", "c"];
        var first = Enumerable.Range(0, 20).Select(index => RendezvousHashing.Select($"key-{index}", nodes)).ToArray();
        var second = Enumerable.Range(0, 20).Select(index => RendezvousHashing.Select($"key-{index}", nodes)).ToArray();
        Assert.Equal(first, second);
        Assert.All(first, owner => Assert.Contains(owner, nodes));
        Assert.True(first.Distinct().Count() > 1);

        var maglev = new MaglevHasher(nodes, 97);
        Assert.Equal(97, maglev.TableSize);
        Assert.All(maglev.Table, owner => Assert.Contains(owner, nodes));
        Assert.Equal(maglev.Lookup("key-1"), new MaglevHasher(nodes, 97).Lookup("key-1"));
        Assert.All(nodes, node => Assert.Contains(node, maglev.Table));
    }

    // Maglev's population gives each node one free entry a turn, so shares differ by at most one (Eisenbud et al.,
    // "Maglev", NSDI 2016, section 3.4).
    [Theory]
    [InlineData(3)]
    [InlineData(7)]
    public void MaglevHasher_DefaultTableSize_SharesTheTableEvenly(int nodeCount)
    {
        string[] nodes = [.. Enumerable.Range(1, nodeCount).Select(index => $"node-{index}")];
        var maglev = new MaglevHasher(nodes);

        int[] shares = [.. nodes.Select(node => maglev.Table.Count(owner => owner == node))];

        Assert.Equal(maglev.TableSize, shares.Sum());
        Assert.InRange(shares.Max() - shares.Min(), 0, 1);
    }

    [Fact]
    public void SelectiveRepeat_RetransmitsOnlyLostFrames()
    {
        Assert.Equal(5, SelectiveRepeat.Simulate(4, 2, (frame, attempt) => !(frame == 1 && attempt == 1)));
        Assert.Equal(4, SelectiveRepeat.Simulate(4, 2, (_, _) => true));
        Assert.True(SelectiveRepeat.Simulate(4, 2, (frame, attempt) => !(frame == 2 && attempt <= 2)) > 5);
    }
}
