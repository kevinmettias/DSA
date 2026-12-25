using DSAExperimentation.Relations.Graphs.Acyclic.Circuits;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Circuits;

public sealed class GateCostTests
{
    [Fact]
    public void Of_AFormula_IsTheNumberOfGatesOfItsCircuit()
    {
        var formula = ArithmeticFormulas.X * (ArithmeticFormulas.Y + ArithmeticFormulas.Number(3));

        Assert.Equal(HighLevelSynthesis.Lower(formula, 8).GateCount, new GateCost(8).Of(formula));
        Assert.True(new GateCost(8).Of(formula) > new GateCost(4).Of(formula));
    }

    [Fact]
    public void Of_AFormulaWithoutInputs_IsNothing() =>
        Assert.Equal(0, new GateCost(8).Of(ArithmeticFormulas.Number(3) * ArithmeticFormulas.Number(5)));

    // Prices for operations count the part twice, and the circuit has it once.
    [Fact]
    public void Of_APartThatOccursTwice_CountsItOnce()
    {
        var product = ArithmeticFormulas.X * ArithmeticFormulas.Y;
        IFormulaCost gates = new GateCost(8);

        Assert.True(gates.Of(product + product) < 2 * gates.Of(product));
        Assert.Equal(3, new PricedOperations(OperationPrices.Each, "operations counted in the formula").Of(product + product));
    }
}
