using DSAExperimentation.Relations.Orders;
using DSAExperimentation.Relations.Orders.FixedPoints;
using DSAExperimentation.Relations.Orders.Lattices;
using DSAExperimentation.Transitions.Machines;

namespace DSAExperimentation.Tests.Transitions.Machines;

// A unary-increment Turing machine turns "111" into "1111" and halts in four steps; the recursion
// theorem's fixed-point law is U9's ascending iteration on a small monotone functional; the
// definability order is a partial order; and shortest description lengths match the finite table.
public sealed class ComputabilityLawTests
{
    [Fact]
    public void UnaryIncrementMachine_WritesOneAndHalts()
    {
        var machine = new UnaryIncrementMachine();
        var run = TuringMachineSimulator.Run(machine, "111", 100);

        Assert.True(run.Halted);
        Assert.Equal("1111", run.Tape);
        Assert.Equal(4, run.Steps);
        Assert.Equal(1, run.FinalState);
    }

    [Fact]
    public void EmptyInput_BecomesOne()
    {
        var run = TuringMachineSimulator.Run(new UnaryIncrementMachine(), "", 100);
        Assert.True(run.Halted);
        Assert.Equal("1", run.Tape);
        Assert.Equal(1, run.Steps);
    }

    [Fact]
    public void RecursionTheorem_FixedPointLaw_HoldsOnSmallFunctional()
    {
        var fixedPoint = AscendingFixedPoint<int, IncrementUntilThree, FourPointLattice>.Fix(default);

        Assert.Equal(3, fixedPoint);
        Assert.Equal(fixedPoint, IncrementUntilThree.Apply(fixedPoint));
    }

    [Fact]
    public void DefinabilityOrder_IsReflexiveAndTransitive()
    {
        var levels = Enum.GetValues<DefinabilityLevel>();

        foreach (var left in levels)
        {
            Assert.True(DefinabilityOrder.LessThanOrEqual(left, left));

            foreach (var middle in levels)
            {
                foreach (var right in levels)
                {
                    if (DefinabilityOrder.LessThanOrEqual(left, middle)
                        && DefinabilityOrder.LessThanOrEqual(middle, right))
                    {
                        Assert.True(DefinabilityOrder.LessThanOrEqual(left, right));
                    }
                }
            }
        }

        Assert.True(DefinabilityOrder.LessThanOrEqual(DefinabilityLevel.Decidable, DefinabilityLevel.Analytical));
    }

    [Fact]
    public void FiniteDescriptionMachine_FindsShortestProgram()
    {
        var machine = new FiniteDescriptionMachine([("0", "A"), ("10", "B"), ("11", "B")]);

        Assert.Equal(1, machine.MinimalDescriptionLength("A"));
        Assert.Equal(2, machine.MinimalDescriptionLength("B"));
        Assert.Null(machine.MinimalDescriptionLength("C"));
    }

    private sealed class UnaryIncrementMachine : ITuringMachine
    {
        public char Blank => '_';

        public int StartState => 0;

        public bool IsHalting(int state) => state == 1;

        public TuringTransition Transition(int state, char symbol) => symbol switch
        {
            '1' => new TuringTransition(0, '1', 1),
            '_' => new TuringTransition(1, '1', 0),
            _ => throw new InvalidOperationException("Unexpected input symbol."),
        };
    }

    private readonly struct FourPointLattice : ICompleteLattice<int>
    {
        public static int Top => 3;

        public static int Bottom => 0;

        public static int Meet(int left, int right) => Math.Min(left, right);

        public static int Join(int left, int right) => Math.Max(left, right);
    }

    private readonly struct IncrementUntilThree : IMonotoneMap<int>
    {
        public static int Apply(int value) => Math.Min(3, value + 1);
    }

    // The hyperarithmetical sets are the level Delta-1-1 (Kleene), the bottom of the analytical hierarchy.
    [Fact]
    public void DefinabilityOrder_PutsTheHyperarithmeticalSetsBelowTheAnalyticalOnes()
    {
        Assert.True(DefinabilityOrder.LessThanOrEqual(DefinabilityLevel.Hyperarithmetical, DefinabilityLevel.Analytical));
        Assert.False(DefinabilityOrder.LessThanOrEqual(DefinabilityLevel.Analytical, DefinabilityLevel.Hyperarithmetical));
        Assert.True(DefinabilityOrder.LessThanOrEqual(DefinabilityLevel.ArithmeticalTwo, DefinabilityLevel.Hyperarithmetical));
    }

    // Only the blanks outside the written part belong to the empty tape; one between two symbols is written on it.
    [Fact]
    public void Run_ATapeWithABlankInside_KeepsIt()
    {
        var run = TuringMachineSimulator.Run(new HaltedMachine(), "_a_b_", 10);

        Assert.True(run.Halted);
        Assert.Equal("a_b", run.Tape);
        Assert.Equal(0, run.Steps);
    }

    private sealed class HaltedMachine : ITuringMachine
    {
        public char Blank => '_';

        public int StartState => 0;

        public bool IsHalting(int state) => true;

        public TuringTransition Transition(int state, char symbol) => throw new InvalidOperationException("The machine has halted.");
    }
}
