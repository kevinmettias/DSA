using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The review's search-tree discussion wants rotations reusable by a configuration's own node class,
// not only the plain binary node. A probe node with just the two links is what proves the primitive
// is generic over the link contract.
public sealed partial class BinaryTreeRotationsGeneralityTests
{
    [Fact]
    public void RotateLeft_OverAProbeNodeClass_AnswersTheSameShape()
    {
        var root = new ProbeNode(2) { Left = new ProbeNode(1), Right = new ProbeNode(3) };

        var rotated = BinaryTreeRotations.RotateLeft(root);

        Assert.Equal(3, rotated.Value);
        Assert.Same(root, rotated.Left);
        Assert.Equal(1, root.Left!.Value);
        Assert.Null(root.Right);
    }

    [Fact]
    public void RotateRight_OverAProbeNodeClass_AnswersTheSameShape()
    {
        var root = new ProbeNode(2) { Left = new ProbeNode(1), Right = new ProbeNode(3) };

        var rotated = BinaryTreeRotations.RotateRight(root);

        Assert.Equal(1, rotated.Value);
        Assert.Same(root, rotated.Right);
        Assert.Equal(3, root.Right!.Value);
        Assert.Null(root.Left);
    }

    [Fact]
    public void RotateLeft_MissingRightChild_ThrowsOnAProbeNode()
        => Assert.Throws<ArgumentException>(() => BinaryTreeRotations.RotateLeft(new ProbeNode(1)));

    private sealed class ProbeNode(int value) : IBinaryChildLinks<ProbeNode>
    {
        public int Value { get; } = value;

        public ProbeNode? Left { get; set; }

        public ProbeNode? Right { get; set; }
    }
}
