using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Operads;

// An operad holds operations of several inputs apart from anything they act on: what can be done is to put the output of
// one operation into an input of another, and to rename inputs. Its laws are that the operation of one input that changes
// nothing is a unit, that the order of putting operations into different places does not matter, and that renaming may
// come before or after. A kind of algebra is then one operad: monoids are the algebras of the associative one, commutative
// monoids those of the commutative one and Lie algebras those of the Lie one, and how many operations of n inputs there are,
// n!, 1 and (n - 1)! independent ones, is how much of the order of the inputs each kind of algebra can tell.
/// <summary>A symmetric operad.</summary>
/// <typeparam name="TOperation">The operations, each with a number of inputs.</typeparam>
public interface IOperad<TOperation>
{
    /// <summary>The number of inputs of an operation.</summary>
    /// <param name="operation">The operation.</param>
    /// <returns>The number of inputs.</returns>
    static abstract int Arity(TOperation operation);

    /// <summary>The operation of one input that gives it back.</summary>
    static abstract TOperation Identity { get; }

    /// <summary>Puts the output of one operation into an input of another.</summary>
    /// <param name="outer">The outer operation.</param>
    /// <param name="inputIndex">The input it goes into, counted from 0.</param>
    /// <param name="inner">The inner operation, whose inputs take the place of that one.</param>
    /// <returns>The composite operation.</returns>
    static abstract TOperation Compose(TOperation outer, int inputIndex, TOperation inner);

    /// <summary>Renames the inputs of an operation.</summary>
    /// <param name="operation">The operation.</param>
    /// <param name="permutation">The new name of each input.</param>
    /// <returns>The operation that does with input p(k) what the given one does with input k.</returns>
    static abstract TOperation Permute(TOperation operation, Permutation permutation);
}

/// <summary>The associative operad: an operation of n inputs is an order in which to multiply them.</summary>
public readonly struct AssociativeOperad : IOperad<Permutation>
{
    /// <inheritdoc/>
    public static int Arity(Permutation operation) => operation.Degree;

    /// <inheritdoc/>
    public static Permutation Identity => Permutation.Identity(1);

    /// <inheritdoc/>
    public static Permutation Compose(Permutation outer, int inputIndex, Permutation inner)
    {
        OperadInputs.Require(outer.Degree, inputIndex);
        var word = new List<int>();

        foreach (var input in outer.Images)
        {
            if (input == inputIndex)
            {
                word.AddRange(inner.Images.ToArray().Select(own => inputIndex + own));
            }
            else
            {
                word.Add(OperadInputs.Moved(input, inputIndex, inner.Degree));
            }
        }

        return Permutation.FromImages([.. word]);
    }

    /// <inheritdoc/>
    public static Permutation Permute(Permutation operation, Permutation permutation) => permutation.After(operation);
}

/// <summary>The commutative operad: one operation for each number of inputs, their product in whatever order.</summary>
public readonly struct CommutativeOperad : IOperad<int>
{
    /// <inheritdoc/>
    public static int Arity(int operation) => operation;

    /// <inheritdoc/>
    public static int Identity => 1;

    /// <inheritdoc/>
    public static int Compose(int outer, int inputIndex, int inner)
    {
        OperadInputs.Require(outer, inputIndex);
        return outer + inner - 1;
    }

    /// <inheritdoc/>
    public static int Permute(int operation, Permutation permutation) => permutation.Degree == operation
        ? operation
        : throw new ArgumentException("The permutation does not rename that many inputs.", nameof(permutation));
}

// Written out as products, xy − yx for one bracket, the operations of the Lie operad are among the combinations of words in
// which every input occurs once. Any such operation is a combination of the brackets [...[[x0, a], b], ..., c], one for each
// order of the other inputs, because Jacobi's identity moves every bracket to that shape; and as x0ab...c is the only word of
// that bracket that begins with x0, the coefficients are those of the words that begin with x0. That decides membership.
/// <summary>The Lie operad: the combinations of words that brackets make.</summary>
public readonly struct LieOperad : IOperad<WordCombination>
{
    /// <summary>The bracket of two inputs, x0·x1 − x1·x0.</summary>
    public static WordCombination Bracket { get; } =
        WordCombination.Word(Permutation.Identity(2)) - WordCombination.Word(Permutation.FromImages([1, 0]));

    /// <inheritdoc/>
    public static WordCombination Identity { get; } = WordCombination.Word(AssociativeOperad.Identity);

    /// <inheritdoc/>
    public static int Arity(WordCombination operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        return operation.Arity;
    }

    /// <inheritdoc/>
    public static WordCombination Compose(WordCombination outer, int inputIndex, WordCombination inner)
    {
        ArgumentNullException.ThrowIfNull(outer);
        ArgumentNullException.ThrowIfNull(inner);
        OperadInputs.Require(outer.Arity, inputIndex);
        return WordCombination.Sum(
            outer.Arity + inner.Arity - 1,
            from first in outer.Terms
            from second in inner.Terms
            select (AssociativeOperad.Compose(first.Key, inputIndex, second.Key), checked(first.Value * second.Value)));
    }

    /// <inheritdoc/>
    public static WordCombination Permute(WordCombination operation, Permutation permutation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        return WordCombination.Sum(
            operation.Arity, operation.Terms.Select(term => (AssociativeOperad.Permute(term.Key, permutation), term.Value)));
    }

    /// <summary>The bracket [...[[a, b], c], ..., d] of all inputs in an order.</summary>
    /// <param name="order">The order a, b, c, ..., d of at least one input.</param>
    /// <returns>The operation.</returns>
    public static WordCombination LeftNormed(Permutation order)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(order.Degree, 1, nameof(order));
        var operation = Identity;

        for (var count = 1; count < order.Degree; count++)
        {
            operation = Compose(Bracket, 0, operation);
        }

        return Permute(operation, order);
    }

    /// <summary>Decides whether a combination of words is one that brackets make.</summary>
    /// <param name="operation">The combination.</param>
    /// <returns>True for an operation of the Lie operad.</returns>
    public static bool Contains(WordCombination operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        return operation.Arity > 0 && operation.Terms
            .Where(term => term.Key.Apply(0) == 0)
            .Aggregate(WordCombination.Sum(operation.Arity, []), (sum, term) => sum + (term.Value * LeftNormed(term.Key)))
            .Equals(operation);
    }
}

