using DSAExperimentation.Products.Sequences.Deques.Queues;
using DSAExperimentation.Products.Sequences.SlidingWindow;

namespace DSAExperimentation.Tests.Products.Sequences.SlidingWindow;

// LC 346's example through a queue bounded to the window, each average compared within a tolerance.
public sealed partial class BoundedQueueReadingsTests
{
    private const double Tolerance = 1e-9;

    private static readonly double[] ExampleAverages = [1.0, 5.5, 14.0 / 3, 6.0];

    [Fact]
    public void MovingAveragesOf_TheMovingAverageExample_AveragesTheLatestValues()
    {
        var averages = BoundedQueueReadings.MovingAveragesOf(new BoundedQueue<int>(3), [1, 10, 3, 5]);

        Assert.All(ExampleAverages.Zip(averages), pair => Assert.Equal(pair.First, pair.Second, Tolerance));
    }
}
