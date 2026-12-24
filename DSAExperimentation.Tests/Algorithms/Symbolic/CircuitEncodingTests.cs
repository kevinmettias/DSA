using DSAExperimentation.Algorithms.EDA;
using DSAExperimentation.Algorithms.Symbolic;
using DSAExperimentation.Domain.Computing.Circuits;
using DSAExperimentation.Tests.Domain.Computing.Circuits;

namespace DSAExperimentation.Tests.Algorithms.Symbolic;

public sealed class CircuitEncodingTests
{
    [Fact]
    public void TwoAdders_AreTheSameFunction() =>
        Assert.Null(CircuitEncoding.Difference(BooleanCircuit.RippleCarryAdder(5), BooleanCircuit.CarryLookaheadAdder(5)));

    // Small circuits, so that many pairs are equal; the whole truth table decides which.
    [Fact]
    public void ADifference_IsFoundExactlyWhenTheTruthTablesDiffer()
    {
        var random = new Random(155);
        var equal = 0;
        for (var round = 0; round < 400; round++)
        {
            var (first, second) = (RandomCircuits.Next(random, 2, 2, 1), RandomCircuits.Next(random, 2, 3, 1));
            var isEqual = RandomCircuits.Assignments(2).All(input => first.Evaluate(input).SequenceEqual(second.Evaluate(input)));

            var difference = CircuitEncoding.Difference(first, second);

            equal += isEqual ? 1 : 0;
            Assert.Equal(isEqual, difference is null);
            Assert.True(difference is null || !first.Evaluate(difference).SequenceEqual(second.Evaluate(difference)));
        }

        Assert.InRange(equal, 20, 380);
    }

    [Fact]
    public void AStuckGate_IsShownWheneverSomeInputShowsIt()
    {
        var random = new Random(9);
        for (var round = 0; round < 25; round++)
        {
            var circuit = RandomCircuits.Next(random, 5, 12, 2);
            for (var fault = 0; fault < 2 * circuit.GateCount; fault++)
            {
                var (gate, stuck) = (fault / 2, fault % 2 == 1);
                var input = CircuitEncoding.DetectingInput(circuit, gate, stuck);

                Assert.Equal(FaultSimulation.FindTest(circuit, gate, stuck) is null, input is null);
                Assert.True(input is null || !circuit.Evaluate(input).SequenceEqual(circuit.EvaluateWithFault(input, gate, stuck)));
            }
        }
    }

    [Fact]
    public void CircuitsOfDifferentShape_AreNotCompared() =>
        Assert.Throws<ArgumentException>(() => CircuitEncoding.Difference(BooleanCircuit.HalfAdder(), BooleanCircuit.FullAdder()));
}
