namespace DSAExperimentation.Benchmarks.Tests;

// The structural walk a hand-written class's workload fingerprint is taken with (ARCHITECTURE 21.5):
// two graphs with the same values hash the same, and a different value, a differently-ordered array,
// or a different sharing of one node hashes apart.
public sealed partial class FingerprintWalkTests
{
    [Fact]
    public void Of_SameValues_IsEqual() =>
        Assert.Equal(FingerprintWalk.Of(new Sample()), FingerprintWalk.Of(new Sample()));

    [Fact]
    public void Of_AnotherValue_Differs() =>
        Assert.NotEqual(FingerprintWalk.Of(new Sample()), FingerprintWalk.Of(new Sample { Value = 2 }));

    [Fact]
    public void Of_AnotherOrder_Differs() =>
        Assert.NotEqual(FingerprintWalk.Of(new Sample()), FingerprintWalk.Of(new Sample { Values = [1, 3, 2] }));

    // The same two nodes reached twice is not the same workload as two nodes with equal values.
    [Fact]
    public void Of_ASharedNode_HashesApartFromTwoEqualNodes()
    {
        var shared = new Node { Value = 1 };
        var duplicated = new Duo { First = new Node { Value = 1 }, Second = new Node { Value = 1 } };

        Assert.NotEqual(
            FingerprintWalk.Of(new Duo { First = shared, Second = shared }),
            FingerprintWalk.Of(duplicated));
    }

    [Fact]
    public void Of_ACycle_Terminates()
    {
        var first = new Node { Value = 1 };
        var second = new Node { Value = 1 };
        first.Next = first;
        second.Next = second;

        Assert.Equal(FingerprintWalk.Of(first), FingerprintWalk.Of(second));
    }

    private sealed class Sample
    {
        public int Value = 1;

        public int[] Values = [1, 2, 3];
    }

    private sealed class Node
    {
        public int Value;

        public Node? Next;
    }

    private sealed class Duo
    {
        public Node? First;

        public Node? Second;
    }
}
