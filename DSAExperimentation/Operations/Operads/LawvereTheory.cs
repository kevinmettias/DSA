using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Operations.Operads;

/// <summary>A finite-arity operation symbol of a Lawvere theory.</summary>
/// <param name="Name">The operation name.</param>
/// <param name="Arity">The number of arguments.</param>
public sealed record LawvereOperation(string Name, int Arity);

/// <summary>A term over operation symbols and variables.</summary>
public abstract class LawvereTerm
{
    /// <summary>A variable reference.</summary>
    /// <param name="index">The zero-based variable index.</param>
    /// <returns>The variable term.</returns>
    public static LawvereTerm Variable(int index) => new VariableTerm(index);

    /// <summary>An operation application.</summary>
    /// <param name="operationIndex">The operation index in the theory.</param>
    /// <param name="arguments">The argument terms.</param>
    /// <returns>The application term.</returns>
    public static LawvereTerm Operation(int operationIndex, params LawvereTerm[] arguments) =>
        new OperationTerm(operationIndex, arguments);

    /// <summary>The highest variable index plus one used by the term.</summary>
    public abstract int VariableCount { get; }

    /// <summary>Evaluates the term in a model under an assignment.</summary>
    /// <typeparam name="TElement">The model carrier type.</typeparam>
    /// <param name="operations">The operation implementations.</param>
    /// <param name="assignment">The variable assignment.</param>
    /// <returns>The evaluated element.</returns>
    public abstract TElement Evaluate<TElement>(
        IReadOnlyList<Func<TElement[], TElement>> operations,
        IReadOnlyList<TElement> assignment);
}

/// <summary>A variable term.</summary>
/// <param name="index">The variable index.</param>
public sealed class VariableTerm(int index) : LawvereTerm
{
    /// <summary>The variable index.</summary>
    public int Index { get; } = index;

    /// <inheritdoc/>
    public override int VariableCount => Index + 1;

    /// <inheritdoc/>
    public override TElement Evaluate<TElement>(
        IReadOnlyList<Func<TElement[], TElement>> operations,
        IReadOnlyList<TElement> assignment) => assignment[Index];
}

/// <summary>An operation application term.</summary>
/// <param name="operationIndex">The operation index.</param>
/// <param name="arguments">The argument terms.</param>
public sealed class OperationTerm(int operationIndex, LawvereTerm[] arguments) : LawvereTerm
{
    /// <summary>The operation index.</summary>
    public int OperationIndex { get; } = operationIndex;

    /// <summary>The argument terms.</summary>
    public IReadOnlyList<LawvereTerm> Arguments { get; } = arguments;

    /// <inheritdoc/>
    public override int VariableCount => Arguments.Count == 0 ? 0 : Arguments.Max(argument => argument.VariableCount);

    /// <inheritdoc/>
    public override TElement Evaluate<TElement>(
        IReadOnlyList<Func<TElement[], TElement>> operations,
        IReadOnlyList<TElement> assignment)
    {
        var values = new TElement[Arguments.Count];

        for (var index = 0; index < Arguments.Count; index++)
        {
            values[index] = Arguments[index].Evaluate(operations, assignment);
        }

        return operations[OperationIndex](values);
    }
}

/// <summary>An equation between two terms with the same variable context.</summary>
/// <param name="Name">The equation name.</param>
/// <param name="Left">The left term.</param>
/// <param name="Right">The right term.</param>
public sealed record LawvereEquation(string Name, LawvereTerm Left, LawvereTerm Right);

/// <summary>A Lawvere theory: finitely many operations and equational laws.</summary>
public interface ILawvereTheory
{
    /// <summary>The theory name.</summary>
    string Name { get; }

    /// <summary>The operation symbols.</summary>
    IReadOnlyList<LawvereOperation> Operations { get; }

    /// <summary>The equations.</summary>
    IReadOnlyList<LawvereEquation> Equations { get; }
}

/// <summary>The equational theory of monoids: identity and associative multiplication.</summary>
public sealed class MonoidTheory : ILawvereTheory
{
    /// <summary>The singleton monoid theory.</summary>
    public static MonoidTheory Instance { get; } = new();

