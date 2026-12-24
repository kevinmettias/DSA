using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class RiceReductionTests
{
    private const int StepLimit = 100;

    [Fact]
    public void BuiltProgram_BehavesLikeTheTargetExactlyWhenTheMachineHalts()
    {
        var halts = new RiceReduction(ScriptedTuringMachine.HaltsOnA, "a", ScriptedTuringMachine.WritesX);
        var diverges = new RiceReduction(ScriptedTuringMachine.HaltsOnA, "b", ScriptedTuringMachine.WritesX);

        Assert.Equal(new TuringMachineRun("xb", 1, true, 2), halts.Run("bb", StepLimit));
        Assert.False(diverges.Run("bb", StepLimit).Halted);
        Assert.False(halts.Run("bb", 1).Halted);
    }

    // Each of these properties of what a program computes would decide halting.
    [Fact]
    public void AnySeparatingProperty_AnswersTheHaltingQuestion()
    {
        Func<Func<string, int, TuringMachineRun>, bool>[] properties =
        [
            program => program("b", StepLimit).Halted,
            program => !program("", StepLimit).Halted,
            program => program("bb", StepLimit) is { Halted: true, Tape: "xb" },
        ];

        Assert.All(properties, property =>
        {
            Assert.True(On("a").HaltsAccordingTo(property));
            Assert.False(On("b").HaltsAccordingTo(property));
            Assert.False(On("").HaltsAccordingTo(property));
        });

        static RiceReduction On(string word) => new(ScriptedTuringMachine.HaltsOnA, word, ScriptedTuringMachine.WritesX);
    }

    // The target always changes the tape, so "halts on b and leaves it alone" fails for it as well as for a program that
    // never halts, and says nothing about halting.
    [Fact]
    public void PropertyThatDoesNotSeparate_IsRefused()
    {
        var reduction = new RiceReduction(ScriptedTuringMachine.HaltsOnA, "a", ScriptedTuringMachine.WritesX);

        Assert.False(reduction.IsSeparatedBy(_ => true));
        Assert.False(reduction.IsSeparatedBy(program => program("b", StepLimit) is { Halted: true, Tape: "b" }));
        Assert.True(reduction.IsSeparatedBy(program => program("b", StepLimit).Halted));
        Assert.Throws<ArgumentException>(() => reduction.HaltsAccordingTo(_ => true));
    }
}
