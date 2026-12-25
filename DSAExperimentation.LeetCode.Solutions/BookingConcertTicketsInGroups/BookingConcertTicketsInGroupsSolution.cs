using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.LeetCode.Solutions.BookingConcertTicketsInGroups;

// LeetCode 2286. Booking Concert Tickets in Groups: an instance API (gather/scatter)
// rather than a pure function, so "every strategy for the problem" (§17.3) takes the
// form of two full classes implementing the shared IBookMyShowStrategy surface below
// instead of two static methods sharing an <Operation>By<Strategy> name - a Design
// problem's whole point is a sequence of mutating calls against one instance, so
// there is no separate "prepare input" step to hoist into a benchmark's
// [GlobalSetup] the way OpenTheLock hoists a built graph; each [Benchmark] arm
// constructs its own instance and replays the same call script instead (the
// DesignTaskManagerSolution precedent).
//
// Both strategies track the same state - how many seats remain unbooked in each row -
// and differ only in what they can ask of it: a raw array has to scan, a pair of
// segment trees can answer "is there a qualifying row in this prefix" and "how many
// seats remain in this prefix" in logarithmic time.
[LeetCodeQuestion("booking-concert-tickets-in-groups", LeetCodeAnswerOrder.AsWritten)]
internal static class BookingConcertTicketsInGroupsSolution
{
    // Each strategy as LeetCode's constructor makes it, so the catalog harness can make the object its call
    // scripts run on (ARCHITECTURE 17.13).
    public static IBookMyShowStrategy CreateByRowScan(int rowCount, int seatsPerRow) => new BookMyShowByRowScan(rowCount, seatsPerRow);

    public static IBookMyShowStrategy CreateBySegmentTreeBinarySearch(int rowCount, int seatsPerRow) => new BookMyShowBySegmentTreeBinarySearch(rowCount, seatsPerRow);

    // The shared surface both strategies implement, so the test and benchmark
    // harnesses can replay one call script against either strategy without
    // restating it. Gather returns LeetCode's own [row, seat] pair (empty when no
    // single row can seat the group); Scatter reports whether the group fit at all.
    internal interface IBookMyShowStrategy
    {
        int[] Gather(int groupSize, int maxRow);

        bool Scatter(int groupSize, int maxRow);
    }

    // The textbook answer: one int[] of remaining seats per row, scanned linearly -
    // Gather walks rows 0..maxRow looking for the first that can seat the whole
    // group, Scatter totals the same window and then fills it row by row. O(n) per
    // call, deliberately written without this repo's primitives; it is the arm the
    // composed strategy below has to justify itself against.
    internal sealed class BookMyShowByRowScan : IBookMyShowStrategy
    {
        private readonly int _seatsPerRow;
        private readonly int[] _available;

        public BookMyShowByRowScan(int rowCount, int seatsPerRow)
        {
            _seatsPerRow = seatsPerRow;
            _available = new int[rowCount];
            Array.Fill(_available, seatsPerRow);
        }

        public int[] Gather(int groupSize, int maxRow)
        {
            for (var row = 0; row <= maxRow; row++)
            {
                if (_available[row] >= groupSize)
                {
                    var seat = _seatsPerRow - _available[row];
                    _available[row] -= groupSize;

                    return [row, seat];
                }
            }

            return [];
        }

        public bool Scatter(int groupSize, int maxRow)
        {
            if (RemainingSeats(maxRow) < groupSize)
            {
                return false;
            }

            for (var row = 0; row <= maxRow && groupSize > 0; row++)
            {
                var take = Math.Min(_available[row], groupSize);
                _available[row] -= take;
                groupSize -= take;
            }

            return true;
        }

        private long RemainingSeats(int maxRow)
        {
            var total = 0L;

            for (var row = 0; row <= maxRow; row++)
            {
                total += _available[row];
            }

            return total;
        }
    }

