using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

// The cost is not worked out from the operations but counted on the circuit itself. So it sees what prices for operations
// cannot: that multiplying by four only moves the wires, and that a part used twice is built once.
/// <summary>The cost of a formula as the number of gates in its circuit.</summary>
/// <param name="bits">The width of the words, from 1 to 64.</param>
public sealed class GateCost(int bits) : IFormulaCost
{
    /// <inheritdoc/>
    public string Measurement => $"gates counted in the circuit for words of {bits} bits";

    /// <inheritdoc/>
    public double Of(ArithmeticExpression expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        // A formula without inputs is a constant and needs no circuit.
        return expression.FreeNames().IsEmpty ? 0 : HighLevelSynthesis.Lower(expression, bits).GateCount;
    }
}
