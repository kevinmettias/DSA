using System.Collections.Immutable;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Products.Sequences;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// The parts come before the operation that takes them, so running the program from start to end finds the values an
// operation needs on top of the stack. It has one jump-free path, whatever the numbers are, and knows beforehand how many
// values it will hold: the right part is computed while the value of the left one waits.
//
// The program of a part is a persistent vector. Two of them are joined along their seam without copying either, so a
// formula that is as deep as it is large takes no longer to compile than a flat one.
/// <summary>A formula compiled to instructions for a machine with one stack.</summary>
public sealed class StackProgram
{
    private StackProgram(ImmutableArray<StackInstruction> instructions, int height)
    {
        Instructions = instructions;
        Height = height;
    }

    /// <summary>The instructions, in the order in which they run.</summary>
    public ImmutableArray<StackInstruction> Instructions { get; }

    /// <summary>The most values the stack ever holds.</summary>
    public int Height { get; }

    /// <summary>Compiles a formula.</summary>
    /// <param name="expression">The formula.</param>
    /// <returns>The program that computes it.</returns>
    public static StackProgram Of(ArithmeticExpression expression)
    {
        ArgumentNullException.ThrowIfNull(expression);
        var (code, height) = expression.Fold(new Compilation());
        var instructions = ImmutableArray.CreateBuilder<StackInstruction>(code.Length);
        for (var place = 0; place < code.Length; place++)
        {
            instructions.Add(code.Get(place));
        }

        return new(instructions.MoveToImmutable(), height);
    }

    /// <summary>Runs the program over one kind of numbers.</summary>
    /// <typeparam name="TArithmetic">The operations on the numbers.</typeparam>
    /// <typeparam name="Element">The type of the numbers.</typeparam>
    /// <param name="inputs">The value of each input, by its position.</param>
    /// <returns>The value the program leaves on the stack.</returns>
    public Element Run<TArithmetic, Element>(IReadOnlyList<Element> inputs)
        where TArithmetic : struct, IArithmetic<Element>
    {
        ArgumentNullException.ThrowIfNull(inputs);
        var stack = new Element[Height];
        var count = 0;

        foreach (var (operation, operand) in Instructions)
        {
            if (operation is ArithmeticOperation.Input or ArithmeticOperation.Constant)
            {
                stack[count++] = operation == ArithmeticOperation.Input ? inputs[(int)operand] : TArithmetic.FromInteger(operand);
                continue;
            }

            var right = stack[--count];
            var left = stack[count - 1];
            stack[count - 1] = operation switch
            {
                ArithmeticOperation.Add => TArithmetic.Add(left, right),
                ArithmeticOperation.Subtract => TArithmetic.Subtract(left, right),
                ArithmeticOperation.Multiply => TArithmetic.Multiply(left, right),
                _ => TArithmetic.Divide(left, right),
            };
        }

        return stack[0];
    }

    private sealed class Compilation : ArithmeticExpression.IReading<(RrbVector<StackInstruction> Code, int Height)>
    {
        public (RrbVector<StackInstruction> Code, int Height) Variable(int index) => Single(new(ArithmeticOperation.Input, index));

        public (RrbVector<StackInstruction> Code, int Height) Constant(long value) => Single(new(ArithmeticOperation.Constant, value));

        public (RrbVector<StackInstruction> Code, int Height) Sum(
            (RrbVector<StackInstruction> Code, int Height) left, (RrbVector<StackInstruction> Code, int Height) right) =>
            Joined(left, right, ArithmeticOperation.Add);

        public (RrbVector<StackInstruction> Code, int Height) Difference(
            (RrbVector<StackInstruction> Code, int Height) left, (RrbVector<StackInstruction> Code, int Height) right) =>
            Joined(left, right, ArithmeticOperation.Subtract);

        public (RrbVector<StackInstruction> Code, int Height) Product(
            (RrbVector<StackInstruction> Code, int Height) left, (RrbVector<StackInstruction> Code, int Height) right) =>
            Joined(left, right, ArithmeticOperation.Multiply);

        public (RrbVector<StackInstruction> Code, int Height) Quotient(
            (RrbVector<StackInstruction> Code, int Height) left, (RrbVector<StackInstruction> Code, int Height) right) =>
            Joined(left, right, ArithmeticOperation.Divide);

        private static (RrbVector<StackInstruction> Code, int Height) Single(StackInstruction instruction) =>
            (RrbVector<StackInstruction>.Empty.Append(instruction), 1);

        private static (RrbVector<StackInstruction> Code, int Height) Joined(
            (RrbVector<StackInstruction> Code, int Height) left,
            (RrbVector<StackInstruction> Code, int Height) right,
            ArithmeticOperation operation) =>
            (left.Code.Concat(right.Code).Append(new(operation)), Math.Max(left.Height, right.Height + 1));
    }
}
