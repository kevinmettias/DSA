using DSAExperimentation.Relations.Orders.Lattices;
using DSAExperimentation.Relations.Orders.Ordinals;

namespace DSAExperimentation.Relations.Orders.FixedPoints;

// Program semantics on a finite interval abstraction: alpha maps a concrete value set to its hull
// interval and gamma maps an interval back to the universe points it contains, forming a Galois
// connection; a static analysis is the ascending Kleene fixed point of a monotone transfer function.
// Hoare logic uses weakest preconditions over a tiny imperative language.
/// <summary>The interval abstraction's alpha/gamma adjoint pair and Kleene iteration.</summary>
public static class IntervalAbstraction
{
    /// <summary>Maps a concrete set of integers to its enclosing interval.</summary>
    /// <param name="values">The concrete values.</param>
    /// <returns>The hull interval, or empty for the empty set.</returns>
    public static Interval Alpha(IEnumerable<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var array = values.ToArray();
        return array.Length == 0
            ? Interval.Empty
            : Interval.Of(array.Min(), array.Max());
    }

    /// <summary>Maps an abstract interval to the universe points it contains.</summary>
    /// <param name="interval">The abstract interval.</param>
    /// <param name="minimum">The smallest universe value.</param>
    /// <param name="maximum">The largest universe value.</param>
    /// <returns>The concretization set.</returns>
    public static int[] Gamma(Interval interval, int minimum, int maximum)
    {
        if (interval.IsEmpty)
        {
            return [];
        }

        var values = new List<int>();
        for (long value = minimum; value <= maximum; value++)
        {
            if (interval.Contains(value))
            {
                values.Add((int)value);
            }
        }

        return [.. values];
    }

    /// <summary>Iterates a monotone transfer function from an initial abstract state until stable.</summary>
    /// <param name="initial">The initial abstract state.</param>
    /// <param name="transfer">The monotone transfer function.</param>
    /// <param name="maximumSteps">The iteration guard.</param>
    /// <returns>The reached fixed point.</returns>
    public static Interval LeastFixedPoint(Interval initial, Func<Interval, Interval> transfer, int maximumSteps = 1000)
    {
        ArgumentNullException.ThrowIfNull(transfer);
        var current = initial;

        for (var step = 0; step < maximumSteps; step++)
        {
            var next = Interval.Join(current, transfer(current));
            if (next == current)
            {
                return current;
            }

            current = next;
        }

        throw new InvalidOperationException("The abstract transfer function did not stabilize.");
    }
}

/// <summary>An imperative program statement over an integer state.</summary>
public abstract record ProgramStatement;

/// <summary>An assignment x := expression.</summary>
/// <param name="Variable">The assigned variable.</param>
/// <param name="Expression">The expression evaluated in the prior state.</param>
public sealed record Assign(string Variable, Func<IReadOnlyDictionary<string, int>, int> Expression) : ProgramStatement;

/// <summary>Sequential composition.</summary>
/// <param name="First">The first statement.</param>
/// <param name="Second">The second statement.</param>
public sealed record Sequence(ProgramStatement First, ProgramStatement Second) : ProgramStatement;

/// <summary>A conditional branch.</summary>
/// <param name="Condition">The branch condition.</param>
/// <param name="Then">The true branch.</param>
/// <param name="Else">The false branch.</param>
public sealed record If(
    Func<IReadOnlyDictionary<string, int>, bool> Condition,
    ProgramStatement Then,
    ProgramStatement Else) : ProgramStatement;

/// <summary>A while loop.</summary>
/// <param name="Condition">The loop condition.</param>
/// <param name="Body">The loop body.</param>
public sealed record While(
    Func<IReadOnlyDictionary<string, int>, bool> Condition,
    ProgramStatement Body) : ProgramStatement;

/// <summary>Weakest-precondition Hoare logic and bounded execution for the tiny imperative language.</summary>
public static class HoareLogic
{
    /// <summary>Computes the weakest precondition for postcondition Q.</summary>
    /// <param name="statement">The program statement.</param>
    /// <param name="postcondition">The postcondition predicate.</param>
    /// <returns>The weakest precondition predicate.</returns>
    public static Func<IReadOnlyDictionary<string, int>, bool> WeakestPrecondition(
        ProgramStatement statement, Func<IReadOnlyDictionary<string, int>, bool> postcondition)
    {
        ArgumentNullException.ThrowIfNull(statement);
        ArgumentNullException.ThrowIfNull(postcondition);

        return statement switch
        {
            Assign assign => state =>
            {
                var updated = new Dictionary<string, int>(state, StringComparer.Ordinal)
                {
                    [assign.Variable] = assign.Expression(state),
                };
                return postcondition(updated);
            },
            Sequence sequence => WeakestPrecondition(
                sequence.First, WeakestPrecondition(sequence.Second, postcondition)),
            If branch => state => branch.Condition(state)
                ? WeakestPrecondition(branch.Then, postcondition)(state)
                : WeakestPrecondition(branch.Else, postcondition)(state),
            While => throw new NotSupportedException("Weakest preconditions for while need a loop invariant."),
            _ => throw new NotSupportedException("Unknown statement."),
        };
    }

    /// <summary>Checks whether a Hoare triple holds on every state in a finite population.</summary>
    /// <param name="statement">The program statement.</param>
    /// <param name="precondition">The precondition predicate.</param>
    /// <param name="postcondition">The postcondition predicate.</param>
    /// <param name="states">The states to check.</param>
    /// <returns>True when execution preserves the postcondition.</returns>
    public static bool IsValid(
        ProgramStatement statement,
        Func<IReadOnlyDictionary<string, int>, bool> precondition,
        Func<IReadOnlyDictionary<string, int>, bool> postcondition,
        IEnumerable<IReadOnlyDictionary<string, int>> states)
    {
        foreach (var state in states)
        {
            if (precondition(state)
                && !postcondition(Execute(statement, state, maximumSteps: 1000)))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Executes a statement for the listed steps.</summary>
    /// <param name="statement">The program statement.</param>
    /// <param name="state">The initial state.</param>
    /// <param name="maximumSteps">The step bound.</param>
    /// <returns>The final state.</returns>
    public static IReadOnlyDictionary<string, int> Execute(
        ProgramStatement statement, IReadOnlyDictionary<string, int> state, int maximumSteps = 1000)
    {
        ArgumentNullException.ThrowIfNull(statement);
        ArgumentNullException.ThrowIfNull(state);
        var current = new Dictionary<string, int>(state, StringComparer.Ordinal);
        var steps = 0;

        void Run(ProgramStatement program)
        {
            switch (program)
            {
                case Assign assign:
                    current[assign.Variable] = assign.Expression(current);
                    break;
                case Sequence sequence:
                    Run(sequence.First);
                    Run(sequence.Second);
                    break;
                case If branch:
                    Run(branch.Condition(current) ? branch.Then : branch.Else);
                    break;
                case While loop:
                    while (loop.Condition(current))
                    {
                        if (++steps > maximumSteps)
                        {
                            throw new InvalidOperationException("Execution exceeded the step bound.");
                        }

                        Run(loop.Body);
                    }

                    break;
            }
        }

        Run(statement);
        return current;
    }
}
