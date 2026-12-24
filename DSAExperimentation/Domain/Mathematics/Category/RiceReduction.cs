namespace DSAExperimentation.Domain.Mathematics.Category;

// The program that the proof of Rice's theorem builds. It ignores its own input at first and runs a machine on a
// fixed word; only when that halts does it go on as the target program. So it computes what the target computes when
// the machine halts on the word, and nothing otherwise. A decision procedure for any property that separates the
// target from the program that never halts would therefore decide halting, which nothing does.
/// <summary>Reduces halting of a machine on a word to a property of what a program computes.</summary>
/// <param name="machine">The machine whose halting is in question.</param>
/// <param name="word">The word that the machine runs on.</param>
/// <param name="target">The program to behave like once the machine has halted.</param>
public sealed class RiceReduction(ITuringMachine machine, string word, ITuringMachine target)
{
    /// <summary>Runs the built program.</summary>
    /// <param name="input">The program's input.</param>
    /// <param name="stepLimit">The number of steps for both machines together.</param>
    /// <returns>The target's run on the input, or a run that has not halted.</returns>
    public TuringMachineRun Run(string input, int stepLimit)
    {
        var first = TuringMachineSimulator.Run(machine, word, stepLimit);

        if (!first.Halted)
        {
            return new TuringMachineRun(input, target.StartState, false, first.Steps);
        }

        var second = TuringMachineSimulator.Run(target, input, stepLimit - first.Steps);
        return second with { Steps = first.Steps + second.Steps };
    }

    /// <summary>Whether a property tells the target from the program that never halts.</summary>
    /// <param name="property">A property of a program, given as its run on an input within a step limit.</param>
    /// <returns>True when exactly one of the two has the property.</returns>
    public bool IsSeparatedBy(Func<Func<string, int, TuringMachineRun>, bool> property)
    {
        ArgumentNullException.ThrowIfNull(property);
        return property(RunTarget) != property(NeverHalt);
    }

    /// <summary>Answers whether the machine halts on the word by asking about a property of the built program.</summary>
    /// <param name="property">A property that separates the target from the program that never halts.</param>
    /// <returns>True when the built program sides with the target.</returns>
    public bool HaltsAccordingTo(Func<Func<string, int, TuringMachineRun>, bool> property)
    {
        if (!IsSeparatedBy(property))
        {
            throw new ArgumentException("The property holds for both programs or for neither.", nameof(property));
        }

        return property(Run) == property(RunTarget);
    }

    private TuringMachineRun RunTarget(string input, int stepLimit) =>
        TuringMachineSimulator.Run(target, input, stepLimit);

    private TuringMachineRun NeverHalt(string input, int stepLimit) =>
        new(input, target.StartState, false, stepLimit);
}
