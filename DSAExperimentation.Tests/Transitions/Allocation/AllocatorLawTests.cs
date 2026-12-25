using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The laws of IAllocator itself (the review of 2026-12-09), run by every allocator whatever its selection rule: under a
// seeded stream of allocations and of releases of held, released and never-issued numbers, an allocation that succeeds
// hands out a number not held, a refused one changes nothing, and a release succeeds exactly for a number held. Which
// free number comes out is each refinement's own law (ISmallestFreeAllocator's suite holds the least-free arms to it).
public abstract class AllocatorLawTests<TAllocator>
    where TAllocator : IAllocator<int>
{
    private const int Streams = 30;
    private const int StepsPerStream = 300;
    private const int StrayReach = 4;
    private const int Seed = 977;

    [Fact]
    public void Steps_SeededStreams_NeverHandOutAHeldNumber()
    {
        var random = new Random(Seed);

        for (var stream = 0; stream < Streams; stream++)
        {
            AssertStreamKeepsTheHeldSet(Create(), random);
        }
    }

    protected abstract TAllocator Create();

    private static void AssertStreamKeepsTheHeldSet(TAllocator allocator, Random random)
    {
        var held = new HashSet<int>();
        var largest = 0;

        for (var step = 0; step < StepsPerStream; step++)
        {
            if (random.Next(2) == 0)
            {
                Allocate(allocator, held, ref largest);
                continue;
            }

            var candidate = random.Next(-1, largest + StrayReach);
            Assert.Equal(held.Remove(candidate), allocator.TryRelease(candidate));
        }
    }

    // An allocation either hands out a number nobody holds, which is then held, or refuses and changes nothing.
    private static void Allocate(TAllocator allocator, HashSet<int> held, ref int largest)
    {
        if (!allocator.TryAllocate(out var number))
        {
            return;
        }

        Assert.True(held.Add(number));
        largest = Math.Max(largest, number);
    }
}
