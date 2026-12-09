using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.Algorithms.Sequences.SlidingWindow;

// LC 239's example through a deque bounded to the window, and a strictly falling run that fills it.
public sealed partial class BoundedDequeReadingsTests
{
    [Fact]
    public void WindowMaximaOf_TheSlidingWindowExample_IsEachWindowsMaximum() =>
        Assert.Equal([3, 3, 5, 5, 6, 7], BoundedDequeReadings.WindowMaximaOf(new BoundedDeque<int>(3), [1, 3, -1, -3, 5, 3, 6, 7], 3));

    [Fact]
    public void WindowMaximaOf_AFallingRun_FitsADequeOfTheWindowsWidth() =>
        Assert.Equal([9, 8, 7], BoundedDequeReadings.WindowMaximaOf(new BoundedDeque<int>(3), [9, 8, 7, 6, 5], 3));
}
