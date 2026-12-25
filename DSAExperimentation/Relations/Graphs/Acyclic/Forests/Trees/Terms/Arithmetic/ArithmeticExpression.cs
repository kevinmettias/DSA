namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// The formula says which operations are done and in which order, and nothing about what they are done on. What it means is
// for each reading to say: Evaluation over any kind of numbers, StackProgram, Differentiation and Pricing in this folder,
// and HighLevelSynthesis, which lives with the circuits it builds. The formula names none of them and they do not name
// one another, so a new reading changes no file here.
/// <summary>A formula over numbered inputs and integers, with the four operations of arithmetic.</summary>
[TermFamily]
public abstract partial record ArithmeticExpression
{
    private ArithmeticExpression()
    {
    }

    /// <summary>Adds two expressions.</summary>
    /// <param name="left">The first term.</param>
    /// <param name="right">The second term.</param>
    /// <returns>The sum.</returns>
    public static ArithmeticExpression operator +(ArithmeticExpression left, ArithmeticExpression right) =>
        new Sum(left, right);

    /// <summary>Subtracts one expression from another.</summary>
    /// <param name="left">The expression to subtract from.</param>
    /// <param name="right">The expression to subtract.</param>
    /// <returns>The difference.</returns>
    public static ArithmeticExpression operator -(ArithmeticExpression left, ArithmeticExpression right) =>
        new Difference(left, right);

    /// <summary>Multiplies two expressions.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>The product.</returns>
    public static ArithmeticExpression operator *(ArithmeticExpression left, ArithmeticExpression right) =>
        new Product(left, right);

    /// <summary>Divides one expression by another.</summary>
    /// <param name="left">The dividend.</param>
    /// <param name="right">The divisor.</param>
    /// <returns>The quotient.</returns>
    public static ArithmeticExpression operator /(ArithmeticExpression left, ArithmeticExpression right) =>
        new Quotient(left, right);

    /// <summary>An input.</summary>
    /// <param name="Index">The position among the inputs.</param>
    public sealed record Variable([Occurrence] int Index) : ArithmeticExpression;

    /// <summary>A fixed integer. A fixed fraction is a quotient of two.</summary>
    /// <param name="Value">The integer.</param>
    public sealed record Constant(long Value) : ArithmeticExpression;

    /// <summary>A sum.</summary>
    /// <param name="Left">The first term.</param>
    /// <param name="Right">The second term.</param>
    public sealed record Sum(ArithmeticExpression Left, ArithmeticExpression Right) : ArithmeticExpression;

    /// <summary>A difference.</summary>
    /// <param name="Left">The expression to subtract from.</param>
    /// <param name="Right">The expression to subtract.</param>
    public sealed record Difference(ArithmeticExpression Left, ArithmeticExpression Right) : ArithmeticExpression;

    /// <summary>A product.</summary>
    /// <param name="Left">The first factor.</param>
    /// <param name="Right">The second factor.</param>
    public sealed record Product(ArithmeticExpression Left, ArithmeticExpression Right) : ArithmeticExpression;

    /// <summary>A quotient, as the numbers it is read over define one.</summary>
    /// <param name="Left">The dividend.</param>
    /// <param name="Right">The divisor.</param>
    public sealed record Quotient(ArithmeticExpression Left, ArithmeticExpression Right) : ArithmeticExpression;
}
