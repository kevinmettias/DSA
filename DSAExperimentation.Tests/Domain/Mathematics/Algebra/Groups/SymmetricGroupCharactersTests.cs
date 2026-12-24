using DSAExperimentation.Domain.Mathematics.Algebra.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Groups;

// The characters against what is known of them without the strip rule: the written table of S3, the characters that count
// the points a permutation leaves in place, and the laws that hold for every character table.
public sealed class SymmetricGroupCharactersTests
{
    [Fact]
    public void OnThreeThings_TheyAreTheWrittenTable()
    {
        int[][] classes = [[1, 1, 1], [2, 1], [3]];
        int[][] shapes = [[3], [1, 1, 1], [2, 1]];

        Assert.Equal(
            StandardModel.Irreps.Select(irrep => irrep.Values.Select(value => (long)value)),
            shapes.Select(shape => classes.Select(cycles => SymmetricGroupCharacters.Value(shape, cycles))));
    }

    // One row is the trivial character, one column the sign, and a row with one box below it counts the points left in place, less one.
    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(8)]
    public void TheSimplestShapes_HaveTheirKnownCharacters(int size)
    {
        foreach (var cycles in SymmetricGroupCharacters.Partitions(size))
        {
            Assert.Equal(1, SymmetricGroupCharacters.Value([size], cycles));
            Assert.Equal((size - cycles.Length) % 2 == 0 ? 1 : -1, SymmetricGroupCharacters.Value([.. Enumerable.Repeat(1, size)], cycles));
            Assert.Equal(cycles.Count(length => length == 1) - 1, SymmetricGroupCharacters.Value([size - 1, 1], cycles));
        }
    }

    // The product of two different rows, each class counted with its size, is 0, and of a row with itself the group's order.
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(6)]
    public void DifferentCharacters_AreOrthogonal(int size)
    {
        var sizes = CycleIndex.SymmetricGroup(size).TermCounts;
        var partitions = SymmetricGroupCharacters.Partitions(size);
        var order = sizes.Values.Sum();

        Assert.Equal(sizes.Count, partitions.Count);

        foreach (var first in partitions)
        {
            foreach (var second in partitions)
            {
                var product = partitions.Sum(cycles => sizes[string.Join(',', cycles.Order())]
                    * SymmetricGroupCharacters.Value(first, cycles)
                    * SymmetricGroupCharacters.Value(second, cycles));

                Assert.Equal(first == second ? order : 0, product);
            }
        }
    }

    // The dimension is 10! over the product of the hook lengths, 7·5·3·1, 5·3·1, 3·1 and 1 in the four rows.
    [Fact]
    public void OnTheIdentity_TheCharacterIsTheDimension()
    {
        Assert.Equal(768, SymmetricGroupCharacters.Value([4, 3, 2, 1], [.. Enumerable.Repeat(1, 10)]));
        Assert.Equal(1, SymmetricGroupCharacters.Value([], []));
    }

    [Fact]
    public void PartitionsOfDifferentNumbers_AreRefused()
    {
        Assert.Throws<ArgumentException>(() => SymmetricGroupCharacters.Value([3], [2]));
        Assert.Throws<ArgumentException>(() => SymmetricGroupCharacters.Value([3, 0], [3]));
        Assert.Throws<ArgumentException>(() => SymmetricGroupCharacters.Value([3], [4, -1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => SymmetricGroupCharacters.Partitions(-1));
    }
}
