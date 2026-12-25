namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

// Over a set of n elements every type here has finitely many values, so each value is a number below the count of the type. An element
// is itself, a pair is written with two digits, and a function is written with one digit for each argument.
/// <summary>A type with one type variable, such as X → X → X.</summary>
public abstract record PolymorphicType
{
    /// <summary>The type variable by itself.</summary>
    public static PolymorphicType Variable { get; } = new VariableType();

    /// <summary>The type of the functions from one type to another.</summary>
    /// <param name="source">The type of the arguments.</param>
    /// <param name="target">The type of the results.</param>
    /// <returns>The function type.</returns>
    public static PolymorphicType Arrow(PolymorphicType source, PolymorphicType target) => new ArrowType(source, target);

    /// <summary>The type of the pairs from two types.</summary>
    /// <param name="first">The type of the first parts.</param>
    /// <param name="second">The type of the second parts.</param>
    /// <returns>The pair type.</returns>
    public static PolymorphicType Pair(PolymorphicType first, PolymorphicType second) => new PairType(first, second);

    /// <summary>How many values the type has when the variable stands for a finite set.</summary>
    /// <param name="size">The number of elements of the set.</param>
    /// <returns>The number of values.</returns>
    /// <exception cref="OverflowException">There are more than a whole number can count.</exception>
    public abstract int Count(int size);

    // Reynolds ("Types, Abstraction and Parametric Polymorphism", 1983): a relation between two sets gives one between the values of
    // any type over them. Functions are related when they send related arguments to related results.
    /// <summary>Whether two values are related, when a relation is given between the elements.</summary>
    /// <param name="elements">Whether the element of the first set given by the row is related to the one of the second given by the column.</param>
    /// <param name="first">A value over the first set.</param>
    /// <param name="second">A value over the second set.</param>
    /// <returns>True when they are related.</returns>
    public abstract bool AreRelated(bool[,] elements, int first, int second);
}

/// <summary>The type variable by itself.</summary>
public sealed record VariableType : PolymorphicType
{
    /// <inheritdoc/>
    public override int Count(int size) => size;

    /// <inheritdoc/>
    public override bool AreRelated(bool[,] elements, int first, int second)
    {
        ArgumentNullException.ThrowIfNull(elements);
        return elements[first, second];
    }
}

/// <summary>The type of the pairs from two types.</summary>
/// <param name="First">The type of the first parts.</param>
/// <param name="Second">The type of the second parts.</param>
public sealed record PairType(PolymorphicType First, PolymorphicType Second) : PolymorphicType
{
    /// <inheritdoc/>
    public override int Count(int size) => checked(First.Count(size) * Second.Count(size));

    /// <inheritdoc/>
    public override bool AreRelated(bool[,] elements, int first, int second)
    {
        ArgumentNullException.ThrowIfNull(elements);
        var (firstCount, secondCount) = (Second.Count(elements.GetLength(0)), Second.Count(elements.GetLength(1)));
        return First.AreRelated(elements, first / firstCount, second / secondCount) && Second.AreRelated(elements, first % firstCount, second % secondCount);
    }
}

/// <summary>The type of the functions from one type to another.</summary>
/// <param name="Source">The type of the arguments.</param>
/// <param name="Target">The type of the results.</param>
public sealed record ArrowType(PolymorphicType Source, PolymorphicType Target) : PolymorphicType
{
    /// <inheritdoc/>
    public override int Count(int size) => Enumerable.Repeat(Target.Count(size), Source.Count(size)).Aggregate(1, (count, results) => checked(count * results));

    /// <summary>Applies a function.</summary>
    /// <param name="size">The number of elements of the set.</param>
    /// <param name="function">The function's number.</param>
    /// <param name="argument">The argument's number.</param>
    /// <returns>The number of the result.</returns>
    public int Apply(int size, int function, int argument)
    {
        var results = Target.Count(size);
        return Enumerable.Repeat(results, argument).Aggregate(function, (rest, radix) => rest / radix) % results;
    }

    /// <summary>The number of a function.</summary>
    /// <param name="size">The number of elements of the set.</param>
    /// <param name="function">The function.</param>
    /// <returns>Its number.</returns>
    public int NumberOf(int size, Func<int, int> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return Enumerable.Range(0, Source.Count(size)).Reverse().Aggregate(0, (number, argument) => checked((number * Target.Count(size)) + function(argument)));
    }

    /// <inheritdoc/>
    public override bool AreRelated(bool[,] elements, int first, int second)
    {
        ArgumentNullException.ThrowIfNull(elements);
        var (firstSize, secondSize) = (elements.GetLength(0), elements.GetLength(1));

        for (var left = 0; left < Source.Count(firstSize); left++)
        {
            for (var right = 0; right < Source.Count(secondSize); right++)
            {
                if (Source.AreRelated(elements, left, right)
                    && !Target.AreRelated(elements, Apply(firstSize, first, left), Apply(secondSize, second, right)))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
