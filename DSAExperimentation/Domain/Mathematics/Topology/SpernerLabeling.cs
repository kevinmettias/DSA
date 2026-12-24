namespace DSAExperimentation.Domain.Mathematics.Topology;

// The points of the simplex are written with coordinates that are not negative and add up to the grid size, and each is labelled
// with one of its coordinates that are not 0. The steps e₁-e₀, e₂-e₁, …, e₀-e_k, taken in some order from a grid point, lead
// through the corners of a small cell and back to the start, and these cells fill the simplex. A cell whose corners have all k + 1
// labels is found by walking: enter it through the side with the labels below k; if the corner across has label k, the cell is
// complete, and it is a side of a cell with one coordinate more. Otherwise that corner's label is there twice, and the walk leaves
// through the side across from the older one. Each cell and side of this kind has one way in and one way out, so the walk never
// comes back, and it can only end at a complete cell with all coordinates.
/// <summary>Finds a small cell whose corners have all labels, when each point is labelled with a coordinate that is not 0 there.</summary>
public static class SpernerLabeling
{
    /// <summary>Follows the walk from the first corner of the simplex to a complete cell.</summary>
    /// <param name="dimension">The dimension of the simplex; points have one coordinate more.</param>
    /// <param name="grid">Into how many parts each edge is cut; the coordinates of a point add up to this.</param>
    /// <param name="labelOf">Gives a point the place of one of its coordinates that are not 0.</param>
    /// <returns>The corners of the cell; the one at each place has that label.</returns>
    /// <exception cref="ArgumentException">A label is not the place of a coordinate that is not 0.</exception>
    public static int[][] CompleteCell(int dimension, int grid, Func<IReadOnlyList<int>, int> labelOf)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dimension);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(grid);
        ArgumentNullException.ThrowIfNull(labelOf);
        var start = new int[dimension + 1];
        start[0] = grid;
        var walk = new Walk(start, point => Checked(labelOf(point), point));

        while (!(walk.IsComplete && walk.Dimension == dimension))
        {
            walk.Advance();
        }

        return walk.CornersByLabel();
    }

    private static int Checked(int label, int[] point) => label >= 0 && label < point.Length && point[label] > 0
        ? label
        : throw new ArgumentException("A point must be labelled with a coordinate that is not 0.", nameof(label));

    // The step at each place leads from the corner at that place to the next one, and from the last corner to the first.
    private sealed class Walk(int[] start, Func<int[], int> labelOf)
    {
        private const int None = -1;

        private readonly List<int[]> _corners = [start];
        private readonly List<int> _labels = [labelOf(start)];
        private readonly List<int> _steps = [0];
        private int _leaving = None;

        public int Dimension => _corners.Count - 1;

        public bool IsComplete => _leaving == None;

        public int[][] CornersByLabel() => [.. _corners.Zip(_labels).OrderBy(corner => corner.Second).Select(corner => corner.First)];

        public void Advance()
        {
            if (IsComplete)
            {
                Rise();
                return;
            }

            var before = (_leaving + Dimension) % _corners.Count;
            var across = After(_corners[before], _steps[_leaving], Dimension);

            if (across.All(coordinate => coordinate >= 0))
            {
                (_steps[before], _steps[_leaving]) = (_steps[_leaving], _steps[before]);
                Place(across, _leaving);
            }
            else
            {
                Sink(before);
            }
        }

        // The step e₀-e_k of the smaller simplex is e_{k+1}-e_k and then e₀-e_{k+1} in the larger one.
        private void Rise()
        {
            var last = Dimension;
            var place = _steps.IndexOf(last);
            var corner = After(_corners[place], last, last + 1);
            _steps.Insert(place + 1, last + 1);
            _corners.Insert(place + 1, corner);
            _labels.Insert(place + 1, None);
            Place(corner, place + 1);
        }

        // The side lies where the last coordinate is 0. It is a complete cell there, which the walk leaves through the side
        // without the largest of its labels.
        private void Sink(int before)
        {
            var last = Dimension;
            _steps[before] = last - 1;
            _steps.RemoveAt(_leaving);
            _corners.RemoveAt(_leaving);
            _labels.RemoveAt(_leaving);
            _leaving = _labels.IndexOf(last - 1);
        }

        private void Place(int[] corner, int place)
        {
            var label = labelOf(corner);
            _corners[place] = corner;

            // The corner that leaves next is the other one with this label, never the new one.
            _labels[place] = None;
            _leaving = label == Dimension ? None : _labels.IndexOf(label);
            _labels[place] = label;
        }

        private static int[] After(int[] corner, int step, int dimension)
        {
            int[] moved = [.. corner];
            moved[step]--;
            moved[step == dimension ? 0 : step + 1]++;

            return moved;
        }
    }
}