    /// <inheritdoc/>
    public string Name => "Monoid";

    /// <inheritdoc/>
    public IReadOnlyList<LawvereOperation> Operations { get; } =
    [
        new("e", 0),
        new("mul", 2),
    ];

    /// <inheritdoc/>
    public IReadOnlyList<LawvereEquation> Equations { get; } = BuildEquations();

    private static IReadOnlyList<LawvereEquation> BuildEquations()
    {
        var x = LawvereTerm.Variable(0);
        var y = LawvereTerm.Variable(1);
        var z = LawvereTerm.Variable(2);
        var identity = LawvereTerm.Operation(0);
        var mul = new Func<LawvereTerm[], LawvereTerm>(arguments => LawvereTerm.Operation(1, arguments));
        return
        [
            new LawvereEquation("left identity", mul([identity, x]), x),
            new LawvereEquation("right identity", mul([x, identity]), x),
            new LawvereEquation("associativity", mul([mul([x, y]), z]), mul([x, mul([y, z])])),
        ];
    }
}

/// <summary>The equational theory of groups, extending the monoid operations with inverse.</summary>
public sealed class GroupTheory : ILawvereTheory
{
    /// <summary>The singleton group theory.</summary>
    public static GroupTheory Instance { get; } = new();

    /// <inheritdoc/>
    public string Name => "Group";

    /// <inheritdoc/>
    public IReadOnlyList<LawvereOperation> Operations { get; } =
    [
        new("e", 0),
        new("mul", 2),
        new("inv", 1),
    ];

    /// <inheritdoc/>
    public IReadOnlyList<LawvereEquation> Equations { get; } = BuildEquations();

    private static IReadOnlyList<LawvereEquation> BuildEquations()
    {
        var x = LawvereTerm.Variable(0);
        var y = LawvereTerm.Variable(1);
        var z = LawvereTerm.Variable(2);
        var identity = LawvereTerm.Operation(0);
        var mul = new Func<LawvereTerm[], LawvereTerm>(arguments => LawvereTerm.Operation(1, arguments));
        var inverse = new Func<LawvereTerm[], LawvereTerm>(arguments => LawvereTerm.Operation(2, arguments));
        return
        [
            new LawvereEquation("left identity", mul([identity, x]), x),
            new LawvereEquation("right identity", mul([x, identity]), x),
            new LawvereEquation("associativity", mul([mul([x, y]), z]), mul([x, mul([y, z])])),
            new LawvereEquation("left inverse", mul([inverse([x]), x]), identity),
            new LawvereEquation("right inverse", mul([x, inverse([x])]), identity),
        ];
    }
}

/// <summary>A finite model of a Lawvere theory: carrier domain and operation implementations.</summary>
/// <typeparam name="TElement">The carrier element type.</typeparam>
public sealed class LawvereModel<TElement>
{
    /// <summary>Builds a finite model.</summary>
    /// <param name="domain">The finite carrier.</param>
    /// <param name="operations">The operation implementations in theory order.</param>
    public LawvereModel(IReadOnlyList<TElement> domain, IReadOnlyList<Func<TElement[], TElement>> operations)
    {
        ArgumentNullException.ThrowIfNull(domain);
        ArgumentNullException.ThrowIfNull(operations);
        Domain = domain;
        Operations = operations;
    }

    /// <summary>The finite carrier.</summary>
    public IReadOnlyList<TElement> Domain { get; }

    /// <summary>The operation implementations.</summary>
    public IReadOnlyList<Func<TElement[], TElement>> Operations { get; }
}

