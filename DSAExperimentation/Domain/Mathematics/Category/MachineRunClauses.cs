namespace DSAExperimentation.Domain.Mathematics.Category;

// A machine that stops within T steps can only visit T cells to either side, so its whole run fits into a table: for each time
// the state, the place of the head and the symbol in each cell. A variable says which entry each is, and the clauses say that
// each entry is one thing, that the first row is the input and that each row follows from the one before by the machine's rules.
// They can all be true exactly when there is a run that ends in one of the accepting states. The table has a size polynomial in
// T. Cells of the input that are left open stand for a certificate, so every problem in NP becomes one about clauses, which is
// the theorem of Cook and Levin.
/// <summary>Clauses that can be satisfied exactly when a Turing machine accepts.</summary>
public sealed class MachineRunClauses
{
    private readonly char[] _symbols;
    private readonly int _states;
    private readonly int _steps;
    private readonly int _leftmost;
    private readonly int _cells;
    private readonly int _inputLength;
    private readonly List<int[]> _clauses = [];

    /// <summary>Writes the clauses for one input.</summary>
    /// <param name="machine">The machine.</param>
    /// <param name="stateCount">The number of its states.</param>
    /// <param name="symbols">The symbols it can meet, the blank included.</param>
    /// <param name="isAccepting">Whether the machine accepts when it halts in a state.</param>
    /// <param name="input">For each input cell the symbols it may hold: one for a fixed cell, several for a cell of the certificate.</param>
    /// <param name="steps">The number of steps after which the machine must have halted.</param>
    public MachineRunClauses(
        ITuringMachine machine, int stateCount, IReadOnlyList<char> symbols, Func<int, bool> isAccepting, IReadOnlyList<string> input, int steps)
    {
        ArgumentNullException.ThrowIfNull(machine);
        ArgumentNullException.ThrowIfNull(symbols);
        ArgumentNullException.ThrowIfNull(isAccepting);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        (_symbols, _states, _steps, _leftmost, _inputLength) = ([.. symbols.Distinct()], stateCount, steps, -steps, input.Count);
        _cells = Math.Max(steps + 1, input.Count) + steps;

        for (var time = 0; time <= steps; time++)
        {
            ExactlyOne([.. Enumerable.Range(0, _states).Select(state => State(time, state))]);
            ExactlyOne([.. Enumerable.Range(0, _cells).Select(cell => Head(time, cell))]);

            for (var cell = 0; cell < _cells; cell++)
            {
                ExactlyOne([.. _symbols.Select((_, symbol) => Symbol(time, cell, symbol))]);
            }
        }

        _clauses.Add([State(0, machine.StartState)]);
        _clauses.Add([Head(0, -_leftmost)]);

        for (var cell = 0; cell < _cells; cell++)
        {
            var place = cell + _leftmost;
            var allowed = place >= 0 && place < input.Count ? input[place] : machine.Blank.ToString();
            _clauses.Add([.. allowed.Select(symbol => Symbol(0, cell, IndexOf(symbol)))]);
        }

        for (var time = 0; time < steps; time++)
        {
            for (var cell = 0; cell < _cells; cell++)
            {
                AddStep(machine, time, cell);
            }
        }

        _clauses.Add([.. Enumerable.Range(0, _states).Where(state => machine.IsHalting(state) && isAccepting(state)).Select(state => State(steps, state))]);
    }

    /// <summary>The clauses, each a list of variables that are negated when negative.</summary>
    public IReadOnlyList<int[]> Clauses => _clauses;

    /// <summary>Reads the input word off an assignment that satisfies the clauses.</summary>
    /// <param name="assignment">The value of each variable.</param>
    /// <returns>An input of the allowed form that the machine accepts.</returns>
    public string InputOf(IReadOnlyDictionary<int, bool> assignment)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        return string.Concat(Enumerable.Range(0, _inputLength).Select(place => _symbols[
            Enumerable.Range(0, _symbols.Length).First(symbol => assignment.TryGetValue(Symbol(0, place - _leftmost, symbol), out var holds) && holds)]));
    }

    // What the head does not touch stays. Under the head the rule for the state and the symbol says what comes next, and a machine
    // that has halted stays as it is.
    private void AddStep(ITuringMachine machine, int time, int cell)
    {
        for (var symbol = 0; symbol < _symbols.Length; symbol++)
        {
            _clauses.Add([Head(time, cell), -Symbol(time, cell, symbol), Symbol(time + 1, cell, symbol)]);

            // The head cannot reach the cells further away than the time, so it never leaves the table.
            for (var state = 0; state < _states && Math.Abs(cell + _leftmost) <= time; state++)
            {
                var next = machine.IsHalting(state)
                    ? new TuringTransition(state, _symbols[symbol], 0)
                    : machine.Transition(state, _symbols[symbol]);
                int[] unless = [-Head(time, cell), -State(time, state), -Symbol(time, cell, symbol)];
                _clauses.Add([.. unless, State(time + 1, next.NextState)]);
                _clauses.Add([.. unless, Symbol(time + 1, cell, IndexOf(next.WriteSymbol))]);
                _clauses.Add([.. unless, Head(time + 1, cell + next.HeadMove)]);
            }
        }
    }

    private void ExactlyOne(int[] variables)
    {
        _clauses.Add(variables);
        _clauses.AddRange(from first in variables from second in variables where first < second select (int[])[-first, -second]);
    }

    private int IndexOf(char symbol) =>
        Array.IndexOf(_symbols, symbol) is >= 0 and var index ? index : throw new ArgumentException($"'{symbol}' is not among the symbols.");

    // The variables of one time stand together: first the states, then the head's places, then the symbols of the cells.
    private int State(int time, int state) => (time * (_states + (_cells * (1 + _symbols.Length)))) + state + 1;

    private int Head(int time, int cell) => State(time, _states) + cell;

    private int Symbol(int time, int cell, int symbol) => Head(time, _cells) + (cell * _symbols.Length) + symbol;
}
