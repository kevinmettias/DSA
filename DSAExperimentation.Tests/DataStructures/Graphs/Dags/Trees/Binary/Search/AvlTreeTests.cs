using System.Reflection;
using DSAExperimentation.DataStructures.Capabilities.OrderedSets;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The review's search-tree family, the AVL configuration: deterministic height balance through the
// shared rotations. The map laws and the height bound are what make it AVL rather than a plain BST;
// the invariant fact holds every stored height to its subtree, which the sorted input cannot see
// because it takes only single rotations. Since S12 the one-argument tree is the two-argument engine
// over a run-time comparer, so the invariant reads the engine's root through it; and a struct order of
// the test's own, descending, and the one-argument tree given a descending comparer object, answer as a
// sorted set under the reversed comparer, extremes included.
public sealed partial class AvlTreeTests
{
    private const int Seed = 2026;
    private const int Operations = 3000;
    private const int Values = 200;

    private static readonly FieldInfo TreeField =
        RequiredField(typeof(AvlTree<int>), BindingFlags.NonPublic | BindingFlags.Instance, "_tree");

    private static readonly FieldInfo RootField =
        RequiredField(TreeField.FieldType, BindingFlags.NonPublic | BindingFlags.Instance, "_root");

    private static readonly Type NodeType = RootField.FieldType;

    private static readonly PropertyInfo HeightProperty =
        RequiredProperty(NodeType, "Height");

    private static readonly PropertyInfo LeftProperty =
        RequiredProperty(NodeType, "Left");

    private static readonly PropertyInfo RightProperty =
        RequiredProperty(NodeType, "Right");

    [Fact]
    public void SortedInput_KeepsTheHeightLogarithmic()
    {
        var tree = new AvlTree<int>();

        for (var value = 0; value < 1_000; value++)
        {
            tree.Insert(value);
        }

        Assert.Equal(1_000, tree.Count);
        Assert.All(Enumerable.Range(0, 1_000), value => Assert.True(tree.Has(value)));

        var bound = 2 * (int)Math.Ceiling(Math.Log2(1_001));
        Assert.True(tree.Height <= bound, $"height {tree.Height} exceeded {bound}");
    }

    [Fact]
    public void Delete_KeepsMembershipExact()
    {
        var tree = new AvlTree<int>();

        foreach (var value in new[] { 5, 3, 8, 1, 4, 7, 9 })
        {
            tree.Insert(value);
        }

        Assert.True(tree.TryDelete(3));
        Assert.False(tree.Has(3));
        Assert.Equal(6, tree.Count);
        Assert.All(new[] { 1, 4, 5, 7, 8, 9 }, value => Assert.True(tree.Has(value)));
        Assert.False(tree.TryDelete(3));
    }

    [Fact]
    public void RandomOperations_AgreeWithAReferenceSet()
    {
        var random = new Random(20261205);
        var tree = new AvlTree<int>();
        var present = new HashSet<int>();

        for (var step = 0; step < 500; step++)
        {
            var value = random.Next(0, 80);

            if (step % 3 == 0)
            {
                Assert.Equal(present.Remove(value), tree.TryDelete(value));
            }
            else
            {
                tree.Insert(value);
                present.Add(value);
            }

            Assert.Equal(present.Count, tree.Count);
        }

        for (var value = 0; value < 80; value++)
        {
            Assert.Equal(present.Contains(value), tree.Has(value));
        }
    }

    [Fact]
    public void DuplicateInsert_IsIgnored()
    {
        var tree = new AvlTree<int>();
        tree.Insert(4);
        tree.Insert(4);

        Assert.Equal(1, tree.Count);
    }

    [Fact]
    public void EveryInsertPermutation_KeepsEveryStoredHeightTrueAndBalanced()
    {
        foreach (var permutation in Permutations(Enumerable.Range(0, 7).ToArray()))
        {
            var tree = new AvlTree<int>();

            foreach (var value in permutation)
            {
                tree.Insert(value);
            }

            var actualHeight = AssertStoredHeights(tree);
            Assert.Equal(actualHeight, tree.Height);
        }
    }

    [Fact]
    public void RandomOperations_KeepEveryStoredHeightTrueAndBalanced()
    {
        for (var seed = 0; seed < 50; seed++)
        {
            var random = new Random(seed);
            var tree = new AvlTree<int>();

            for (var step = 0; step < 500; step++)
            {
                var value = random.Next(0, 80);

                if (step % 3 == 0)
                {
                    tree.TryDelete(value);
                }
                else
                {
                    tree.Insert(value);
                }
            }

            var actualHeight = AssertStoredHeights(tree);
            Assert.Equal(actualHeight, tree.Height);
        }
    }

