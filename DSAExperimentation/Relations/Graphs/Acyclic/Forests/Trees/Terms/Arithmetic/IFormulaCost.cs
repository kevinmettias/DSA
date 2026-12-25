namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

/// <summary>A way to say what a formula costs, which also says where its numbers come from.</summary>
public interface IFormulaCost
{
    /// <summary>What was measured, and on what, so that a choice made by the cost can be judged.</summary>
    string Measurement { get; }

    /// <summary>The cost of a formula.</summary>
    /// <param name="expression">The formula.</param>
    /// <returns>The cost, in the unit of the measurement.</returns>
    double Of(ArithmeticExpression expression);
}
