namespace DSAExperimentation.Relations.Spaces.Packings;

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
