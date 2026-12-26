using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Transformations.Permutations;

namespace DSAExperimentation.Operations.Operads;

// The number of inputs is kept beside the sum, because the sum without terms exists once for every number of them.
/// <summary>A sum of operations that all have the same number of inputs.</summary>
/// <typeparam name="TOperation">The operations.</typeparam>
/// <typeparam name="Element">The coefficients.</typeparam>
/// <param name="Arity">The number of inputs.</param>
/// <param name="Sum">The operations with their coefficients.</param>
public sealed record OperationSum<TOperation, Element>(int Arity, FormalSum<TOperation, Element> Sum)
    where TOperation : notnull;

// The operations of an operad with coefficients. Composing and renaming are extended linearly from the operations, as the
// product of a monoid is in MonoidAlgebra, and an operad of one-input operations only is exactly that case.
/// <summary>The operad of sums of operations of another operad.</summary>
/// <typeparam name="TOperation">The operations of the other operad.</typeparam>
/// <typeparam name="Element">The coefficients.</typeparam>
/// <typeparam name="TOperad">The other operad.</typeparam>
/// <typeparam name="TRing">The ring of the coefficients.</typeparam>
public readonly struct LinearOperad<TOperation, Element, TOperad, TRing> : IOperad<OperationSum<TOperation, Element>>
    where TOperation : notnull
    where TOperad : struct, IOperad<TOperation>
    where TRing : struct, ICommutativeRing<Element>
{
    /// <summary>The operation of one input that changes nothing, taken once.</summary>
    public static OperationSum<TOperation, Element> Identity { get; } = Of(TOperad.Identity);

    /// <summary>One operation, taken once.</summary>
    /// <param name="operation">The operation.</param>
    /// <returns>The sum with that term alone.</returns>
    public static OperationSum<TOperation, Element> Of(TOperation operation) =>
        new(TOperad.Arity(operation), FreeModule<TOperation, Element, TRing>.Of(operation));

    /// <summary>Adds up operations with the same number of inputs.</summary>
    /// <param name="arity">The number of inputs.</param>
    /// <param name="terms">The operations with their coefficients.</param>
    /// <returns>Their sum.</returns>
    public static OperationSum<TOperation, Element> Sum(int arity, params IEnumerable<(Element Coefficient, TOperation Operation)> terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        return new(arity, FreeModule<TOperation, Element, TRing>.Sum(terms.Select(term => TOperad.Arity(term.Operation) == arity
            ? term
            : throw new ArgumentException("An operation has another number of inputs.", nameof(terms)))));
    }

    /// <summary>Adds up multiples of sums of operations with the same number of inputs.</summary>
    /// <param name="arity">The number of inputs.</param>
    /// <param name="terms">The sums with their factors.</param>
    /// <returns>Everything together.</returns>
    public static OperationSum<TOperation, Element> Combine(
        int arity, params IEnumerable<(Element Coefficient, OperationSum<TOperation, Element> Operation)> terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        return Sum(
            arity,
            from term in terms
            from own in term.Operation.Sum.Terms
            select (TRing.Multiply(term.Coefficient, own.Value), own.Key));
    }

    /// <summary>The number of inputs.</summary>
    /// <param name="operation">The operation.</param>
    /// <returns>How many it has.</returns>
    public static int Arity(OperationSum<TOperation, Element> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        return operation.Arity;
    }

    /// <summary>Puts the output of one operation into an input of another, term by term.</summary>
    /// <param name="outer">The operation that takes the output.</param>
    /// <param name="inputIndex">The input it takes it in.</param>
    /// <param name="inner">The operation whose output is taken.</param>
    /// <returns>The composite.</returns>
    public static OperationSum<TOperation, Element> Compose(
        OperationSum<TOperation, Element> outer, int inputIndex, OperationSum<TOperation, Element> inner)
    {
        ArgumentNullException.ThrowIfNull(outer);
        ArgumentNullException.ThrowIfNull(inner);
        OperadInputs.Require(outer.Arity, inputIndex);
        return new(outer.Arity + inner.Arity - 1, FreeModule<TOperation, Element, TRing>.ExtendBilinearly(
            outer.Sum, inner.Sum, (first, second) => (TRing.One, TOperad.Compose(first, inputIndex, second))));
    }

    /// <summary>Renames the inputs of every term.</summary>
    /// <param name="operation">The operation.</param>
    /// <param name="permutation">The new name of each input.</param>
    /// <returns>The operation with its inputs renamed.</returns>
    public static OperationSum<TOperation, Element> Permute(OperationSum<TOperation, Element> operation, Permutation permutation)
    {
        ArgumentNullException.ThrowIfNull(operation);
        return Sum(operation.Arity, operation.Sum.Terms.Select(term => (term.Value, TOperad.Permute(term.Key, permutation))));
    }
}