    [Fact]
    public void AStructOrderAndAComparerObject_AnswerAsTheSortedSetUnderTheSameOrder()
    {
        var descending = Comparer<int>.Create((left, right) => right.CompareTo(left));
        var tree = new AvlTree<int, Descending>(default);
        var byObject = new AvlTree<int>(descending);
        var model = new SortedSet<int>(descending);
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var value = random.Next(Values);

            switch (random.Next(3))
            {
                case 0:
                    var removed = model.Remove(value);
                    Assert.Equal(removed, tree.TryDelete(value));
                    Assert.Equal(removed, byObject.TryDelete(value));
                    break;
                case 1:
                    tree.Insert(value);
                    byObject.Insert(value);
                    model.Add(value);
                    break;
                default:
                    Assert.Equal(model.Contains(value), tree.Has(value));
                    Assert.Equal(model.Contains(value), byObject.Has(value));
                    break;
            }

            AssertExtremes(model, tree);
            AssertExtremes(model, byObject);
        }
    }

    private static void AssertExtremes(SortedSet<int> model, IOrderedSet<int> set)
    {
        Assert.Equal(model.Count > 0, set.TryGetMinimum(out var minimum));
        Assert.Equal(model.Count > 0, set.TryGetMaximum(out var maximum));

        if (model.Count > 0)
        {
            Assert.Equal(model.Min, minimum);
            Assert.Equal(model.Max, maximum);
        }
    }

    [Fact]
    public void TheStructComparers_AgreeWithTheDefaultComparer()
    {
        var random = new Random(Seed + 1);
        var strings = new[] { null, "", "a", "ab", "b", "B" };

        for (var trial = 0; trial < Operations; trial++)
        {
            var (left, right) = (random.Next(-Values, Values), random.Next(-Values, Values));
            Assert.Equal(Math.Sign(Comparer<int>.Default.Compare(left, right)), Math.Sign(default(NaturalOrderComparer<int>).Compare(left, right)));
        }

        foreach (var left in strings)
        {
            foreach (var right in strings)
            {
                var expected = Math.Sign(Comparer<string>.Default.Compare(left, right));
                Assert.Equal(expected, Math.Sign(default(NaturalOrderComparer<string>).Compare(left, right)));
                Assert.Equal(expected, Math.Sign(new RuntimeComparer<string>(Comparer<string>.Default).Compare(left, right)));
            }
        }

        Assert.Throws<ArgumentNullException>(() => new RuntimeComparer<int>(null!));
    }

    private static FieldInfo RequiredField(Type type, BindingFlags flags, string name) =>
        type.GetField(name, flags)
        ?? throw new InvalidOperationException($"{type.Name} no longer declares the private field {name}.");

    private static PropertyInfo RequiredProperty(Type type, string name) =>
        type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance)
        ?? throw new InvalidOperationException($"{type.Name} no longer declares the property {name}.");

    private static int AssertStoredHeights(AvlTree<int> tree) =>
        AssertStoredHeights(RootField.GetValue(TreeField.GetValue(tree)));

    private static int AssertStoredHeights(object? node)
    {
        if (node is null)
        {
            return 0;
        }

        var left = AssertStoredHeights(LeftProperty.GetValue(node));
        var right = AssertStoredHeights(RightProperty.GetValue(node));
        var actual = 1 + Math.Max(left, right);

        if (HeightProperty.GetValue(node) is not int stored)
        {
            throw new InvalidOperationException("An AvlNode's Height property did not answer an int.");
        }

        Assert.Equal(actual, stored);
        Assert.True(Math.Abs(left - right) <= 1);
        return actual;
    }

    private static IEnumerable<int[]> Permutations(int[] values)
    {
        if (values.Length <= 1)
        {
            yield return values;
            yield break;
        }

        for (var index = 0; index < values.Length; index++)
        {
            foreach (var tail in Permutations(Skipping(values, index)))
            {
                var permutation = new int[values.Length];
                permutation[0] = values[index];
                tail.CopyTo(permutation, 1);
                yield return permutation;
            }
        }
    }

    private static int[] Skipping(int[] values, int index)
    {
        var rest = new int[values.Length - 1];
        Array.Copy(values, 0, rest, 0, index);
        Array.Copy(values, index + 1, rest, index, values.Length - index - 1);
        return rest;
    }

    // Larger values first: a static order the library does not ship, so the order dimension is shown open.
    private readonly struct Descending : IComparer<int>
    {
        public int Compare(int x, int y) => y.CompareTo(x);
    }
}
