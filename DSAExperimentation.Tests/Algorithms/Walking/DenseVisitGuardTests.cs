using DSAExperimentation.Algorithms.Walking;
using DSAExperimentation.Tests.DataStructures.Graph.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Walking;

public sealed partial class DenseVisitGuardTests
{
    [Fact]
    public void ShouldVisit_ARepeatedVertex_AdmitsItOnce()
    {
        var guard = new DenseVisitGuard<int, ArrayVertices<int>>(new ArrayVertices<int>([1, 2, 3]));

        Assert.True(guard.ShouldVisit(2));
        Assert.False(guard.ShouldVisit(2));
        Assert.True(guard.ShouldVisit(1));
        Assert.True(guard.ShouldVisit(3));
    }
}
