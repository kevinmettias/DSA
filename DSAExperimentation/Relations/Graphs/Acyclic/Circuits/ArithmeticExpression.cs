namespace DSAExperimentation.Relations.Graphs.Acyclic.Circuits;

/// <summary>A description of a computation on whole numbers of a fixed width, which says nothing about gates.</summary>
public abstract record ArithmeticExpression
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

    /// <summary>An input word.</summary>
    /// <param name="Index">The position among the input words.</param>
    public sealed record Variable(int Index) : ArithmeticExpression;

    /// <summary>A fixed number, in two's complement when negative.</summary>
    /// <param name="Value">The number.</param>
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
}
