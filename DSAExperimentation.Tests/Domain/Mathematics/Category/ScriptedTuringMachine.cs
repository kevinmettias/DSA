using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// State 0 is the start, 1 halts, and any other state spins in place for ever.
internal sealed class ScriptedTuringMachine(Func<char, TuringTransition> start) : ITuringMachine
{
    private const int Halting = 1;
    private const int Spinning = 2;

    public static ScriptedTuringMachine HaltsOnA { get; } =
        new(symbol => new TuringTransition(symbol == 'a' ? Halting : Spinning, symbol, 0));

    public static ScriptedTuringMachine Halts { get; } = new(symbol => new TuringTransition(Halting, symbol, 0));

    public static ScriptedTuringMachine NeverHalts { get; } = new(symbol => new TuringTransition(Spinning, symbol, 0));

    // Writes x over the first symbol.
    public static ScriptedTuringMachine WritesX { get; } = new(_ => new TuringTransition(Halting, 'x', 0));

    public char Blank => ' ';

    public int StartState => 0;

    public bool IsHalting(int state) => state == Halting;

    public TuringTransition Transition(int state, char symbol) =>
        state == 0 ? start(symbol) : new TuringTransition(Spinning, symbol, 0);
}
