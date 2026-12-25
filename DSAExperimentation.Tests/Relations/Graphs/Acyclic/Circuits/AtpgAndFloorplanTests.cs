using DSAExperimentation.Relations.Graphs.Acyclic.Circuits;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Relations.Spaces.Packings;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Circuits;

// Stuck-at fault simulation/test generation and slicing floorplans.
public sealed class AtpgAndFloorplanTests
{
    // A sum stuck at 0 shows only where the sum is 1, and a carry stuck at 0 only for 1 + 1.
    [Fact]
    public void FindTest_GivesAnInputThatShowsTheFault()
    {
        var halfAdder = BooleanCircuit.HalfAdder();
        var sumTest = FaultSimulation.FindTest(halfAdder, 0, false);
        var carryTest = FaultSimulation.FindTest(halfAdder, 1, true);
        var bothTest = FaultSimulation.FindTest(halfAdder, 1, false);

        Assert.NotNull(sumTest);
        Assert.NotNull(carryTest);
        Assert.NotNull(bothTest);
        Assert.True(sumTest[0] ^ sumTest[1]);
        Assert.False(carryTest[0] && carryTest[1]);
        Assert.Equal([true, true], bothTest);
    }

    // Every gate of a full adder matters, so each fault has an input on which the outputs are not a + b + c.
    [Fact]
    public void FindTest_DetectsEveryFaultOfAFullAdder()
    {
        var adder = BooleanCircuit.FullAdder();

        for (var fault = 0; fault < 2 * adder.GateCount; fault++)
        {
            var test = FaultSimulation.FindTest(adder, fault / 2, fault % 2 == 1);

            Assert.NotNull(test);
            var output = adder.EvaluateWithFault(test, fault / 2, fault % 2 == 1);
            Assert.NotEqual(test.Count(bit => bit), (output[0] ? 1 : 0) + (output[1] ? 2 : 0));
        }
    }

    // The first gate here is a xor of an input with itself, which is always 0. Stuck at 0 it changes nothing.
    [Fact]
    public void FindTest_RedundantGate_HasAnUndetectableFault()
    {
        var shifted = HighLevelSynthesis.Lower(
            new ArithmeticExpression.Constant(4) * new ArithmeticExpression.Variable(0), 3);

        Assert.Equal(1, shifted.GateCount);
        Assert.Null(FaultSimulation.FindTest(shifted, 0, false));
        Assert.NotNull(FaultSimulation.FindTest(shifted, 0, true));
    }

    // With the carry stuck at 1 the outputs for 00, 10, 01 and 11 are (0,1), (1,1), (1,1) and (0,1), lowest bit first.
    [Fact]
    public void Signature_ListsTheFaultyOutputs() =>
        Assert.Equal(0b10111110UL, FaultSimulation.Signature(BooleanCircuit.HalfAdder(), 1, true));

    // Gates 1 and 3 of the full adder feed only the or gate 4. A 1 on either input of an or looks like a 1 on its
    // output, and a 0 on one input does not look like a 0 on the other.
    [Fact]
    public void AreEquivalent_FollowsTheOrGate()
    {
        var adder = BooleanCircuit.FullAdder();

        Assert.True(FaultSimulation.AreEquivalent(adder, 1, true, 3, true));
        Assert.True(FaultSimulation.AreEquivalent(adder, 1, true, 4, true));
        Assert.False(FaultSimulation.AreEquivalent(adder, 1, false, 3, false));
        Assert.False(FaultSimulation.AreEquivalent(adder, 4, false, 4, true));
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

    // Beside each other the widths add up and the taller block decides; on top of each other it is the reverse.
    [Theory]
    [InlineData(2.0, 7.0, 3.0, 1.0)]
    [InlineData(3.0, 1.0, 2.0, 7.0)]
    public void SlicingFloorplan_TellsTheTwoCutsApart(double width, double height, double otherWidth, double otherHeight)
    {
        var (first, second) = (SlicingNode.Block("A", width, height), SlicingNode.Block("B", otherWidth, otherHeight));
        var row = SlicingNode.SideBySide(first, second);
        var column = SlicingNode.Stacked(first, second);

        Assert.Equal((5.0, 7.0, 35.0), (row.Width, row.Height, row.Area));
        Assert.Equal((3.0, 8.0, 24.0), (column.Width, column.Height, column.Area));
    }
}
