using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Transitions.Machines;

// Tiles with a word above and a word below, each in any number. The problem is to lay some in a row so that the whole word
// above equals the whole word below. No algorithm decides whether that is possible, and this type holds both halves of the
// reason that no algorithm decides whether two context-free languages are equal. From a Turing machine and its input it
// makes tiles that have a solution exactly when the machine halts. From tiles it makes a pushdown automaton that accepts
// every word but the written-out solutions, so it accepts every word exactly when the tiles have none.
/// <summary>An instance of Post's correspondence problem.</summary>
public sealed class PostCorrespondence
{
    // The private characters of Unicode stand for what is no letter: machine states and marks, then the numbers of tiles.
    private const char FirstState = '\uE000';
    private const char Bar = '\uE800';
    private const char Star = '\uE801';
    private const char End = '\uE802';
    private const char FirstNumber = '\uEA00';
    private const char Separator = '\uF8FF';

    private readonly (string Top, string Bottom)[] _tiles;

    /// <summary>Creates an instance.</summary>
    /// <param name="tiles">The word above and the word below on each kind of tile.</param>
    public PostCorrespondence(IEnumerable<(string Top, string Bottom)> tiles)
    {
        ArgumentNullException.ThrowIfNull(tiles);
        _tiles = [.. tiles];
        if (_tiles.Length == 0 || _tiles.Length >= Separator - FirstNumber
            || _tiles.Any(tile => (tile.Top + tile.Bottom).Any(letter => letter is >= FirstNumber and <= Separator)))
        {
            throw new ArgumentException("There must be tiles, and their letters may not be the marks for tile numbers.", nameof(tiles));
        }
    }

    /// <summary>The word above and the word below on each kind of tile.</summary>
    public IReadOnlyList<(string Top, string Bottom)> Tiles => _tiles;

    /// <summary>Every symbol that a written-out solution can contain.</summary>
    public IReadOnlyList<char> Symbols =>
        [.. _tiles.Select((_, tile) => Number(tile)), Separator, .. _tiles.SelectMany(tile => tile.Top + tile.Bottom).Distinct().Order()];

    // A row of tiles is worth going on with only when the word on one side starts with the word on the other. Only the
    // part by which the longer one sticks out matters then, so each such part is followed once.
    /// <summary>Looks for a shortest solution.</summary>
    /// <param name="longest">The largest number of tiles to lay.</param>
    /// <returns>The tiles of the row, or null when no row of at most that length is a solution.</returns>
    public IReadOnlyList<int>? FindSolution(int longest)
    {
        var start = (OnTop: true, Over: string.Empty);
        var reached = new Dictionary<(bool OnTop, string Over), ((bool OnTop, string Over) From, int Tile)>();
        var ends = new List<(bool OnTop, string Over)> { start };
        for (var length = 1; length <= longest && ends.Count > 0; length++)
        {
            var next = new List<(bool OnTop, string Over)>();
            foreach (var end in ends)
            {
                for (var tile = 0; tile < _tiles.Length; tile++)
                {
                    if (Lay(end, tile) is { } longer && reached.TryAdd(longer, (end, tile)))
                    {
                        if (longer.Over.Length == 0)
                        {
                            return RowTo(end, tile);
                        }

                        next.Add(longer);
                    }
                }
            }

            ends = next;
        }

        return null;

        IReadOnlyList<int> RowTo((bool OnTop, string Over) end, int last)
        {
            var row = new List<int> { last };
            while (end != start)
            {
                (end, var tile) = reached[end];
                row.Add(tile);
            }

            row.Reverse();
            return row;
        }
    }

    /// <summary>Says whether a row of tiles is a solution.</summary>
    /// <param name="row">The tiles in order.</param>
    /// <returns>True when there is a tile and the word above equals the word below.</returns>
    public bool IsSolution(IReadOnlyList<int> row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return row.Count > 0 && string.Concat(row.Select(tile => _tiles[tile].Top)) == string.Concat(row.Select(tile => _tiles[tile].Bottom));
    }

    /// <summary>Writes a row of tiles out: the numbers of the tiles from last to first, a mark, and the word above.</summary>
    /// <param name="row">The tiles in order.</param>
    /// <returns>The text.</returns>
    public string Write(IReadOnlyList<int> row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return string.Concat(row.Reverse().Select(Number)) + Separator + string.Concat(row.Select(tile => _tiles[tile].Top));
    }

