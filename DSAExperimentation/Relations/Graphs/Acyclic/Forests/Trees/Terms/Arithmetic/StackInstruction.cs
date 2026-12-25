namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

/// <summary>What one instruction of a stack program does.</summary>
public enum StackOperation
{
    /// <summary>Puts an input on the stack.</summary>
    Input,

    /// <summary>Puts a constant on the stack.</summary>
    Constant,

    /// <summary>Puts the sum of the two upper values in their place.</summary>
    Add,

    /// <summary>Puts the second value less the upper one in their place.</summary>
    Subtract,

    /// <summary>Puts the product of the two upper values in their place.</summary>
    Multiply,

    /// <summary>Puts the second value divided by the upper one in their place.</summary>
    Divide,
}

/// <summary>One instruction of a stack program.</summary>
/// <param name="Operation">What it does.</param>
/// <param name="Operand">The position of the input or the value of the constant, and 0 for the four operations.</param>
public readonly record struct StackInstruction(StackOperation Operation, long Operand = 0);
