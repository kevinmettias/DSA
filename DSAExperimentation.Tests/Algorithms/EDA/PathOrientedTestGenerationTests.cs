using DSAExperimentation.Algorithms.EDA;
using DSAExperimentation.Domain.Computing.Circuits;
using DSAExperimentation.Tests.Domain.Computing.Circuits;

namespace DSAExperimentation.Tests.Algorithms.EDA;

public sealed class PathOrientedTestGenerationTests
{
    [Fact]
    public void AFault_IsFoundWheneverSomeInputShowsIt()
    {
        var random = new Random(66);
        var hidden = 0;
        for (var round = 0; round < 150; round++)
        {
            var circuit = RandomCircuits.Next(random, 6, 15, 2);
            for (var fault = 0; fault < 2 * circuit.GateCount; fault++)
            {
                var (gate, stuck) = (fault / 2, fault % 2 == 1);
                var isHidden = FaultSimulation.FindTest(circuit, gate, stuck) is null;

                var input = PathOrientedTestGeneration.FindTest(circuit, gate, stuck);

                hidden += isHidden ? 1 : 0;
                Assert.Equal(isHidden, input is null);
                Assert.True(input is null || Shows(circuit, input, gate, stuck));
            }
        }

        Assert.True(hidden > 100, $"{hidden} faults cannot be shown");
    }

    // An adder of two 32-bit numbers has 65 inputs, far too many to try them all; no gate of it is redundant.
    [Fact]
    public void EveryGateOfAWideAdder_HasATest()
    {
        var adder = BooleanCircuit.RippleCarryAdder(32);

        for (var fault = 0; fault < 2 * adder.GateCount; fault++)
        {
            var input = PathOrientedTestGeneration.FindTest(adder, fault / 2, fault % 2 == 1);

            Assert.NotNull(input);
            Assert.True(Shows(adder, input, fault / 2, fault % 2 == 1));
        }
    }

    // (a and not a) or b: the first gate never gives 1, so nobody can tell that it is stuck at 0.
    [Fact]
    public void ARedundantGate_HasNoTest()
    {
        var circuit = BooleanCircuit.FromGates(2, [(LogicGate.Not, [0]), (LogicGate.And, [0, 2]), (LogicGate.Or, [3, 1])], [4]);

        Assert.Null(PathOrientedTestGeneration.FindTest(circuit, 1, stuckValue: false));
        Assert.NotNull(PathOrientedTestGeneration.FindTest(circuit, 1, stuckValue: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => PathOrientedTestGeneration.FindTest(circuit, 3, stuckValue: true));
    }

    private static bool Shows(BooleanCircuit circuit, bool[] input, int gate, bool stuck) =>
        !circuit.Evaluate(input).SequenceEqual(circuit.EvaluateWithFault(input, gate, stuck));
}
