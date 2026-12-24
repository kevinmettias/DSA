using DSAExperimentation.DataStructures.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences;

public sealed class RrbVectorTests
{
    private const int Width = 4;

    // Appending alone builds the radix tree: the least depth whose Width^depth slots hold every element.
    [Fact]
    public void Append_KeepsTheTreeAsShallowAsItsElementsAllow()
    {
        var vector = RrbVector<int>.Empty;
        Assert.Equal(0, vector.Depth);

        var (depth, capacity) = (1, Width);
        for (var length = 1; length <= 1100; length++)
        {
            vector = vector.Append(length);
            if (length > capacity)
            {
                (depth, capacity) = (depth + 1, capacity * Width);
            }

            Assert.Equal(depth, vector.Depth);
        }
    }

    [Fact]
    public void Concat_RebuildsOnlyTheSeam()
    {
        var left = Counting(0, 1000);
        var right = Counting(1000, 1500);

        var joined = left.Concat(right);
        var rebuilt = joined.SharedNodeCount(joined) - joined.SharedNodeCount(left) - joined.SharedNodeCount(right);

        Assert.Equal(Enumerable.Range(0, 2500), Elements(joined));
        Assert.InRange(rebuilt, 1, 2 * Width * joined.Depth);
    }

    [Fact]
    public void Slice_OfTheLastElementsIsAsShallowAsAVectorOfThem()
    {
        var vector = Counting(0, 65);

        Assert.Equal(1, vector.Slice(64, 1).Depth);
        Assert.Equal(1, vector.Slice(63, 2).Depth);
        Assert.Equal([63, 64], Elements(vector.Slice(63, 2)));
    }

    // Random mixes of every operation against plain arrays, checking each new version, the version it came from
    // and the depth bound: a root with two children, the first of them binary or wider all the way down.
    [Fact]
    public void Operations_MatchArraysAndStayLogarithmicallyDeep()
    {
        var random = new Random(20261223);
        var versions = new List<(RrbVector<int> Vector, int[] Model)> { (RrbVector<int>.Empty, []) };

        for (var step = 0; step < 6000; step++)
        {
            var (vector, model) = versions[random.Next(versions.Count)];
            var (other, otherModel) = versions[random.Next(versions.Count)];
            var start = random.Next(model.Length + 1);
            var length = random.Next(model.Length - start + 1);

            var next = random.Next(5) switch
            {
                0 => (vector.Append(step), [.. model, step]),
                1 => (vector.Prepend(step), [step, .. model]),
                2 when model.Length + otherModel.Length <= 600 => (vector.Concat(other), [.. model, .. otherModel]),
                3 => (vector.Slice(start, length), model[start..(start + length)]),
                _ => AppendMany(vector, model, random.Next(20)),
            };

            Assert.Equal(next.Item2, Elements(next.Item1));
            Assert.Equal(model, Elements(vector));
            Assert.Equal(next.Item2.Length, next.Item1.RelaxedChunkSizes.Sum());
            Assert.True(
                next.Item1.Depth <= 1 || (1 << (next.Item1.Depth - 1)) < next.Item1.Length,
                $"{next.Item1.Length} elements are {next.Item1.Depth} levels deep.");

            if (versions.Count < 40)
            {
                versions.Add(next);
            }
            else
            {
                versions[random.Next(1, versions.Count)] = next;
            }
        }
    }

    [Fact]
    public void RepeatedPrepend_StaysLogarithmicallyDeep()
    {
        var vector = RrbVector<int>.Empty;
        for (var value = 999; value >= 0; value--)
        {
            vector = vector.Prepend(value);
        }

        Assert.Equal(Enumerable.Range(0, 1000), Elements(vector));
        Assert.InRange(vector.Depth, 5, 10);
    }

    private static (RrbVector<int> Vector, int[] Model) AppendMany(RrbVector<int> vector, int[] model, int count)
    {
        for (var value = 0; value < count; value++)
        {
            vector = vector.Append(value);
        }

        return (vector, [.. model, .. Enumerable.Range(0, count)]);
    }

    private static RrbVector<int> Counting(int first, int count)
    {
        var vector = RrbVector<int>.Empty;
        for (var value = first; value < first + count; value++)
        {
            vector = vector.Append(value);
        }

        return vector;
    }

    private static int[] Elements(RrbVector<int> vector) =>
        [.. Enumerable.Range(0, vector.Length).Select(vector.Get)];
}
