namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>One transition of a Turing machine: next state, written symbol and head move.</summary>
/// <param name="NextState">The successor state.</param>
/// <param name="WriteSymbol">The symbol written under the head.</param>
/// <param name="HeadMove">The head displacement -1, 0 or +1.</param>
public readonly record struct TuringTransition(int NextState, char WriteSymbol, int HeadMove);

// A deterministic single-tape Turing machine: a finite tape alphabet with a blank symbol, a start
// state, a halting-state predicate and one transition for each (state, scanned symbol). The
// simulation engine is finite-step bounded; halting and Rice's theorem remain documented laws rather
// than decidable procedures.
/// <summary>A deterministic single-tape Turing machine contract.</summary>
public interface ITuringMachine
{
    /// <summary>The blank symbol filling initially unvisited tape cells.</summary>
    char Blank { get; }

    /// <summary>The start state index.</summary>
    int StartState { get; }

    /// <summary>Says whether a state is halting.</summary>
    /// <param name="state">The state index.</param>
    /// <returns>True when the machine stops in this state.</returns>
    bool IsHalting(int state);

    /// <summary>The transition taken in a non-halting state scanning a symbol.</summary>
    /// <param name="state">The current state.</param>
    /// <param name="symbol">The scanned symbol.</param>
    /// <returns>The transition to apply.</returns>
    TuringTransition Transition(int state, char symbol);
}

/// <summary>The result of a bounded Turing-machine simulation.</summary>
/// <param name="Tape">The tape from its first non-blank symbol to its last; blanks between them are kept.</param>
/// <param name="FinalState">The state at the end of the simulation.</param>
/// <param name="Halted">Whether a halting state was reached.</param>
/// <param name="Steps">The number of transitions executed.</param>
public sealed record TuringMachineRun(string Tape, int FinalState, bool Halted, int Steps);

// The arithmetical and analytical definability chain as a U8 partial order: decidable, recursively
// enumerable/Σ1, higher arithmetical levels, the hyperarithmetical sets and the analytical levels are arranged
// by increasing definability strength: the hyperarithmetical sets are Δ¹₁ (Kleene), the bottom of the analytical
// hierarchy. This is a documented hierarchy, not a decision engine for the undecidable levels.
/// <summary>Levels of the definability hierarchy ordered by strength.</summary>
public enum DefinabilityLevel
{
    /// <summary>Decidable sets, Δ0.</summary>
    Decidable = 0,

    /// <summary>Recursively enumerable sets, Σ1.</summary>
    RecursivelyEnumerable = 1,

    /// <summary>Second arithmetical level, Σ2.</summary>
    ArithmeticalTwo = 2,

    /// <summary>Hyperarithmetical sets, Δ¹₁.</summary>
    Hyperarithmetical = 3,

    /// <summary>Analytical hierarchy levels.</summary>
    Analytical = 4,
}

/// <summary>The U8 partial order on definability levels.</summary>
public readonly struct DefinabilityOrder : Relation.IPartialOrder<DefinabilityLevel>
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual(DefinabilityLevel left, DefinabilityLevel right) => (int)left <= (int)right;
}

// Church-Turing thesis, the undecidability of halting and Rice's theorem are documented laws: no
// engine computes them. The finite Turing-machine simulator and the least-fixed-point recursion
// witness are the computable shadow.
/// <summary>Documented Church-Turing, halting and Rice laws.</summary>
public static class ComputabilityTheorems
{
    /// <summary>A documented statement: every effective computation is simulated by a Turing machine.</summary>
    public const string ChurchTuring = "Every effective computation is simulated by a Turing machine.";

    /// <summary>A documented statement: halting is undecidable.</summary>
    public const string HaltingUndecidable = "No Turing machine decides whether an arbitrary Turing machine halts.";

    /// <summary>A documented statement: every nontrivial semantic property is undecidable.</summary>
    public const string Rice = "Every nontrivial semantic property of programs is undecidable.";
}