/// <summary>Checks Lawvere equations on finite models and provides the free monoid/group witnesses.</summary>
public static class LawvereModels
{
    /// <summary>Checks that a finite model's operations stay in its carrier and satisfy every equation of a theory.</summary>
    /// <typeparam name="TElement">The carrier element type.</typeparam>
    /// <param name="theory">The theory.</param>
    /// <param name="model">The finite model.</param>
    /// <returns>True when every operation maps the carrier to itself and all equations hold on all assignments.</returns>
    public static bool Satisfies<TElement>(ILawvereTheory theory, LawvereModel<TElement> model)
    {
        ArgumentNullException.ThrowIfNull(theory);
        ArgumentNullException.ThrowIfNull(model);

        if (theory.Operations.Count != model.Operations.Count)
        {
            return false;
        }

        var carrier = model.Domain.ToHashSet();

        for (var index = 0; index < theory.Operations.Count; index++)
        {
            if (!StaysIn(carrier, model.Operations[index], new TElement[theory.Operations[index].Arity], 0))
            {
                return false;
            }
        }

        foreach (var equation in theory.Equations)
        {
            var variables = Math.Max(equation.Left.VariableCount, equation.Right.VariableCount);
            var assignment = new TElement[variables];
            if (!CheckAssignment(equation, model, assignment, 0, variables))
            {
                return false;
            }
        }

        return true;
    }

    private static bool StaysIn<TElement>(
        HashSet<TElement> carrier,
        Func<TElement[], TElement> operation,
        TElement[] arguments,
        int position)
    {
        if (position == arguments.Length)
        {
            return carrier.Contains(operation([.. arguments]));
        }

        foreach (var value in carrier)
        {
            arguments[position] = value;

            if (!StaysIn(carrier, operation, arguments, position + 1))
            {
                return false;
            }
        }

        return true;
    }

    private static bool CheckAssignment<TElement>(
        LawvereEquation equation,
        LawvereModel<TElement> model,
        TElement[] assignment,
        int position,
        int variables)
    {
        if (position == variables)
        {
            var left = equation.Left.Evaluate(model.Operations, assignment);
            var right = equation.Right.Evaluate(model.Operations, assignment);
            return EqualityComparer<TElement>.Default.Equals(left, right);
        }

        foreach (var value in model.Domain)
        {
            assignment[position] = value;

            if (!CheckAssignment(equation, model, assignment, position + 1, variables))
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>The free monoid on string generators: concatenation and the empty word.</summary>
public static class FreeMonoid
{
    /// <summary>The identity (empty word).</summary>
    public static string Identity => string.Empty;

    /// <summary>The free monoid product, word concatenation.</summary>
    /// <param name="left">The left word.</param>
    /// <param name="right">The right word.</param>
    /// <returns>The concatenated word.</returns>
    public static string Multiply(string left, string right) => left + right;
}

/// <summary>The free group on letter generators with uppercase letters denoting inverses.</summary>
public static class FreeGroup
{
    /// <summary>The empty reduced word.</summary>
    public static string Identity => string.Empty;

    /// <summary>Multiplies two reduced words and cancels adjacent inverse pairs.</summary>
    /// <param name="left">The left reduced word.</param>
    /// <param name="right">The right reduced word.</param>
    /// <returns>The reduced product word.</returns>
    public static string Multiply(string left, string right)
    {
        var stack = new List<char>(left.Length + right.Length);

        foreach (var symbol in left + right)
        {
            if (stack.Count > 0 && IsInverse(stack[^1], symbol))
            {
                stack.RemoveAt(stack.Count - 1);
            }
            else
            {
                stack.Add(symbol);
            }
        }

        return new string([.. stack]);
    }

    /// <summary>The reduced inverse word: reverse order and invert each letter.</summary>
    /// <param name="word">The word.</param>
    /// <returns>The inverse word.</returns>
    public static string Inverse(string word)
    {
        var result = new char[word.Length];

        for (var index = 0; index < word.Length; index++)
        {
            var symbol = word[word.Length - 1 - index];
            result[index] = char.IsUpper(symbol) ? char.ToLowerInvariant(symbol) : char.ToUpperInvariant(symbol);
        }

        return new string(result);
    }

    private static bool IsInverse(char first, char second) =>
        char.IsLetter(first) && char.IsLetter(second)
        && char.ToLowerInvariant(first) == char.ToLowerInvariant(second)
        && char.IsUpper(first) != char.IsUpper(second);
}
