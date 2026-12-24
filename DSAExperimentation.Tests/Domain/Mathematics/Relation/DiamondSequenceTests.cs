using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class DiamondSequenceTests
{
    // Every guess at a place above 0 is wrong, whether the guesses are constant, clever or random.
    [Fact]
    public void NoGuess_IsRight()
    {
        var random = new Random(198);
        var table = Enumerable.Range(0, 60).Select(_ => Enumerable.Range(0, 60).Select(_ => random.Next(2) == 0).ToArray()).ToArray();
        Func<int, int, bool>[] sequences =
        [
            (_, _) => false, (_, _) => true, (place, _) => place % 2 == 0, (_, number) => number % 2 == 0, (place, number) => (place + number) % 3 == 0,
            (place, number) => table[place][number],
        ];

        Assert.All(sequences, guess =>
        {
            var missed = DiamondSequence.Missed((place, number) => number < place ? guess(place, number) : throw new InvalidOperationException());
            Assert.All(Enumerable.Range(1, 59), place =>
                Assert.Contains(Enumerable.Range(0, place), number => missed(number) != guess(place, number)));
        });
    }
}
