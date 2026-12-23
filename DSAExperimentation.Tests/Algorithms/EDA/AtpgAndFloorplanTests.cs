using DSAExperimentation.Algorithms.EDA;
using DSAExperimentation.Domain.Computing.Circuits;

namespace DSAExperimentation.Tests.Algorithms.EDA;

// Stuck-at fault simulation/test generation and slicing floorplans.
public sealed class AtpgAndFloorplanTests
{
    [Fact]
    public void FaultSimulation_FindsTestsAndEquivalentFaults()
    {
        var halfAdder = BooleanCircuit.HalfAdder();

        Assert.True(FaultSimulation.FindTest(halfAdder, 0, false) is not null);
        Assert.True(FaultSimulation.FindTest(halfAdder, 1, true) is not null);
        Assert.True(FaultSimulation.AreEquivalent(halfAdder, 0, true, 0, true));
        Assert.False(FaultSimulation.AreEquivalent(halfAdder, 0, true, 1, true));
    }

    [Fact]
    public void SlicingFloorplan_ComposesWidthsAndHeights()
    {
        var floorplan = SlicingNode.Stacked(
            SlicingNode.SideBySide(
                SlicingNode.Block("A", 2.0, 3.0),
                SlicingNode.Block("B", 4.0, 1.0)),
            SlicingNode.Block("C", 5.0, 2.0));

        Assert.Equal(6.0, floorplan.Width, 12);
        Assert.Equal(5.0, floorplan.Height, 12);
        Assert.Equal(30.0, floorplan.Area, 12);
    }
}
