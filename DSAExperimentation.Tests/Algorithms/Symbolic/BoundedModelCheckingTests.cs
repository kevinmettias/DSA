using DSAExperimentation.Algorithms.Symbolic;
using DSAExperimentation.Domain.Computing.Circuits;
using DSAExperimentation.Tests.Domain.Computing.Circuits;

namespace DSAExperimentation.Tests.Algorithms.Symbolic;

public sealed class BoundedModelCheckingTests
{
    // Four registers count the ticks on which the input is on. The output is on while they hold 11, so the first run
    // that shows it counts eleven times and then looks.
    [Fact]
    public void ACounter_NeedsElevenTicksAndOneToLook()
    {
        var machine = new SequentialCircuit(
            BooleanCircuit.FromGates(
                5,
                [
                    (LogicGate.Xor, [0, 4]), (LogicGate.And, [0, 4]), (LogicGate.Xor, [1, 6]), (LogicGate.And, [1, 6]),
                    (LogicGate.Xor, [2, 8]), (LogicGate.And, [2, 8]), (LogicGate.Xor, [3, 10]),
                    (LogicGate.And, [0, 1]), (LogicGate.Not, [2]), (LogicGate.And, [12, 13]), (LogicGate.And, [14, 3]),
                ],
                [5, 7, 9, 11, 15]),
            new bool[4]);

        var run = BoundedModelChecking.ShortestRun(machine, 0, 12);

        Assert.NotNull(run);
        Assert.Equal(12, run.Length);
        Assert.All(run[..11], inputs => Assert.True(inputs[0]));
        Assert.Null(BoundedModelChecking.ShortestRun(machine, 0, 11));
    }

    // Walking through all states, shortest runs first, gives the length to expect.
    [Fact]
    public void TheRunFound_IsAsShortAsAWalkThroughAllStates()
    {
        const int Bound = 9;
        var random = new Random(55);
        var lengths = new HashSet<int>();
        for (var round = 0; round < 200; round++)
        {
            var machine = new SequentialCircuit(RandomCircuits.Next(random, 5, 16, 5), [false, true, false, false]);
            var expected = ShortestLength(machine, Bound);

            var run = BoundedModelChecking.ShortestRun(machine, 0, Bound);

            lengths.Add(expected ?? 0);
            Assert.Equal(expected, run?.Length);
            Assert.True(run is null || LastOutput(machine, run));
        }

        Assert.True(lengths.Count >= 4, string.Join(' ', lengths));
    }

    [Fact]
    public void AnOutputThatIsNotThere_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(
        () => BoundedModelChecking.ShortestRun(new SequentialCircuit(BooleanCircuit.HalfAdder(), [false]), 1, 3));

    private static bool LastOutput(SequentialCircuit machine, bool[][] run)
    {
        var (state, isOn) = (machine.Start.ToArray(), false);
        foreach (var inputs in run)
        {
            (state, var outputs) = machine.Step(state, inputs);
            isOn = outputs[0];
        }

        return isOn;
    }

    private static int? ShortestLength(SequentialCircuit machine, int bound)
    {
        var states = new HashSet<string> { Text(machine.Start) };
        for (var ticks = 1; ticks <= bound; ticks++)
        {
            var results = states.SelectMany(state => RandomCircuits.Assignments(machine.InputCount)
                .Select(inputs => machine.Step([.. state.Select(bit => bit == '1')], inputs))).ToArray();
            if (results.Any(result => result.Outputs[0]))
            {
                return ticks;
            }

            states = [.. results.Select(result => Text(result.Next))];
        }

        return null;
    }

    private static string Text(IEnumerable<bool> state) => string.Concat(state.Select(bit => bit ? '1' : '0'));
}
