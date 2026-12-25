using DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Circuits;

public sealed class ScanChainTests
{
    // Through its pins alone, the scanned circuit shows what the logic does from any state, whatever it held before.
    [Fact]
    public void AnyTick_CanBeTestedThroughThePins()
    {
        var random = new Random(156);
        for (var round = 0; round < 60; round++)
        {
            var registers = random.Next(1, 5);
            var logic = RandomCircuits.Next(random, registers + 2, 14, registers + 1);
            var machine = new SequentialCircuit(logic, new bool[registers]);
            var scanned = ScanChain.Insert(machine);
            var (held, state, inputs) = (Bits(random, registers), Bits(random, registers), Bits(random, 2));

            var (next, outputs) = ScanChain.Tick(scanned, held, state, inputs);

            Assert.Equal(machine.Step(state, inputs).Next, next);
            Assert.Equal(machine.Step(state, inputs).Outputs, outputs);
            Assert.Equal((4, 2), (scanned.InputCount, scanned.OutputCount));
        }
    }

    [Fact]
    public void WhileTheSwitchIsOff_NothingChanges()
    {
        var random = new Random(3);
        var machine = new SequentialCircuit(RandomCircuits.Next(random, 5, 20, 4), [true, false, true]);
        var scanned = ScanChain.Insert(machine);
        var state = machine.Start.ToArray();

        for (var tick = 0; tick < 30; tick++)
        {
            var inputs = Bits(random, 2);
            var (next, outputs) = scanned.Step(state, [.. inputs, false, random.Next(2) == 0]);

            Assert.Equal(machine.Step(state, inputs).Next, next);
            Assert.Equal([.. machine.Step(state, inputs).Outputs, state[^1]], outputs);
            state = next;
        }
    }

    [Fact]
    public void ACircuitWithoutRegisters_HasNoChain() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ScanChain.Insert(new SequentialCircuit(BooleanCircuit.FullAdder(), [])));

    private static bool[] Bits(Random random, int count) => [.. Enumerable.Range(0, count).Select(_ => random.Next(2) == 0)];
}
