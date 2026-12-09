namespace DSAExperimentation.DataStructures.Capabilities.Spatial;

// An inclusive axis-aligned rectangle (program S), the shape the range-counting implementations compare a query
// against: whether it holds a point, holds another box whole, or misses it.
internal readonly record struct AxisBox(int MinX, int MinY, int MaxX, int MaxY)
{
    // A box with a minimum above its maximum holds nothing.
    public bool IsEmpty => MinX > MaxX || MinY > MaxY;

    public bool Contains(int x, int y) => MinX <= x && x <= MaxX && MinY <= y && y <= MaxY;

    public bool Contains(AxisBox other) => MinX <= other.MinX && other.MaxX <= MaxX && MinY <= other.MinY && other.MaxY <= MaxY;

    public bool IsDisjointFrom(AxisBox other) => other.MaxX < MinX || MaxX < other.MinX || other.MaxY < MinY || MaxY < other.MinY;

    // The smallest box holding this one and a point.
    public AxisBox Including(int x, int y) => new(Math.Min(MinX, x), Math.Min(MinY, y), Math.Max(MaxX, x), Math.Max(MaxY, y));
}
