using System.Text;
using DSAExperimentation.Algorithms.Networking;

namespace DSAExperimentation.Tests.Algorithms.Networking;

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
}
