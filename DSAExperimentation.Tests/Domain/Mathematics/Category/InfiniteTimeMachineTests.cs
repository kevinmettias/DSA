using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class InfiniteTimeMachineTests
{
    private const int Wait = 0;
    private const int Halt = -1;
    private const int Look = 100;
    private const int Back = 200;

    // The machine waits for a limit and then looks for the first 0. It sets that cell and then clears it and all before
    // it, and waits again. So the first cell is 1 at the multiples of ω², the second at those of ω³, and so on. With all
    // n cells set it halts, which takes one step for each cell after ω^(n + 1).
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(6)]
    public void ACounterOfLimits_ReachesAPowerOfOmega(int cells)
    {
        var run = InfiniteTimeMachine.Run(Counter(cells, Halt), Look, new string('0', cells));

        Assert.NotNull(run);
        Assert.Equal(0, run.Steps.CompareTo(OrdinalCnF.Add(OrdinalCnF.OmegaPower(OrdinalCnF.Finite(cells + 1)), OrdinalCnF.Finite(cells))));
        Assert.Equal((new string('1', cells), Halt), (run.Tape, run.State));
    }

    // The same machine, but at the end it goes back to waiting.
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void AMachineThatNeverHalts_IsRecognized(int cells) =>
        Assert.Null(InfiniteTimeMachine.Run(Counter(cells, Wait), Look, new string('0', cells)));

    // Random machines on three cells, followed step by step and from limit to limit up to the 100th.
    [Fact]
    public void ShortRuns_AreThoseOfAPlainSimulation()
    {
        var random = new Random(219);
        var (finite, infinite, longer) = (0, 0, 0);
        for (var round = 0; round < 6_000; round++)
        {
            var table = Enumerable.Range(0, 5).ToDictionary(state => state, _ => Enumerable.Range(0, 2)
                .Select(_ => new TuringTransition(random.Next(20) == 0 ? Halt : random.Next(5), "01"[random.Next(2)], random.Next(-1, 2))).ToArray());
            var machine = new Machine((state, symbol) => table[state][symbol - '0']);
            if (Simulated(machine, "010") is not { } expected)
            {
                continue;
            }

            if (expected.Limits == 100)
            {
                // The run may still halt, or leave the tape, from the step ω² on.
                InfiniteTimeRun? late = null;
                var left = Record.Exception(() => late = InfiniteTimeMachine.Run(machine, 1, "010"));
                Assert.True(left is null or InvalidOperationException);
                Assert.True(late is null || late.Steps.CompareTo(Steps(100, 0)) >= 0);
                longer++;
                continue;
            }

            var run = InfiniteTimeMachine.Run(machine, 1, "010");
            Assert.Equal((0, expected.Tape), (run!.Steps.CompareTo(Steps(expected.Limits, expected.Steps)), run.Tape));
            (finite, infinite) = expected.Limits == 0 ? (finite + 1, infinite) : (finite, infinite + 1);
        }

        Assert.True(finite > 100 && infinite > 30 && longer > 100, $"{finite} {infinite} {longer}");
    }

    [Fact]
    public void AHeadThatLeavesTheTape_IsRefused() => Assert.Throws<InvalidOperationException>(
        () => InfiniteTimeMachine.Run(new Machine((_, symbol) => new TuringTransition(0, symbol, 1)), 0, "00"));

    private static OrdinalCnF Steps(int limits, int steps) =>
        OrdinalCnF.Add(OrdinalCnF.Multiply(OrdinalCnF.Omega, OrdinalCnF.Finite(limits)), OrdinalCnF.Finite(steps));

    // Follows the machine for 1,000 steps from each limit, which is enough for its 90 or so configurations to repeat. What
    // was 1 in the second half was 1 again and again. Null when the head leaves the tape.
    private static (int Limits, int Steps, string Tape)? Simulated(ITuringMachine machine, string tape)
    {
        var (cells, state) = (tape.ToCharArray(), machine.StartState);
        for (var limits = 0; limits < 100; limits++)
        {
            var (head, late) = (0, new bool[cells.Length]);
            for (var step = 0; step < 1_000; step++)
            {
                if (machine.IsHalting(state))
                {
                    return (limits, step, new string(cells));
                }

                var (next, symbol, move) = machine.Transition(state, cells[head]);
                (cells[head], state, head) = (symbol, next, head + move);
                if (head < 0 || head >= cells.Length)
                {
                    return null;
                }

                for (var cell = 0; cell < cells.Length; cell++)
                {
                    late[cell] |= step >= 500 && cells[cell] == '1';
                }
            }

            (cells, state) = ([.. late.Select(isSet => isSet ? '1' : '0')], 1);
        }

        return (100, 0, new string(cells));
    }

    private static Machine Counter(int cells, int end) => new((state, symbol) => state switch
    {
        Wait => new TuringTransition(Wait, symbol, 0),
        >= Back => new TuringTransition(state == Back ? Wait : state - 1, '0', state == Back ? 0 : -1),
        _ when symbol == '0' => new TuringTransition(state - Look + Back, '1', 0),
        _ when state == Look + cells - 1 => new TuringTransition(end, '1', 0),
        _ => new TuringTransition(state + 1, '1', 1),
    });

    private sealed class Machine(Func<int, char, TuringTransition> transition) : ITuringMachine
    {
        public char Blank => '0';

        public int StartState => Wait;

        public bool IsHalting(int state) => state == Halt;

        public TuringTransition Transition(int state, char symbol) => transition(state, symbol);
    }
}
