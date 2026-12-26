using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace DSAExperimentation.Tests.Architecture;

// A contract of the library is open: whoever writes an implementation of their own can pass it to every algorithm that
// takes one. Only one thing could make that untrue without the compiler noticing, namely an algorithm that asks which
// implementation it was given and knows an answer for its own alone. All tests over the known implementations would pass.
//
// So no code of the library asks. That holds for the implementations nobody has written yet, which no number of examples
// could show. What differs between two implementations is a member of the contract, and the type system chooses it.
public sealed class OpenContractTests
{
    [Fact]
    public void NoAlgorithm_AsksWhichImplementationItWasGiven()
    {
        var questions = QuestionsIn(RepositoryCompilation.Framework).ToList();

        Assert.True(questions.Count == 0, string.Join(Environment.NewLine, questions));
    }

    [Theory]
    [InlineData("typeof(TShape) == typeof(Square) ? 4 : throw new System.NotSupportedException()", true)]
    [InlineData("shape is Square ? 4 : 0", true)]
    [InlineData("shape is Square { Side: 1 } ? 4 : 0", true)]
    [InlineData("shape switch { Square => 4, _ => 0 }", true)]
    [InlineData("shape switch { Square square => square.Side, _ => 0 }", true)]
    [InlineData("(shape as Square)?.Side ?? 0", true)]
    [InlineData("((Square)known).Side", true)]
    [InlineData("(object)shape is Square ? 4 : 0", true)]
    [InlineData("shape.Corners", false)]
    [InlineData("shape.Corners is 4 or > 7 ? 1 : 0", false)]
    [InlineData("known is null ? 0 : 1", false)]
    [InlineData("typeof(TShape).Name.Length", false)]
    [InlineData("data is string ? 1 : 0", false)]
    public void AQuestion_IsOneAboutTheImplementation(string body, bool asks)
    {
        var source = CSharpSyntaxTree.ParseText($$"""
            interface IShape { int Corners { get; } }
            class Square : IShape { public int Side; public int Corners => 4; }
            static class Algorithm { static int Of<TShape>(TShape shape, IShape known, object data) where TShape : IShape => {{body}}; }
            """);
        var library = CSharpCompilation.Create(
            "Library", [source], RepositoryCompilation.Framework.References, new(OutputKind.DynamicallyLinkedLibrary));

        Assert.Empty(library.GetDiagnostics().Where(finding => finding.Severity == DiagnosticSeverity.Error));
        Assert.Equal(asks, QuestionsIn(library).Any());
    }

    private static IEnumerable<string> QuestionsIn(CSharpCompilation library)
    {
        foreach (var tree in library.SyntaxTrees)
        {
            var model = library.GetSemanticModel(tree);

            foreach (var node in tree.GetRoot().DescendantNodes())
            {
                if (AskedAbout(node, model) is { } asked && IsOpen(asked, library.Assembly))
                {
                    var line = tree.GetLineSpan(node.Span).StartLinePosition.Line + 1;

                    yield return $"{Path.GetFileName(tree.FilePath)}:{line} asks of {asked.ToDisplayString()}: {node.Parent}";
                }
            }
        }
    }

    // The type of the value whose true type the code wants to know, or nothing where the code asks no such thing.
    private static ITypeSymbol? AskedAbout(SyntaxNode node, SemanticModel model) => node switch
    {
        TypeOfExpressionSyntax question when question.Parent is not MemberAccessExpressionSyntax { Name.Identifier.Text: "Name" } =>
            model.GetTypeInfo(question.Type).Type as ITypeParameterSymbol,
        PatternSyntax => model.GetOperation(node) is IPatternOperation pattern
            && !SymbolEqualityComparer.Default.Equals(pattern.InputType, pattern.NarrowedType) ? pattern.InputType : null,
        BinaryExpressionSyntax { RawKind: (int)SyntaxKind.IsExpression or (int)SyntaxKind.AsExpression } test =>
            model.GetTypeInfo(test.Left).Type,
        CastExpressionSyntax cast when model.GetTypeInfo(cast.Type).Type is { TypeKind: not TypeKind.Interface } =>
            model.GetTypeInfo(cast.Expression).Type,
        _ => null,
    };

    // A value known only by a contract of the library, or a type parameter that has one for its constraint.
    private static bool IsOpen(ITypeSymbol type, IAssemblySymbol library) => type is ITypeParameterSymbol parameter
        ? parameter.ConstraintTypes.Any(constraint => IsOpen(constraint, library))
        : type.TypeKind == TypeKind.Interface && SymbolEqualityComparer.Default.Equals(type.ContainingAssembly, library);
}