    // The automaton first guesses the side on which the text goes wrong. It stacks the numbers, so that the first tile
    // comes to the top at the mark, and then compares the rest with the words on that side, tile by tile. It accepts at
    // the first difference. A text that agrees with both sides is a written-out solution, and only that has no guess left.
    /// <summary>Makes the pushdown automaton that accepts every text except the written-out solutions.</summary>
    /// <returns>The automaton. It accepts all words over the symbols exactly when the instance has no solution.</returns>
    public PushdownAutomaton AllButSolutions()
    {
        const char bottom = 'Z';
        const int wrong = 1;
        const int tooShort = 2;
        var symbols = Symbols;

        // On the stack a letter of a tile is kept apart from the bottom mark by standing in the range of the marks' twins.
        var letters = symbols.Skip(_tiles.Length + 1).ToArray();
        var stacked = letters.Select((letter, index) => (letter, Twin: (char)(index + 1))).ToDictionary(pair => pair.letter, pair => pair.Twin);
        var tops = symbols.Take(_tiles.Length).Append(bottom).Concat(stacked.Values).ToArray();
        var moves = new List<PushdownTransition>();
        moves.AddRange(symbols.SelectMany(symbol => tops.Select(top => new PushdownTransition(wrong, symbol, top, wrong, top.ToString()))));
        foreach (var (side, words) in new[] { _tiles.Select(tile => tile.Top), _tiles.Select(tile => tile.Bottom) }.Index())
        {
            var (numbers, comparing) = (3 + (2 * side), 4 + (2 * side));
            moves.Add(new PushdownTransition(0, null, bottom, numbers, bottom.ToString()));
            foreach (var top in tops.Take(_tiles.Length + 1))
            {
                moves.AddRange(symbols.Take(_tiles.Length).Select(number => new PushdownTransition(numbers, number, top, numbers, $"{number}{top}")));
                moves.Add(new PushdownTransition(numbers, Separator, top, top == bottom ? wrong : comparing, top.ToString()));
                moves.AddRange(letters.Select(letter => new PushdownTransition(numbers, letter, top, wrong, top.ToString())));
            }

            foreach (var (tile, word) in words.Index())
            {
                moves.Add(new PushdownTransition(comparing, null, Number(tile), comparing, string.Concat(word.Select(letter => stacked[letter]))));
            }

            moves.AddRange(symbols.Select(symbol => new PushdownTransition(comparing, symbol, bottom, wrong, bottom.ToString())));
            foreach (var (letter, twin) in stacked)
            {
                moves.Add(new PushdownTransition(comparing, letter, twin, comparing, string.Empty));
                moves.Add(new PushdownTransition(comparing, null, twin, tooShort, string.Empty));
                moves.AddRange(symbols.Where(symbol => symbol != letter).Select(symbol =>
                    new PushdownTransition(comparing, symbol, twin, wrong, twin.ToString())));
            }
        }

        return new PushdownAutomaton(moves, startState: 0, accepting: new HashSet<int> { 0, wrong, tooShort, 3, 5 });
    }

    // Both words spell the run of the machine, one configuration after the other, and the word below is always one
    // configuration ahead. The tiles copy a configuration except around the head, where they carry out the transition.
    // When a bar is copied, blanks may be added next to it, which gives the tape as much room as the run needs. The bar
    // before the second configuration belongs to the first tile, so the first configuration has two blanks on the left, for
    // two steps that way. A halting state eats the rest of the tape, and only then can the word above catch up. The stars
    // force the first tile.
    /// <summary>Makes tiles that have a solution exactly when a machine halts.</summary>
    /// <param name="machine">The machine.</param>
    /// <param name="stateCount">The number of its states, which are 0, 1, 2 and so on.</param>
    /// <param name="alphabet">The symbols that it reads and writes, apart from the blank.</param>
    /// <param name="input">The word on the tape at the start.</param>
    /// <returns>The instance.</returns>
    public static PostCorrespondence OfHalting(ITuringMachine machine, int stateCount, IEnumerable<char> alphabet, string input)
    {
        ArgumentNullException.ThrowIfNull(machine);
        ArgumentNullException.ThrowIfNull(alphabet);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stateCount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(stateCount, Bar - FirstState);
        char[] symbols = [.. alphabet.Append(machine.Blank).Distinct()];
        var (bar, blank) = (Bar.ToString(), machine.Blank.ToString());
        var tiles = new List<(string Top, string Bottom)>
        {
            (bar, bar), (bar, blank + bar), (bar, bar + blank), (bar, blank + bar + blank),
        };
        tiles.AddRange(symbols.Select(symbol => (symbol.ToString(), symbol.ToString())));
        for (var state = 0; state < stateCount; state++)
        {
            foreach (var symbol in symbols)
            {
                var head = State(state);
                if (machine.IsHalting(state))
                {
                    tiles.Add(($"{symbol}{head}", $"{head}"));
                    tiles.Add(($"{head}{symbol}", $"{head}"));
                    continue;
                }

                var (next, written, move) = machine.Transition(state, symbol);
                tiles.AddRange(move switch
                {
                    0 => [($"{head}{symbol}", $"{State(next)}{written}")],
                    > 0 => [($"{head}{symbol}", $"{written}{State(next)}")],
                    _ => symbols.Select(left => ($"{left}{head}{symbol}", $"{State(next)}{left}{written}")),
                });
            }
        }

        var first = $"{bar}{blank}{blank}{State(machine.StartState)}{input}{blank}{bar}";
        return new PostCorrespondence(
        [
            ($"{Star}{bar}", Before(first) + Star),
            .. tiles.Select(tile => (Before(tile.Top), After(tile.Bottom))),
            .. Enumerable.Range(0, stateCount).Where(machine.IsHalting).Select(state =>
                (Before($"{State(state)}{bar}{bar}") + Star + End, After(bar) + End)),
        ]);

        static char State(int state) => (char)(FirstState + state);

        static string Before(string word) => string.Concat(word.Select(letter => $"{Star}{letter}"));

        static string After(string word) => string.Concat(word.Select(letter => $"{letter}{Star}"));
    }

    private static char Number(int tile) => (char)(FirstNumber + tile);

    private (bool OnTop, string Over)? Lay((bool OnTop, string Over) end, int tile)
    {
        var top = (end.OnTop ? end.Over : string.Empty) + _tiles[tile].Top;
        var below = (end.OnTop ? string.Empty : end.Over) + _tiles[tile].Bottom;
        return top.StartsWith(below, StringComparison.Ordinal) ? (true, top[below.Length..])
            : below.StartsWith(top, StringComparison.Ordinal) ? (false, below[top.Length..])
            : null;
    }
}
