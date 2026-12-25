namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// The operation of an instruction that takes two values finds them on top of the stack, the second one uppermost, and
// leaves its result in their place. An input and a constant are put on top.
/// <summary>One instruction of a stack program.</summary>
/// <param name="Operation">What it does.</param>
/// <param name="Operand">The position of the input or the value of the constant, and 0 for the four operations.</param>
public readonly record struct StackInstruction(ArithmeticOperation Operation, long Operand = 0);
