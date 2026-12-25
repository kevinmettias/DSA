namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

/// <summary>Reads a formula as the price of evaluating it once. A part that occurs twice is paid for twice.</summary>
/// <param name="prices">What each kind of node costs.</param>
public sealed class Pricing(OperationPrices prices) : ArithmeticExpression.IReading<double>
{
    /// <inheritdoc/>
    public double Variable(int index) => prices.Variable;

    /// <inheritdoc/>
    public double Constant(long value) => prices.Constant;

    /// <inheritdoc/>
    public double Sum(double left, double right) => left + right + prices.Sum;

    /// <inheritdoc/>
    public double Difference(double left, double right) => left + right + prices.Difference;

    /// <inheritdoc/>
    public double Product(double left, double right) => left + right + prices.Product;

    /// <inheritdoc/>
    public double Quotient(double left, double right) => left + right + prices.Quotient;
}
