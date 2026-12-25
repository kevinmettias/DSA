using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// The formulas that the readings are tried on.
internal static class ArithmeticFormulas
{
    public static readonly ArithmeticExpression X = new ArithmeticExpression.Variable(0);
    public static readonly ArithmeticExpression Y = new ArithmeticExpression.Variable(1);

    private static readonly Func<ArithmeticExpression, ArithmeticExpression, ArithmeticExpression>[] Operations =
        [(left, right) => left + right, (left, right) => left - right, (left, right) => left * right, (left, right) => left / right];

    public static ArithmeticExpression Number(long value) => new ArithmeticExpression.Constant(value);

    // Every formula with a number of operations over the leaves given.
    public static IReadOnlyList<ArithmeticExpression> WithOperations(int count, params ArithmeticExpression[] leaves)
    {
        var byCount = new List<IReadOnlyList<ArithmeticExpression>> { leaves };
        for (var operations = 1; operations <= count; operations++)
        {
            byCount.Add([.. from first in Enumerable.Range(0, operations)
                from left in byCount[first]
                from right in byCount[operations - 1 - first]
                from operation in Operations
                select operation(left, right)]);
        }

        return byCount[count];
    }

    // A formula of random shape over three inputs and small integers. The last of the operations is the quotient.
    public static ArithmeticExpression Draw(Random random, int operations, bool withQuotients)
    {
        if (operations == 0)
        {
            return random.Next(3) == 0 ? Number(random.Next(-4, 5)) : new ArithmeticExpression.Variable(random.Next(3));
        }

        var first = random.Next(operations);
        var operation = Operations[random.Next(withQuotients ? Operations.Length : Operations.Length - 1)];
        return operation(Draw(random, first, withQuotients), Draw(random, operations - 1 - first, withQuotients));
    }

    // (((x + 1) + 1) + …) or (1 + (1 + (… + x))): as deep as it is large, down its left or its right side.
    public static ArithmeticExpression Chain(int sums, bool isLeft)
    {
        var chain = X;
        for (var sum = 0; sum < sums; sum++)
        {
            chain = isLeft ? chain + Number(1) : Number(1) + chain;
        }

        return chain;
    }
}
