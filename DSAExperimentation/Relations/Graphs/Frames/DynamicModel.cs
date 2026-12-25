namespace DSAExperimentation.Relations.Graphs.Frames;

// [p]S is the set of states from which p can only end in S. For compound programs it follows from the parts: [p; q]S = [p][q]S,
// [p ∪ q]S = [p]S ∩ [q]S and [φ?]S is S with all states without φ. [p*]S is the largest part of S that p does not leave.
/// <summary>States with facts and programs, on which the formulas of dynamic logic are true or false.</summary>
/// <param name="stateCount">The number of states.</param>
/// <param name="programs">For each program that is given by its steps and each state, the states it can end in.</param>
/// <param name="facts">For each fact, whether each state has it.</param>
public sealed class DynamicModel(
    int stateCount,
    IReadOnlyDictionary<string, int[][]> programs,
    IReadOnlyDictionary<string, bool[]> facts)
{
    /// <summary>The number of states.</summary>
    public int StateCount => stateCount;

    /// <summary>The states where a formula holds.</summary>
    /// <param name="formula">The formula.</param>
    /// <returns>For each state, whether the formula holds there.</returns>
    public bool[] Holds(DynamicFormula formula)
    {
        ArgumentNullException.ThrowIfNull(formula);
        return formula.Fold(new States(this, facts));
    }

    /// <summary>The states from which a program can only end in given ones.</summary>
    /// <param name="program">The program.</param>
    /// <param name="target">For each state, whether it is one of the given ones.</param>
    /// <returns>For each state, whether no run from there ends elsewhere.</returns>
    public bool[] AlwaysEndsIn(DynamicProgram program, bool[] target)
    {
        ArgumentNullException.ThrowIfNull(target);

        switch (program)
        {
            case StepProgram step:
                return [.. programs[step.Name].Select(ends => Array.TrueForAll(ends, end => target[end]))];
            case SequenceProgram sequence:
                return AlwaysEndsIn(sequence.First, AlwaysEndsIn(sequence.Second, target));
            case ChoiceProgram choice:
                return Both(AlwaysEndsIn(choice.First, target), AlwaysEndsIn(choice.Second, target));
            case TestProgram test:
                return [.. Holds(test.Condition).Zip(target, (holds, reached) => !holds || reached)];
            case RepeatProgram repeat:
                for (var kept = target; ;)
                {
                    var next = Both(kept, AlwaysEndsIn(repeat.Body, kept));

                    if (next.AsSpan().SequenceEqual(kept))
                    {
                        return kept;
                    }

                    kept = next;
                }

            default:
                throw new ArgumentException("Unknown program.", nameof(program));
        }
    }

    /// <summary>The states a program can end in.</summary>
    /// <param name="program">The program.</param>
    /// <param name="start">The state it starts in.</param>
    /// <returns>The states, in order.</returns>
    public int[] Ends(DynamicProgram program, int start) =>
        [.. Enumerable.Range(0, stateCount).Where(end => !AlwaysEndsIn(program, [.. Enumerable.Range(0, stateCount).Select(state => state != end)])[start])];

    private static bool[] Both(bool[] left, bool[] right) => [.. left.Zip(right, (first, second) => first && second)];

    private sealed class States(DynamicModel model, IReadOnlyDictionary<string, bool[]> facts) : DynamicFormula.IReading<bool[]>
    {
        public bool[] DynamicAtom(string name) => facts[name];

        public bool[] DynamicNot(bool[] inner) => [.. inner.Select(holds => !holds)];

        public bool[] DynamicAnd(bool[] left, bool[] right) => Both(left, right);

        public bool[] DynamicBox(DynamicProgram program, bool[] after) => model.AlwaysEndsIn(program, after);
    }
}
