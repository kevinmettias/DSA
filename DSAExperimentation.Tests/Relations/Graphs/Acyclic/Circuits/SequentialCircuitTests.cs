using DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Circuits;

public sealed class SequentialCircuitTests
{
    // Two registers that count the ticks on which the input is on; the output is on at three.
    [Fact]
    public void ACounter_CountsTheTicksItIsOn()
    {
        var counter = new SequentialCircuit(
            BooleanCircuit.FromGates(
                3,
                [(LogicGate.Xor, [0, 2]), (LogicGate.And, [0, 2]), (LogicGate.Xor, [1, 4]), (LogicGate.And, [0, 1])],
                [3, 5, 6]),
            [false, false]);
        var state = counter.Start.ToArray();
        var seen = new List<(int Count, bool IsThree)>();

        foreach (var isOn in (bool[])[true, false, true, true, true, false])
        {
            (var next, var outputs) = counter.Step(state, [isOn]);
            seen.Add(((state[0] ? 1 : 0) + (state[1] ? 2 : 0), outputs[0]));
            state = next;
        }

        Assert.Equal([(0, false), (1, false), (1, false), (2, false), (3, true), (0, false)], seen);
        Assert.Equal((1, 1), (counter.InputCount, counter.OutputCount));
    }

    [Fact]
    public void ARegisterWithoutAWire_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => new SequentialCircuit(BooleanCircuit.HalfAdder(), [false, false, false]));
        Assert.Throws<ArgumentException>(() => new SequentialCircuit(BooleanCircuit.HalfAdder(), [false]).Step([true, true], [true]));
        Assert.Throws<ArgumentException>(() => BooleanCircuit.FromGates(1, [(LogicGate.And, [0])], [1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => BooleanCircuit.FromGates(1, [(LogicGate.Not, [1])], [1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => BooleanCircuit.FromGates(1, [(LogicGate.Not, [0])], [2]));
    }
}
