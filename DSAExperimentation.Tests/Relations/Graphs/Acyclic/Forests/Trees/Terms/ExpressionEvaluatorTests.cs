using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

public sealed class ExpressionEvaluatorTests
{
    private static readonly ExpressionNode Tree = new BinaryNode(
        BinaryOperator.Multiply,
        new BinaryNode(BinaryOperator.Add, new NumberNode(1), new NumberNode(2)),
        new BinaryNode(BinaryOperator.Subtract, new NumberNode(10), new NumberNode(4)));

    [Fact]
    public void TreeWalk_AndBytecode_Agree()
    {
        var program = ExpressionEvaluator.Compile(Tree);

        Assert.Equal(18, ExpressionEvaluator.EvaluateTree(Tree));
        Assert.Equal(18, ExpressionEvaluator.Execute(program));
    }

    [Fact]
    public void Division_ThrowsOnZeroDivisor()
    {
        var tree = new BinaryNode(BinaryOperator.Divide, new NumberNode(1), new NumberNode(0));
        var program = ExpressionEvaluator.Compile(tree);

        Assert.Throws<DivideByZeroException>(() => ExpressionEvaluator.EvaluateTree(tree));
        Assert.Throws<DivideByZeroException>(() => ExpressionEvaluator.Execute(program));
    }

    // 1 + 1 + … + 1 from the left: each sum is the left part of the next.
    [Fact]
    public void Compile_ATreeAsDeepAsItIsLarge_GivesAProgramForIt()
    {
        const int Sums = 100_000;
        ExpressionNode tree = new NumberNode(1);

        for (var sum = 0; sum < Sums; sum++)
        {
            tree = new BinaryNode(BinaryOperator.Add, tree, new NumberNode(1));
        }

        Assert.Equal(Sums + 1, ExpressionEvaluator.Execute(ExpressionEvaluator.Compile(tree)));
    }
}
