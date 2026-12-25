namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

/// <summary>Arithmetic operators supported by the expression witness.</summary>
public enum BinaryOperator
{
    Add,
    Subtract,
    Multiply,
    Divide,
}

/// <summary>An ephemeral syntax-tree node for a small arithmetic language.</summary>
public abstract record ExpressionNode;

/// <summary>A numeric literal.</summary>
/// <param name="Value">The literal value.</param>
public sealed record NumberNode(int Value) : ExpressionNode;

/// <summary>A binary operation over two subtrees.</summary>
/// <param name="Operator">The operation.</param>
/// <param name="Left">The left operand.</param>
/// <param name="Right">The right operand.</param>
public sealed record BinaryNode(BinaryOperator Operator, ExpressionNode Left, ExpressionNode Right) : ExpressionNode;

/// <summary>A flat bytecode instruction for the expression virtual machine.</summary>
/// <param name="Code">The opcode; non-negative values push a literal, negative values apply an operator.</param>
/// <param name="Value">The literal or operator code.</param>
public readonly record struct Instruction(int Code, int Value);

/// <summary>Evaluates arithmetic expressions by tree-walk and by compiled bytecode.</summary>
public static class ExpressionEvaluator
{
    /// <summary>Evaluates a syntax tree directly by recursion, one call for each level; the compiled program needs none.</summary>
    /// <param name="node">The expression root.</param>
    /// <returns>The value.</returns>
    public static int EvaluateTree(ExpressionNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return node switch
        {
            NumberNode number => number.Value,
            BinaryNode binary => Apply(binary.Operator, EvaluateTree(binary.Left), EvaluateTree(binary.Right)),
            _ => throw new NotSupportedException("Unknown expression node."),
        };
    }

    /// <summary>Compiles an expression tree into a stack-machine program.</summary>
    /// <param name="node">The expression root.</param>
    /// <returns>The instruction sequence.</returns>
    public static IReadOnlyList<Instruction> Compile(ExpressionNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        var instructions = new List<Instruction>();
        var open = new Stack<(ExpressionNode Node, bool HasParts)>([(node, false)]);

        // An operation comes after both its operands, so it goes back on the stack below them.
        while (open.TryPop(out var next))
        {
            switch (next)
            {
                case (NumberNode number, _):
                    instructions.Add(new Instruction(0, number.Value));
                    break;
                case (BinaryNode binary, false):
                    open.Push((binary, true));
                    open.Push((binary.Right, false));
                    open.Push((binary.Left, false));
                    break;
                case (BinaryNode binary, true):
                    instructions.Add(new Instruction((int)binary.Operator + 1, 0));
                    break;
                default:
                    throw new NotSupportedException("Unknown expression node.");
            }
        }

        return instructions;
    }

    /// <summary>Executes a compiled program on a value stack.</summary>
    /// <param name="program">The instructions.</param>
    /// <returns>The value on top of the stack.</returns>
    public static int Execute(IReadOnlyList<Instruction> program)
    {
        ArgumentNullException.ThrowIfNull(program);
        var stack = new Stack<int>();
        foreach (var instruction in program)
        {
            if (instruction.Code == 0)
            {
                stack.Push(instruction.Value);
            }
            else
            {
                var right = stack.Pop();
                var left = stack.Pop();
                stack.Push(Apply((BinaryOperator)(instruction.Code - 1), left, right));
            }
        }

        if (stack.Count != 1)
        {
            throw new InvalidOperationException("The program did not leave exactly one value.");
        }

        return stack.Pop();
    }

    private static int Apply(BinaryOperator operation, int left, int right)
    {
        return operation switch
        {
            BinaryOperator.Add => left + right,
            BinaryOperator.Subtract => left - right,
            BinaryOperator.Multiply => left * right,
            BinaryOperator.Divide => right == 0 ? throw new DivideByZeroException() : left / right,
            _ => throw new NotSupportedException("Unknown operator."),
        };
    }
}
