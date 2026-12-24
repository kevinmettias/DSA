using System.Collections.Immutable;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Operads;

// With nothing known about some generating operations, a composite of them is just the tree that says which output goes into
// which input, with a name at every leaf. To say what the generators mean in another operad is to say what all trees mean,
// in one way only, and that is why these trees are free: every other operad is trees up to some equations.
/// <summary>A composite of generating operations as a tree, whose leaves are its inputs.</summary>
/// <typeparam name="TGenerator">The generating operations.</typeparam>
public abstract record OperadTree<TGenerator>;

/// <summary>An input.</summary>
/// <typeparam name="TGenerator">The generating operations.</typeparam>
/// <param name="Index">Which input of the whole composite it is, counted from 0.</param>
public sealed record OperadInput<TGenerator>(int Index) : OperadTree<TGenerator>;

/// <summary>A generating operation applied to composites.</summary>
/// <typeparam name="TGenerator">The generating operations.</typeparam>
/// <param name="Generator">The operation.</param>
/// <param name="Children">What goes into each of its inputs.</param>
public sealed record OperadNode<TGenerator>(TGenerator Generator, ImmutableArray<OperadTree<TGenerator>> Children) : OperadTree<TGenerator>
{
    /// <summary>Compares the operation and what goes into its inputs.</summary>
    /// <param name="other">Another composite.</param>
    /// <returns>True for the same tree.</returns>
    public bool Equals(OperadNode<TGenerator>? other) => other is not null
        && EqualityComparer<TGenerator>.Default.Equals(Generator, other.Generator) && Children.SequenceEqual(other.Children);

    /// <inheritdoc/>
    public override int GetHashCode() => Children.Aggregate(HashCode.Combine(Generator), HashCode.Combine);
}

/// <summary>The free operad on some generating operations. A tree of it has each of its inputs at one leaf.</summary>
/// <typeparam name="TGenerator">The generating operations.</typeparam>
public readonly struct FreeOperad<TGenerator> : IOperad<OperadTree<TGenerator>>
{
    /// <inheritdoc/>
    public static OperadTree<TGenerator> Identity { get; } = new OperadInput<TGenerator>(0);

    /// <inheritdoc/>
    public static int Arity(OperadTree<TGenerator> operation) =>
        operation is OperadNode<TGenerator> node ? node.Children.Sum(Arity) : 1;

    /// <inheritdoc/>
    public static OperadTree<TGenerator> Compose(OperadTree<TGenerator> outer, int inputIndex, OperadTree<TGenerator> inner)
    {
        OperadInputs.Require(Arity(outer), inputIndex);
        var arity = Arity(inner);
        var moved = Replace(inner, input => new OperadInput<TGenerator>(input + inputIndex));
        return Replace(outer, input => input == inputIndex
            ? moved
            : new OperadInput<TGenerator>(OperadInputs.Moved(input, inputIndex, arity)));
    }

    /// <inheritdoc/>
    public static OperadTree<TGenerator> Permute(OperadTree<TGenerator> operation, Permutation permutation) =>
        permutation.Degree == Arity(operation)
            ? Replace(operation, input => new OperadInput<TGenerator>(permutation.Apply(input)))
            : throw new ArgumentException("The permutation does not rename that many inputs.", nameof(permutation));

    /// <summary>Reads a tree in another operad.</summary>
    /// <typeparam name="TOperation">The operations of the other operad.</typeparam>
    /// <typeparam name="TOperad">The other operad.</typeparam>
    /// <param name="tree">The tree.</param>
    /// <param name="meaning">What each generator is there.</param>
    /// <returns>The composite of those operations that the tree describes.</returns>
    /// <exception cref="ArgumentException">A generator does not have as many inputs as its node has children.</exception>
    public static TOperation Interpret<TOperation, TOperad>(OperadTree<TGenerator> tree, Func<TGenerator, TOperation> meaning)
        where TOperad : struct, IOperad<TOperation>
    {
        ArgumentNullException.ThrowIfNull(meaning);
        var leaves = new List<int>();
        var operation = Read(tree);
        return TOperad.Permute(operation, Permutation.FromImages([.. leaves]));

        // The operation with its inputs numbered from left to right; the names of those are noted on the way.
        TOperation Read(OperadTree<TGenerator> part)
        {
            if (part is not OperadNode<TGenerator> node)
            {
                leaves.Add(((OperadInput<TGenerator>)part).Index);
                return TOperad.Identity;
            }

            var result = meaning(node.Generator);

            if (TOperad.Arity(result) != node.Children.Length)
            {
                throw new ArgumentException("A generator has another number of inputs than its node.", nameof(meaning));
            }

            TOperation[] parts = [.. node.Children.Select(Read)];

            // From the last input to the first, so that the numbers of those still to come do not change.
            for (var input = parts.Length - 1; input >= 0; input--)
            {
                result = TOperad.Compose(result, input, parts[input]);
            }

            return result;
        }
    }

    private static OperadTree<TGenerator> Replace(OperadTree<TGenerator> tree, Func<int, OperadTree<TGenerator>> input) => tree switch
    {
        OperadNode<TGenerator> node => node with { Children = [.. node.Children.Select(child => Replace(child, input))] },
        OperadInput<TGenerator> leaf => input(leaf.Index),
        _ => throw new ArgumentException("A tree is an input or an operation.", nameof(tree)),
    };
}