    // This repo's own SegmentTree over the same per-row remaining-seat values, once
    // under Maximum<int> and once under Addition<int>. The max tree turns
    // "the leftmost row in [fromRow, maxRow] with at least threshold free seats"
    // into a binary search on the answer: a prefix max over a growing window is
    // monotonically non-decreasing, so PrefixHasCapacity below is
    // [false...false, true...true] over the rows and MonotonePredicateSearch.FirstTrue
    // finds its boundary - the same search-on-the-answer idiom KokoEatingBananasSolution
    // uses, just with the monotone answer being a row index rather than a numeric
    // parameter. The sum tree answers Scatter's feasibility check with one range
    // query instead of a per-row total. Each booking is one point Update on each tree.
    internal sealed class BookMyShowBySegmentTreeBinarySearch : IBookMyShowStrategy
    {
        private const int OneSeat = 1;

        private readonly int _seatsPerRow;
        private readonly SegmentTree<int, Maximum<int>> _maxAvailable;
        private readonly SegmentTree<int, Addition<int>> _sumAvailable;

        public BookMyShowBySegmentTreeBinarySearch(int rowCount, int seatsPerRow)
        {
            _seatsPerRow = seatsPerRow;
            var initial = new int[rowCount];
            Array.Fill(initial, seatsPerRow);
            _maxAvailable = new SegmentTree<int, Maximum<int>>(initial);
            _sumAvailable = new SegmentTree<int, Addition<int>>(initial);
        }

        public int[] Gather(int groupSize, int maxRow)
        {
            var row = FindLeftmostRowWithCapacity(fromRow: 0, maxRow, threshold: groupSize);

            if (row is null)
            {
                return [];
            }

            var available = _maxAvailable.Query(row.Value, row.Value);
            var seat = _seatsPerRow - available;
            SetAvailable(row.Value, available - groupSize);

            return [row.Value, seat];
        }

        public bool Scatter(int groupSize, int maxRow)
        {
            if (_sumAvailable.Query(0, maxRow) < groupSize)
            {
                return false;
            }

            var row = 0;

            while (groupSize > 0)
            {
                (row, groupSize) = ScatterStep(row, maxRow, groupSize);
            }

            return true;
        }

        private (int Row, int GroupSize) ScatterStep(int row, int maxRow, int groupSize)
        {
            row = FindLeftmostRowWithCapacity(row, maxRow, threshold: OneSeat)!.Value;

            var available = _maxAvailable.Query(row, row);
            var take = Math.Min(available, groupSize);
            SetAvailable(row, available - take);
            groupSize -= take;

            if (take == available)
            {
                row++;
            }

            return (row, groupSize);
        }

        // The search runs over the rows themselves, so its answer is already a row; one
        // past maxRow is FirstTrue reporting that no row in the window qualifies.
        private int? FindLeftmostRowWithCapacity(int fromRow, int maxRow, int threshold)
        {
            var row = MonotonePredicateSearch.FirstTrue(
                fromRow, maxRow, new PrefixHasCapacity(_maxAvailable, fromRow, threshold));

            return row > maxRow ? null : row;
        }

        private void SetAvailable(int row, int available)
        {
            _maxAvailable.Update(row, available);
            _sumAvailable.Update(row, available);
        }

        // IsSatisfiedBy(row) is "some row in [fromRow, row] still has at least threshold free
        // seats". A prefix max over a growing window only ever rises, so this is false
        // up to the qualifying row and true from there on - the monotonicity
        // MonotonePredicateSearch assumes but never checks. A rule for this problem
        // alone: the predicate is BookMyShow's own seating rule.
        private readonly struct PrefixHasCapacity(
            SegmentTree<int, Maximum<int>> availableSeats, int fromRow, int threshold)
            : IMonotonePredicate<int>
        {
            public bool IsSatisfiedBy(int row) => availableSeats.Query(fromRow, row) >= threshold;
        }
    }
}
