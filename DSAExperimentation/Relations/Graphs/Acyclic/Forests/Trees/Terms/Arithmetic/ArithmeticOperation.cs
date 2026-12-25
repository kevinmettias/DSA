namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

/// <summary>What one step of a compiled formula does.</summary>
public enum ArithmeticOperation
{
    /// <summary>Takes an input.</summary>
    Input,

    /// <summary>Gives a constant.</summary>
    Constant,

    /// <summary>Adds two values.</summary>
    Add,

    /// <summary>Takes the second value from the first.</summary>
    Subtract,

    /// <summary>Multiplies two values.</summary>
    Multiply,

    /// <summary>Divides the first value by the second.</summary>
    Divide,
}