/// <summary>What the operads share about their inputs.</summary>
internal static class OperadInputs
{
    /// <summary>The name of an input of the outer operation once the inner one has taken the place of another.</summary>
    /// <param name="input">The input.</param>
    /// <param name="replaced">The input that was replaced.</param>
    /// <param name="arity">The number of inputs that replaced it.</param>
    /// <returns>The new name.</returns>
    public static int Moved(int input, int replaced, int arity) => input > replaced ? input + arity - 1 : input;

    /// <summary>Refuses an input that an operation does not have.</summary>
    /// <param name="arity">The number of inputs of the operation.</param>
    /// <param name="inputIndex">The input.</param>
    public static void Require(int arity, int inputIndex) =>
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)inputIndex, (uint)arity, nameof(inputIndex));
}

/// <summary>What the operations of an operad do in an algebra over it.</summary>
public static class OperadAlgebras
{
    /// <summary>Multiplies elements of a monoid in the order of an operation.</summary>
    /// <typeparam name="TMonoid">The monoid.</typeparam>
    /// <typeparam name="TElement">Its elements.</typeparam>
    /// <param name="operation">The order of the inputs.</param>
    /// <param name="inputs">The inputs.</param>
    /// <returns>The product, which is the identity for no inputs.</returns>
    public static TElement EvaluateAssociative<TMonoid, TElement>(Permutation operation, IReadOnlyList<TElement> inputs)
        where TMonoid : struct, IMonoid<TElement>
    {
        RequireInputs(operation.Degree, inputs);
        return operation.Images.ToArray().Aggregate(TMonoid.Identity, (product, input) => TMonoid.Combine(product, inputs[input]));
    }

    /// <summary>Multiplies elements of a commutative monoid.</summary>
    /// <typeparam name="TMonoid">The monoid.</typeparam>
    /// <typeparam name="TElement">Its elements.</typeparam>
    /// <param name="operation">The number of inputs.</param>
    /// <param name="inputs">The inputs.</param>
    /// <returns>The product, which is the identity for no inputs.</returns>
    public static TElement EvaluateCommutative<TMonoid, TElement>(int operation, IReadOnlyList<TElement> inputs)
        where TMonoid : struct, ICommutativeMonoid<TElement>
    {
        RequireInputs(operation, inputs);
        return inputs.Aggregate(TMonoid.Identity, TMonoid.Combine);
    }

    /// <summary>Does what a combination of words says with square matrices, whose bracket is the commutator.</summary>
    /// <typeparam name="TElement">The entries.</typeparam>
    /// <typeparam name="TField">Their field.</typeparam>
    /// <param name="operation">The operation.</param>
    /// <param name="inputs">The matrices, each held row after row.</param>
    /// <param name="size">The number of rows of each.</param>
    /// <returns>The resulting matrix.</returns>
    public static TElement[] EvaluateLie<TElement, TField>(
        WordCombination operation, IReadOnlyList<TElement[]> inputs, int size)
        where TField : struct, IField<TElement>
    {
        ArgumentNullException.ThrowIfNull(operation);
        RequireInputs(operation.Arity, inputs);
        var result = Enumerable.Repeat(TField.Identity, size * size).ToArray();

        foreach (var (word, coefficient) in operation.Terms)
        {
            var factor = Multiple<TElement, TField>(coefficient);
            var product = word.Images.ToArray().Aggregate(
                MatrixLieAlgebra<TElement, TField>.Identity(size),
                (left, input) => MatrixLieAlgebra<TElement, TField>.Multiply(left, inputs[input], size));
            result = [.. result.Zip(product, (sum, entry) => TField.Combine(sum, TField.Multiply(factor, entry)))];
        }

        return result;
    }

    // A whole number as an element of the field, by doubling.
    private static TElement Multiple<TElement, TField>(long count)
        where TField : struct, IField<TElement>
    {
        var (result, power) = (TField.Identity, TField.One);

        for (var left = Math.Abs(count); left > 0; left >>= 1)
        {
            result = (left & 1) == 1 ? TField.Combine(result, power) : result;
            power = TField.Combine(power, power);
        }

        return count < 0 ? TField.Invert(result) : result;
    }

    private static void RequireInputs<TElement>(int arity, IReadOnlyList<TElement> inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        if (inputs.Count != arity)
        {
            throw new ArgumentException("The operation has another number of inputs.", nameof(inputs));
        }
    }
}
