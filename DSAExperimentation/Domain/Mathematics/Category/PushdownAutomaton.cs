namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A pushdown automaton transition rule.</summary>
/// <param name="State">The current state.</param>
/// <param name="Input">The consumed input symbol, or null for an epsilon transition.</param>
/// <param name="Top">The stack top symbol popped.</param>
/// <param name="NextState">The next state.</param>
/// <param name="Push">The reversed symbols pushed onto the stack.</param>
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

    /// <summary>Decides membership by breadth-first search over configurations.</summary>
    /// <param name="input">The input string.</param>
    /// <returns>True when the automaton accepts the input.</returns>
    public bool Accepts(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var startStack = "Z";
        var visited = new HashSet<string>();
        var queue = new Queue<(int State, int Position, string Stack)>();
        queue.Enqueue((StartState, 0, startStack));
        visited.Add($"{StartState}|0|{startStack}");

        while (queue.Count > 0)
        {
            var (state, position, stack) = queue.Dequeue();
            if (position == input.Length && Accepting.Contains(state))
            {
                return true;
            }

            if (stack.Length == 0)
            {
                continue;
            }

            var top = stack[0];
            foreach (var transition in _transitions)
            {
                if (transition.State != state || transition.Top != top)
                {
                    continue;
                }

                var nextPosition = position;
                if (transition.Input.HasValue)
                {
                    if (position >= input.Length || input[position] != transition.Input.Value)
                    {
                        continue;
                    }

                    nextPosition++;
                }

                var nextStack = transition.Push + stack[1..];
                var key = $"{transition.NextState}|{nextPosition}|{nextStack}";
                if (visited.Add(key))
                {
                    queue.Enqueue((transition.NextState, nextPosition, nextStack));
                }
            }
        }

        return false;
    }
}
