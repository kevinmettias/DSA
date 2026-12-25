using DSAExperimentation.Domain.Computing.Pseudorandom;
using DSAExperimentation.Relations.Graphs.Grids;

namespace DSAExperimentation.Relations.Graphs.Cuts;

// The wires that cross the middle of a chip all need room there, so the cells are split between its halves with few nets
// across, and then each half is treated the same way until every cell has a slot of its own. A net that also has cells
// elsewhere is held to the half nearer to them by a pin, or the halves would be filled without regard to the rest of the
// chip. Empty slots take part as cells without nets, so both halves always come out exactly full.
/// <summary>Gives each cell a slot of a grid by splitting cells and grid in two again and again.</summary>
public static class MinCutPlacement
{
    /// <summary>Places the cells.</summary>
    /// <param name="cellCount">The number of cells, at most the number of slots.</param>
    /// <param name="nets">The cells of each net, without repeats.</param>
    /// <param name="rows">The rows of the grid.</param>
    /// <param name="columns">The columns of the grid.</param>
    /// <param name="attempts">How many random splits each cut is improved from.</param>
    /// <param name="seed">The seed of the random splits.</param>
    /// <returns>The slot of each cell.</returns>
    public static GridCell[] Place(
        int cellCount, IReadOnlyList<int[]> nets, int rows, int columns, int attempts = 8, ulong seed = 0)
    {
        ArgumentNullException.ThrowIfNull(nets);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(attempts);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(cellCount, rows * columns);
        var random = new Pcg32(seed);
        var regions = Enumerable.Repeat(new Region(0, 0, rows, columns), rows * columns).ToArray();
        var waiting = new Queue<Region>(regions[..1]);

        while (waiting.TryDequeue(out var region))
        {
            if (region.Slots == 1)
            {
                continue;
            }

            int[] cells = [.. Enumerable.Range(0, regions.Length).Where(cell => regions[cell] == region)];
            var (first, second) = region.Halves();
            var sides = Split(cells, first, second);
            for (var index = 0; index < cells.Length; index++)
            {
                regions[cells[index]] = sides[index] ? second : first;
            }

            waiting.Enqueue(first);
            waiting.Enqueue(second);
        }

        return [.. regions.Take(cellCount).Select(region => new GridCell(region.Row, region.Column))];

        bool[] Split(int[] cells, Region first, Region second)
        {
            var local = cells.Select((cell, index) => (cell, index)).ToDictionary(pair => pair.cell, pair => pair.index);
            var (firstPin, secondPin) = (cells.Length, cells.Length + 1);
            int[][] inside = [.. nets.Where(net => net.Any(local.ContainsKey)).Select(net =>
            {
                var outside = net.Where(cell => !local.ContainsKey(cell)).Select(cell => regions[cell]).ToArray();
                int[] pins = [.. outside.Any(first.IsNearerThan(second)) ? [firstPin] : (int[])[], .. outside.Any(second.IsNearerThan(first)) ? [secondPin] : (int[])[]];
                return (int[])[.. net.Where(local.ContainsKey).Select(cell => local[cell]), .. pins];
            })];
            int[] sizes = [.. Enumerable.Repeat(1, cells.Length), 0, 0];

            return Enumerable.Range(0, attempts)
                .Select(_ => HypergraphBisection.FiducciaMattheyses(
                    sizes, inside, [.. RandomSplit(cells.Length, second.Slots), false, true], second.Slots, second.Slots,
                    new HashSet<int> { firstPin, secondPin }))
                .MinBy(sides => HypergraphBisection.CutSize(inside, sides))!;
        }

        bool[] RandomSplit(int count, int seconds)
        {
            var sides = new bool[count];
            for (var index = 0; index < count; index++)
            {
                // Each cell goes over with the share of the places still open among the cells still to come.
                sides[index] = random.NextUInt32() % (uint)(count - index) < (uint)seconds;
                seconds -= sides[index] ? 1 : 0;
            }

            return sides;
        }
    }

    /// <summary>The length of the nets: half the outline of the smallest box around each.</summary>
    /// <param name="nets">The cells of each net.</param>
    /// <param name="slots">The slot of each cell.</param>
    /// <returns>The sum over the nets.</returns>
    public static int WireLength(IReadOnlyList<int[]> nets, IReadOnlyList<GridCell> slots)
    {
        ArgumentNullException.ThrowIfNull(nets);
        ArgumentNullException.ThrowIfNull(slots);
        return nets.Where(net => net.Length > 0).Sum(net =>
            net.Max(cell => slots[cell].Row) - net.Min(cell => slots[cell].Row)
            + net.Max(cell => slots[cell].Col) - net.Min(cell => slots[cell].Col));
    }

    private readonly record struct Region(int Row, int Column, int Height, int Width)
    {
        public int Slots => Height * Width;

        private bool IsTall => Height > Width;

        public (Region First, Region Second) Halves() => IsTall
            ? (this with { Height = Height / 2 }, this with { Row = Row + (Height / 2), Height = Height - (Height / 2) })
            : (this with { Width = Width / 2 }, this with { Column = Column + (Width / 2), Width = Width - (Width / 2) });

        public Func<Region, bool> IsNearerThan(Region other)
        {
            var self = this;
            return place => self.Distance(place) < other.Distance(place);
        }

        // Between the middles, in half slots so that it stays whole.
        private int Distance(Region other) =>
            Math.Abs((2 * Row) + Height - (2 * other.Row) - other.Height) + Math.Abs((2 * Column) + Width - (2 * other.Column) - other.Width);
    }
}
