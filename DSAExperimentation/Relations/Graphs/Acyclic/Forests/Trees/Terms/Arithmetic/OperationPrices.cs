namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

/// <summary>What each kind of node of a formula costs, in a unit that the caller chooses.</summary>
/// <param name="Variable">Reading an input.</param>
/// <param name="Constant">Making a constant.</param>
/// <param name="Sum">One addition.</param>
/// <param name="Difference">One subtraction.</param>
/// <param name="Product">One multiplication.</param>
/// <param name="Quotient">One division.</param>
public readonly record struct OperationPrices(
    double Variable, double Constant, double Sum, double Difference, double Product, double Quotient)
{
    /// <summary>The prices that count operations: 1 for each, and nothing for an input or a constant.</summary>
    public static OperationPrices Each => new(0, 0, 1, 1, 1, 1);
}
