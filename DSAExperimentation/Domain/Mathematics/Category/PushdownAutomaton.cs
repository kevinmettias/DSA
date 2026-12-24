namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A pushdown automaton transition rule.</summary>
/// <param name="State">The current state.</param>
/// <param name="Input">The consumed input symbol, or null for an epsilon transition.</param>
/// <param name="Top">The stack top symbol popped.</param>
/// <param name="NextState">The next state.</param>
/// <param name="Push">The symbols that replace it, the new top first.</param>
public sealed record PushdownTransition(
    int State, char? Input, char Top, int NextState, string Push);

/// <summary>A nondeterministic pushdown automaton accepting by final state.</summary>
public sealed class PushdownAutomaton
{
    private readonly IReadOnlyList<PushdownTransition> _transitions;

    /// <summary>Creates a pushdown automaton.</summary>
    /// <param name="transitions">The transition rules.</param>
    /// <param name="startState">The start state.</param>
    /// <param name="accepting">The accepting states.</param>
    public PushdownAutomaton(
        IReadOnlyList<PushdownTransition> transitions, int startState, IReadOnlySet<int> accepting)
    {
        _transitions = transitions;
        StartState = startState;
        Accepting = accepting;
    }

    /// <summary>The start state.</summary>
    public int StartState { get; }

    /// <summary>The accepting states.</summary>
    public IReadOnlySet<int> Accepting { get; }

    // Epsilon moves can grow the stack without end, so whole stacks cannot be searched. What happens while one symbol
    // is on top does not depend on the symbols beneath it. The search therefore keeps, for each symbol and the place
    // where it came to the top, the places where it can be gone again. Those are finitely many.
    /// <summary>Decides membership by tabulating where each stack symbol can be popped.</summary>
    /// <param name="input">The input string.</param>
    /// <returns>True when the automaton accepts the input.</returns>
    public bool Accepts(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var start = new Place(StartState, 0);
        var popped = new Dictionary<Frame, HashSet<Place>>();
        var waiting = new Dictionary<Frame, List<(Frame Frame, string Left)>>();
        var seen = new HashSet<(Frame Frame, Place At, string Left)>();
        var pending = new Queue<(Frame Frame, Place At, string Left)>();
        Open(new Frame(start, 'Z'));

        if (IsAccepting(start))
        {
            return true;
        }

        while (pending.TryDequeue(out var step))
        {
            var (frame, at, rest) = step;
            if (IsAccepting(at))
            {
                return true;
            }

            if (rest.Length == 0)
            {
                popped[frame].Add(at);
                foreach (var (caller, callerRest) in waiting[frame])
                {
                    Continue(caller, at, callerRest);
                }

                continue;
            }

            var inner = new Frame(at, rest[0]);
            Open(inner);
            waiting[inner].Add((frame, rest[1..]));
            foreach (var place in popped[inner])
            {
                Continue(frame, place, rest[1..]);
            }
        }

        return false;

        bool IsAccepting(Place place) => place.Position == input.Length && Accepting.Contains(place.State);

        // The first time a symbol comes to the top at a place, takes every move it allows there.
        void Open(Frame frame)
        {
            if (!popped.TryAdd(frame, []))
            {
                return;
            }

            waiting[frame] = [];
            var ((state, position), top) = frame;
            foreach (var transition in _transitions)
            {
                var reads = transition.Input is { } symbol && position < input.Length && input[position] == symbol;
                if (transition.State == state && transition.Top == top && (reads || transition.Input is null))
                {
                    Continue(frame, new Place(transition.NextState, reads ? position + 1 : position), transition.Push);
                }
            }
        }

        // Within the frame, the automaton is at a place with these symbols left of what replaced the frame's own.
        void Continue(Frame frame, Place at, string rest)
        {
            if (seen.Add((frame, at, rest)))
            {
                pending.Enqueue((frame, at, rest));
            }
        }
    }

    private readonly record struct Place(int State, int Position);

    private readonly record struct Frame(Place Start, char Top);
}
