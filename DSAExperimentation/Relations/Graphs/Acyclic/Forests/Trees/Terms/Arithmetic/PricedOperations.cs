namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

/// <summary>The cost of a formula as the sum of the prices of its operations.</summary>
/// <param name="prices">What each kind of operation costs.</param>
/// <param name="measurement">Where the prices come from.</param>
public sealed class PricedOperations(OperationPrices prices, string measurement) : IFormulaCost
{
    /// <inheritdoc/>
    public string Measurement => measurement;

    /// <inheritdoc/>
    public double Of(ArithmeticExpression expression)
    {
        ArgumentNullException.ThrowIfNull(expression);
        return expression.Fold(new Pricing(prices));
    }
}
