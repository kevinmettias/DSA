namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

/// <summary>One step of a straight-line program.</summary>
/// <param name="Operation">What it does.</param>
/// <param name="First">The position of the input, the value of the constant, or the place of the step with the first value.</param>
/// <param name="Second">The place of the step with the second value, and 0 for an input and a constant.</param>
public readonly record struct StraightLineStep(ArithmeticOperation Operation, long First, long Second = 0);
