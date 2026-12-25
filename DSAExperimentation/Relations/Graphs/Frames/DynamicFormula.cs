using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Orders.FixedPoints;

namespace DSAExperimentation.Relations.Graphs.Frames;

/// <summary>A formula of propositional dynamic logic, which speaks about what programs do.</summary>
[TermFamily]
public abstract partial record DynamicFormula;

/// <summary>A fact that a state has or has not.</summary>
/// <param name="Name">The fact's name.</param>
public sealed record DynamicAtom([Occurrence] string Name) : DynamicFormula;

/// <summary>Negation.</summary>
/// <param name="Inner">The negated formula.</param>
public sealed record DynamicNot(DynamicFormula Inner) : DynamicFormula;

/// <summary>Conjunction.</summary>
/// <param name="Left">The left conjunct.</param>
/// <param name="Right">The right conjunct.</param>
public sealed record DynamicAnd(DynamicFormula Left, DynamicFormula Right) : DynamicFormula;

/// <summary>The formula [program]φ: however the program ends, φ holds then.</summary>
/// <param name="Program">The program.</param>
/// <param name="After">What holds afterwards.</param>
public sealed record DynamicBox(DynamicProgram Program, DynamicFormula After) : DynamicFormula;

/// <summary>A program, which can end in several states or in none.</summary>
public abstract record DynamicProgram
{
    /// <summary>The program that runs a body as long as a condition holds.</summary>
    /// <param name="condition">The condition.</param>
    /// <param name="body">The body.</param>
    /// <returns>(condition?; body)*; ¬condition?.</returns>
    public static DynamicProgram While(DynamicFormula condition, DynamicProgram body) =>
        new SequenceProgram(new RepeatProgram(new SequenceProgram(new TestProgram(condition), body)), new TestProgram(new DynamicNot(condition)));
}

/// <summary>A program given by its steps.</summary>
/// <param name="Name">The program's name.</param>
public sealed record StepProgram(string Name) : DynamicProgram;

/// <summary>One program after another.</summary>
/// <param name="First">The program run first.</param>
/// <param name="Second">The program run next.</param>
public sealed record SequenceProgram(DynamicProgram First, DynamicProgram Second) : DynamicProgram;

/// <summary>Either of two programs.</summary>
/// <param name="First">One program.</param>
/// <param name="Second">The other.</param>
public sealed record ChoiceProgram(DynamicProgram First, DynamicProgram Second) : DynamicProgram;

/// <summary>A program run any number of times, also none.</summary>
/// <param name="Body">The repeated program.</param>
public sealed record RepeatProgram(DynamicProgram Body) : DynamicProgram;

/// <summary>A program that does nothing where a condition holds and has no way to end elsewhere.</summary>
/// <param name="Condition">The condition.</param>
public sealed record TestProgram(DynamicFormula Condition) : DynamicProgram;
