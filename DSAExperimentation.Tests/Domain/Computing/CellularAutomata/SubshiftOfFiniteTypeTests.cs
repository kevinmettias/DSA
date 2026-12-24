using System.Numerics;
using DSAExperimentation.Domain.Computing.CellularAutomata;

namespace DSAExperimentation.Tests.Domain.Computing.CellularAutomata;

public sealed class SubshiftOfFiniteTypeTests
{
    // Without two ones in a row the words are counted by Fibonacci's numbers and the repeating rows by Lucas's.
    [Fact]
    public void GoldenMeanShift_CountsFibonacciWordsAndLucasRows()
    {
        var shift = new SubshiftOfFiniteType(2, [1, 1]);

        Assert.Equal([1, 2, 3, 5, 8, 13, 21, 34], Enumerable.Range(0, 8).Select(shift.CountWords));
        Assert.Equal([1, 3, 4, 7, 11, 18, 29, 47], Enumerable.Range(1, 8).Select(shift.CountPeriodic));
        Assert.Equal(Math.Log((1 + Math.Sqrt(5)) / 2), shift.Entropy(), 1e-13);
        Assert.False(shift.Occurs([0, 1, 1, 0]));
        Assert.True(shift.Occurs([1, 0, 1]));
        Assert.True(shift.IsIrreducible);
    }

    // The capacities of the run-length codes of magnetic and optical discs, in bits, as tabulated since Tang and Bahl (1970):
    // between two ones stand at least d and at most k zeros.
    [Theory]
    [InlineData(1, 3, 0.5515)]
    [InlineData(1, 7, 0.6793)]
    [InlineData(2, 7, 0.5174)]
    [InlineData(2, 10, 0.5418)]
    public void Entropy_OfRunLengthLimitedRows_IsTheTabulatedCapacity(int least, int most, double bits)
    {
        int[][] tooShort = [.. Enumerable.Range(0, least).Select(zeros => (int[])[1, .. new int[zeros], 1])];
        var shift = new SubshiftOfFiniteType(2, [.. tooShort, new int[most + 1]]);

        Assert.Equal(bits, shift.Entropy() / Math.Log(2), 0.00005);
    }

    // The word 12 contains no forbidden word, but nothing can follow it.
    [Fact]
    public void Occurs_WordThatNoRowContinues_IsFalse()
    {
        var shift = new SubshiftOfFiniteType(3, [2, 0], [2, 1], [2, 2]);

        Assert.True(shift.Avoids([1, 2]));
        Assert.False(shift.Occurs([1, 2]));
        Assert.False(shift.Occurs([2]));
        Assert.Equal(4, shift.CountWords(2));
        Assert.Equal(Math.Log(2), shift.Entropy(), 1e-13);
    }

    [Fact]
    public void Shift_WithoutRowsOrWithSeparateParts_SaysSo()
    {
        var empty = new SubshiftOfFiniteType(2, [0, 0], [1, 1], [0, 1, 0]);
        Assert.True(empty.IsEmpty);
        Assert.False(empty.IsIrreducible);
        Assert.Equal(BigInteger.Zero, empty.CountWords(3));
        Assert.Equal(double.NegativeInfinity, empty.Entropy());

        // Once a one has come, only ones follow.
        var oneWay = new SubshiftOfFiniteType(2, [1, 0]);
        Assert.False(oneWay.IsEmpty);
        Assert.False(oneWay.IsIrreducible);
        Assert.Equal(6, oneWay.CountWords(5));
        Assert.Equal(2, oneWay.CountPeriodic(5));
    }

    [Fact]
    public void Counts_OfRandomShifts_AgreeWithListingTheRepeatingRows()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 60; round++)
        {
            int[][] forbidden = [.. Enumerable.Range(0, random.Next(1, 4)).Select(_ => Enumerable.Range(0, random.Next(1, 5)).Select(_ => random.Next(2)).ToArray())];
            var shift = new SubshiftOfFiniteType(2, forbidden);

            for (var period = 1; period <= 7; period++)
            {
                // A row that repeats avoids the words when enough of its repetitions do.
                var rows = Enumerable.Range(0, 1 << period)
                    .Select(mask => Enumerable.Range(0, period * 6).Select(cell => (mask >> (cell % period)) & 1).ToArray())
                    .Count(shift.Avoids);

                Assert.Equal(rows, shift.CountPeriodic(period));
            }

            // The words that occur are those that go on in both directions for any length. What comes after a word and what comes before
            // it only leave each other alone when the word is as long as the shift remembers, which is three symbols here, and twelve
            // more on each side outlast every graph.
            for (var length = 1; length <= 4; length++)
            {
                var words = Enumerable.Range(0, 1 << length).Select(mask => Enumerable.Range(0, length).Select(cell => (mask >> cell) & 1).ToArray()).ToList();

                Assert.Equal(words.Count(shift.Occurs), shift.CountWords(length));
                Assert.All(words, word => Assert.Equal(
                    Enumerable.Range(0, 8).Select(mask => (int[])[.. word, mask & 1, (mask >> 1) & 1, mask >> 2])
                        .Any(longer => GoesOn(shift, longer, 12) && GoesBack(shift, longer, 12)),
                    shift.Occurs(word)));
            }
        }
    }

    private static bool GoesOn(SubshiftOfFiniteType shift, int[] word, int steps) =>
        shift.Avoids(word) && (steps == 0 || GoesOn(shift, [.. word, 0], steps - 1) || GoesOn(shift, [.. word, 1], steps - 1));

    private static bool GoesBack(SubshiftOfFiniteType shift, int[] word, int steps) =>
        shift.Avoids(word) && (steps == 0 || GoesBack(shift, [0, .. word], steps - 1) || GoesBack(shift, [1, .. word], steps - 1));
}
