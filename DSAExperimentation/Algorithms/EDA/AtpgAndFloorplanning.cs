using DSAExperimentation.Domain.Computing.Circuits;

namespace DSAExperimentation.Algorithms.EDA;

/// <summary>Stuck-at fault simulation, test generation and fault equivalence over a circuit DAG.</summary>
public static class FaultSimulation
{
    /// <summary>The output signature of a stuck-at fault over all input assignments.</summary>
    /// <param name="circuit">The circuit.</param>
    /// <param name="gateIndex">The faulted gate index.</param>
    /// <param name="stuckValue">The stuck-at value.</param>
    /// <returns>A bit per input assignment and output pair.</returns>
    public static ulong Signature(BooleanCircuit circuit, int gateIndex, bool stuckValue)
    {
        ArgumentNullException.ThrowIfNull(circuit);
        if (circuit.InputCount > 6)
        {
            throw new ArgumentOutOfRangeException(nameof(circuit), "The finite witness handles at most six inputs.");
        }

        var assignments = 1 << circuit.InputCount;
        var outputs = circuit.Evaluate(new bool[circuit.InputCount]).Length;
        if (assignments * outputs > 63)
        {
            throw new ArgumentOutOfRangeException(nameof(circuit), "The signature has at most 63 bits.");
        }

        ulong signature = 0;
        var bit = 0;

        for (var assignment = 0; assignment < assignments; assignment++)
        {
            var input = new bool[circuit.InputCount];
            for (var index = 0; index < input.Length; index++)
            {
                input[index] = ((assignment >> index) & 1) != 0;
            }

            var faulted = circuit.EvaluateWithFault(input, gateIndex, stuckValue);
            foreach (var output in faulted)
            {
                if (output)
                {
                    signature |= 1UL << bit;
                }

                bit++;
            }
        }

        return signature;
    }

    /// <summary>Finds an input detecting a stuck-at fault, or null when the fault is undetectable.</summary>
    /// <param name="circuit">The circuit.</param>
    /// <param name="gateIndex">The faulted gate index.</param>
    /// <param name="stuckValue">The stuck-at value.</param>
    /// <returns>A detecting input assignment, or null.</returns>
    public static bool[]? FindTest(BooleanCircuit circuit, int gateIndex, bool stuckValue)
    {
        ArgumentNullException.ThrowIfNull(circuit);
        var assignments = 1 << circuit.InputCount;

        for (var assignment = 0; assignment < assignments; assignment++)
        {
            var input = new bool[circuit.InputCount];
            for (var index = 0; index < input.Length; index++)
            {
                input[index] = ((assignment >> index) & 1) != 0;
            }

            var good = circuit.Evaluate(input);
            var faulty = circuit.EvaluateWithFault(input, gateIndex, stuckValue);
            if (!good.SequenceEqual(faulty))
            {
                return input;
            }
        }

        return null;
    }

    /// <summary>Whether two stuck-at faults produce the same output behaviour on every input.</summary>
    /// <param name="circuit">The circuit.</param>
    /// <param name="firstGate">The first faulted gate.</param>
    /// <param name="firstStuck">The first stuck-at value.</param>
    /// <param name="secondGate">The second faulted gate.</param>
    /// <param name="secondStuck">The second stuck-at value.</param>
    /// <returns>True when the faults are equivalent.</returns>
    public static bool AreEquivalent(
        BooleanCircuit circuit, int firstGate, bool firstStuck, int secondGate, bool secondStuck) =>
        Signature(circuit, firstGate, firstStuck) == Signature(circuit, secondGate, secondStuck);
}

/// <summary>A slicing floorplan tree with hard blocks.</summary>
public abstract record SlicingNode
{
    /// <summary>The floorplan's width.</summary>
    public abstract double Width { get; }

    /// <summary>The floorplan's height.</summary>
    public abstract double Height { get; }

    /// <summary>The floorplan's area.</summary>
    public double Area => Width * Height;

    /// <summary>A leaf hard block.</summary>
    /// <param name="name">The block name.</param>
    /// <param name="width">The block width.</param>
    /// <param name="height">The block height.</param>
    /// <returns>The leaf node.</returns>
    public static SlicingNode Block(string name, double width, double height) => new Leaf(name, width, height);

    /// <summary>A vertical cut placing the right slice beside the left.</summary>
    /// <param name="left">The left child.</param>
    /// <param name="right">The right child.</param>
    /// <returns>The composed floorplan.</returns>
    public static SlicingNode SideBySide(SlicingNode left, SlicingNode right) =>
        new Horizontal(left, right);

    /// <summary>A horizontal cut stacking the top slice over the bottom.</summary>
    /// <param name="bottom">The bottom child.</param>
    /// <param name="top">The top child.</param>
    /// <returns>The composed floorplan.</returns>
    public static SlicingNode Stacked(SlicingNode bottom, SlicingNode top) =>
        new Vertical(bottom, top);

    /// <summary>A hard-block leaf.</summary>
    /// <param name="Name">The block name.</param>
    /// <param name="BlockWidth">The block width.</param>
    /// <param name="BlockHeight">The block height.</param>
    public sealed record Leaf(string Name, double BlockWidth, double BlockHeight) : SlicingNode
    {
        /// <inheritdoc/>
        public override double Width => BlockWidth;

        /// <inheritdoc/>
        public override double Height => BlockHeight;
    }

    /// <summary>A vertical cut joining left and right slices.</summary>
    /// <param name="Left">The left child.</param>
    /// <param name="Right">The right child.</param>
    public sealed record Horizontal(SlicingNode Left, SlicingNode Right) : SlicingNode
    {
        /// <inheritdoc/>
        public override double Width => Left.Width + Right.Width;

        /// <inheritdoc/>
        public override double Height => Math.Max(Left.Height, Right.Height);
    }

    /// <summary>A horizontal cut joining bottom and top slices.</summary>
    /// <param name="Bottom">The bottom child.</param>
    /// <param name="Top">The top child.</param>
    public sealed record Vertical(SlicingNode Bottom, SlicingNode Top) : SlicingNode
    {
        /// <inheritdoc/>
        public override double Width => Math.Max(Bottom.Width, Top.Width);

        /// <inheritdoc/>
        public override double Height => Bottom.Height + Top.Height;
    }
}
