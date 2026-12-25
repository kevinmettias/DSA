namespace DSAExperimentation.Relations.Graphs.Categories;

// A monoidal category extends a U3 category with a bifunctor tensor and a unit object. The tensor is strict:
// Unit ⊗ X is X and (X ⊗ Y) ⊗ Z is X ⊗ (Y ⊗ Z) on the nose, so there are no unitors or associators to carry.
// A Kleisli-presented monad supplies Return and Bind on a carrier; the three monad laws are
// left identity, right identity and associativity. OptionMonad is the finite Maybe witness and
// FiniteSetCategory is the cartesian monoidal category of finite sets and functions.
/// <summary>A monoidal category with tensor product and unit object.</summary>
/// <typeparam name="TObject">The object type.</typeparam>
/// <typeparam name="TMorphism">The morphism type.</typeparam>
public interface IMonoidalCategory<TObject, TMorphism> : ICategory<TObject, TMorphism>
{
    /// <summary>The monoidal unit object.</summary>
    static abstract TObject Unit { get; }

    /// <summary>The tensor product of two objects.</summary>
    /// <param name="left">The left object.</param>
    /// <param name="right">The right object.</param>
    /// <returns>Their tensor product.</returns>
    static abstract TObject TensorObject(TObject left, TObject right);

    /// <summary>The tensor product of two morphisms.</summary>
    /// <param name="left">The left morphism.</param>
    /// <param name="right">The right morphism.</param>
    /// <returns>Their tensor product.</returns>
    static abstract TMorphism TensorMorphism(TMorphism left, TMorphism right);
}

/// <summary>A monad in Kleisli form: a carrier endofunctor with return and bind.</summary>
/// <typeparam name="TCarrier">The carrier type (for example Option&lt;T&gt;).</typeparam>
/// <typeparam name="TElement">The value type inside the carrier.</typeparam>
public interface IMonad<TCarrier, TElement>
{
    /// <summary>Lifts a value into the monad.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Return value.</returns>
    static abstract TCarrier Return(TElement value);

    /// <summary>Sequences a monadic value with a Kleisli arrow.</summary>
    /// <param name="value">The monadic value.</param>
    /// <param name="next">The continuation producing a monadic value.</param>
    /// <returns>The bound result.</returns>
    static abstract TCarrier Bind(TCarrier value, Func<TElement, TCarrier> next);
}

/// <summary>A finite optional value carrying either nothing or one element.</summary>
/// <typeparam name="TElement">The element type.</typeparam>
/// <param name="HasValue">Whether a value is present.</param>
/// <param name="Value">The present value when HasValue is true.</param>
public readonly record struct Option<TElement>(bool HasValue, TElement Value)
{
    /// <summary>The empty option.</summary>
    public static Option<TElement> None => default;

    /// <summary>Wraps a present value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>A present option.</returns>
    public static Option<TElement> Some(TElement value) => new(true, value);
}

/// <summary>The Option monad with Return = Some and Bind = None-propagating map.</summary>
/// <typeparam name="TElement">The element type.</typeparam>
public readonly struct OptionMonad<TElement> : IMonad<Option<TElement>, TElement>
{
    /// <inheritdoc/>
    public static Option<TElement> Return(TElement value) => Option<TElement>.Some(value);

    /// <inheritdoc/>
    public static Option<TElement> Bind(Option<TElement> value, Func<TElement, Option<TElement>> next)
    {
        ArgumentNullException.ThrowIfNull(next);
        return value.HasValue ? next(value.Value) : Option<TElement>.None;
    }
}

/// <summary>A finite-set function with explicit source and target cardinalities.</summary>
/// <param name="SourceSize">The source cardinality.</param>
/// <param name="TargetSize">The target cardinality.</param>
/// <param name="Map">The function values.</param>
public sealed record FiniteFunction(int SourceSize, int TargetSize, Func<int, int> Map)
{
    /// <summary>Applies the function.</summary>
    /// <param name="value">A source element.</param>
    /// <returns>The image.</returns>
    public int Apply(int value) => Map(value);

    /// <summary>Whether two functions have the same endpoints and the same value at every element.</summary>
    /// <param name="other">The other function.</param>
    /// <returns>True when the two are the same function, whichever delegates compute them.</returns>
    public bool Equals(FiniteFunction? other) =>
        ReferenceEquals(this, other)
        || (other is not null
            && SourceSize == other.SourceSize
            && TargetSize == other.TargetSize
            && Enumerable.Range(0, SourceSize).All(element => Apply(element) == other.Apply(element)));

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(SourceSize);
        hash.Add(TargetSize);

        for (var element = 0; element < SourceSize; element++)
        {
            hash.Add(Apply(element));
        }

        return hash.ToHashCode();
    }
}

/// <summary>The cartesian monoidal category of finite sets and total functions.</summary>
public readonly struct FiniteSetCategory : IMonoidalCategory<int, FiniteFunction>
{
    /// <inheritdoc/>
    public static int Unit => 1;

    /// <inheritdoc/>
    public static int Source(FiniteFunction morphism) => morphism.SourceSize;

    /// <inheritdoc/>
    public static int Target(FiniteFunction morphism) => morphism.TargetSize;

    /// <inheritdoc/>
    public static FiniteFunction Identity(int value) => new(value, value, element => element);

    /// <inheritdoc/>
    public static FiniteFunction Compose(FiniteFunction after, FiniteFunction before) =>
        new(before.SourceSize, after.TargetSize, element => after.Apply(before.Apply(element)));

    /// <inheritdoc/>
    public static int TensorObject(int left, int right) => left * right;

    /// <inheritdoc/>
    public static FiniteFunction TensorMorphism(FiniteFunction left, FiniteFunction right) =>
        new(
            left.SourceSize * right.SourceSize,
            left.TargetSize * right.TargetSize,
            pair => left.Apply(pair / right.SourceSize) * right.TargetSize + right.Apply(pair % right.SourceSize));
}
